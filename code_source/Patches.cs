using System;
using System.Collections.Generic;
using HarmonyLib;
using TMPro;

namespace SnowtopiaEconomy
{
    // ---------- cycle de vie ----------
    [HarmonyPatch(typeof(GameRuntimeModule))]
    static class LifecyclePatches
    {
        [HarmonyPostfix, HarmonyPatch("BeginGameSession")]
        static void Begin() => Economy.NewGame();

        [HarmonyPrefix, HarmonyPatch("ContinueGameSession")]
        static void BeforeLoad() => Economy.Loading = true;

        [HarmonyPostfix, HarmonyPatch("ContinueGameSession")]
        static void AfterLoad(SaveManager.LoadingData loadingData) => Economy.LoadFor(loadingData.SaveFile.Path, loadingData.SaveFile.MetaData.ReputationLevel);

        [HarmonyFinalizer, HarmonyPatch("ContinueGameSession")]
        static void LoadDone() => Economy.Loading = false;

        [HarmonyPostfix, HarmonyPatch("Update")]
        static void Update() { if (!Core.SaveManager.FlagLoadPending) Economy.Tick(Game.GameTimeHours.Elapsed); }

        [HarmonyPrefix, HarmonyPatch("End")]
        static void End() => Economy.Stop();
    }

    [HarmonyPatch(typeof(SaveManager), nameof(SaveManager.Save))]
    static class SavePatch { static void Postfix(string a_path) => Economy.SaveFor(a_path); }

    // ---------- construction : on paie quand l'outil termine, jamais ailleurs.
    // (Le jeu revalide d'anciennes pistes quand une nouvelle les croise : elles ne doivent pas etre repayees.)
    [HarmonyPatch(typeof(GenericBuildingTool), nameof(GenericBuildingTool.OnClick))]
    static class BuildClick
    {
        static bool Prefix(GenericBuildingTool __instance, out float __state)
        {
            __state = Prices.Of(__instance.Controller);
            return Economy.Check(__state);
        }
        static void Postfix(GenericBuildingTool __instance, float __state, bool __runOriginal) { if (__runOriginal && __instance.Finished) Economy.Add(Kind.Build, -__state); }
    }

    [HarmonyPatch(typeof(LiftBuildingTool), nameof(LiftBuildingTool.OnClick))]
    static class LiftClick
    {
        static bool Prefix(BuildingController ___m_liftController) => Economy.Check(Prices.Of(___m_liftController));
        static void Postfix(LiftBuildingTool __instance, BuildingController ___m_liftController, bool __runOriginal) { if (__runOriginal && __instance.Finished) Economy.Add(Kind.Build, -Prices.Of(___m_liftController)); }
    }

    [HarmonyPatch(typeof(SlopeConstructionTool), nameof(SlopeConstructionTool.OnClick))]
    static class SlopeClick
    {
        static bool Prefix(SlopeConstructionTool __instance) => Economy.Check(Prices.Of(__instance));
        static void Postfix(SlopeConstructionTool __instance, bool __runOriginal) { if (__runOriginal && __instance.Finished) Economy.Add(Kind.Build, -Prices.Of(__instance, false)); }
    }

    [HarmonyPatch(typeof(GenericPropsTool), nameof(GenericPropsTool.OnClick))]
    static class PropClick
    {
        static bool Prefix(GenericPropsTool __instance) => Economy.Check(Prices.Prop(__instance.PropDescriptor));
        static void Postfix(GenericPropsTool __instance, bool __runOriginal) { if (__runOriginal && __instance.Finished) Economy.Add(Kind.Build, -Prices.Prop(__instance.PropDescriptor)); }
    }

    [HarmonyPatch(typeof(LiftUpgrade), nameof(LiftUpgrade.ReplaceLift))]
    static class UpgradePatch
    {
        public static float Cost(LiftScript old, BuildingDescriptor target) =>
            UnityEngine.Mathf.Max(0, Prices.LiftCost(target.ID, Prices.LiftLength(old.Lift)) - 0.5f * Prices.Of(old.BuildingController));

        static bool Prefix(BuildingController buildingController, BuildingDescriptor newLiftDescriptor, out float __state)
        {
            __state = buildingController.Script is LiftScript old ? Cost(old, newLiftDescriptor) : 0;
            return Economy.Check(__state);
        }
        static void Postfix(float __state, bool __runOriginal) { if (__runOriginal) Economy.Add(Kind.Build, -__state); }
    }

    // ---------- demolition ----------
    [HarmonyPatch(typeof(BuildingDestroyable), nameof(BuildingDestroyable.Destroy))]
    static class DemolishPatch
    {
        static void Prefix(BuildingDestroyable __instance)
        {
            var b = __instance.Building;
            if (b.State != EConstructionState.Complete && b.State != EConstructionState.Constructing) return;
            if (b.Descriptor.ObjectType != EDescriptorObjectType.Prefab) return;
            Economy.Add(Kind.Refund, Prices.Of(b) * (b.State == EConstructionState.Constructing ? 1f : 0.5f));
        }
    }

    [HarmonyPatch(typeof(PropDestroyable), nameof(PropDestroyable.Destroy))]
    static class PropDemolishPatch
    {
        static void Prefix(PropDestroyable __instance)
        {
            var p = __instance.Prop;
            if (p.State != EConstructionState.Complete && p.State != EConstructionState.Constructing) return;
            Economy.Add(Kind.Refund, Prices.Prop(p.Descriptor) * (p.State == EConstructionState.Constructing ? 1f : 0.5f));
        }
    }

    // ---------- recherche ----------
    [HarmonyPatch(typeof(ResearchService))]
    static class ResearchPatches
    {
        static float Remaining(ResearchItem i) => Prices.Research(i.Researchable) * (1f - i.ProgressNormalized);
        static ResearchItem Find(AResearchable r) => Game.GameplaySession.Researches.Find(x => x.Researchable == r);

        [HarmonyPrefix, HarmonyPatch(nameof(ResearchService.EnqueueResearch))]
        static bool BeforeQueue(ResearchService __instance, AResearchable a_research, out float __state)
        {
            __state = 0;
            if (Economy.Loading || !Economy.Active) return true;
            var item = Find(a_research);
            if (item == null || __instance.ResearchesQueue.Contains(item) || !__instance.CanStartResearch) return true;
            float cost = Remaining(item);
            if (!Economy.Check(cost)) return false;
            __state = cost;
            return true;
        }

        [HarmonyPostfix, HarmonyPatch(nameof(ResearchService.EnqueueResearch))]
        static void AfterQueue(ResearchService __instance, AResearchable a_research, float __state)
        {
            if (__state > 0 && __instance.ResearchesQueue.Contains(Find(a_research))) Economy.Add(Kind.Research, -__state);
        }

        // Une recherche terminee est a 100 % : la part a rembourser vaut alors zero.
        [HarmonyPrefix, HarmonyPatch(nameof(ResearchService.DequeueResearch))]
        static void BeforeCancel(ResearchService __instance, AResearchable a_research)
        {
            var item = Find(a_research);
            if (item != null && __instance.ResearchesQueue.Contains(item)) Economy.Add(Kind.Research, Remaining(item));
        }
    }

    // ---------- visiteurs ----------
    [HarmonyPatch(typeof(DemoVisitorProfileController))]
    static class VisitorPatches
    {
        [HarmonyPostfix, HarmonyPatch(nameof(DemoVisitorProfileController.Spawn))]
        static void Arrived(DemoVisitorProfileController __instance) { if (!__instance.cheat_PreventSpawning) Economy.OnVisitorArrived(__instance.Profile); }

        [HarmonyPrefix, HarmonyPatch("Visitor_OnDestroy")]
        static void Left(Visitor visitor) { if (Economy.Active) Economy.OnVisitorLeft(visitor.NeedsReworkController.GetSatisfaction()); }

        [HarmonyPostfix, HarmonyPatch("CurrentSpawnTime", MethodType.Getter)]
        static void SpawnTime(ref float __result) => __result /= Economy.CurrentDemand;
    }

    [HarmonyPatch(typeof(VisitorNeedAgentSystem), nameof(VisitorNeedAgentSystem.UnregisterAgent))]
    static class ServedPatch
    {
        // Etat "Exit" = le skieur a vraiment ete servi ; tout autre etat = depart force ou batiment ferme.
        static void Prefix(VisitorNeedAgentSystem __instance, IAgentSystemHandle handle, List<VisitorNeedAgentSystemSaveData.V1> ___m_agentStates, VisitorNeedBuildingScript ___m_buildingScript)
        {
            int i = __instance.AgentHandles.IndexOf(handle);
            if (i >= 0 && ___m_agentStates[i].state == EVisitorStateInService.Exit) Economy.OnServed(___m_buildingScript.BuildingController.Descriptor);
        }
    }

    // ---------- affichage des prix ----------
    [HarmonyPatch]
    static class TooltipPatches
    {
        public static string Price(string s) => "\n<color=#C77700><b>" + Loc.T("Prix : ", "Price: ") + s + "</b></color>";

        [HarmonyPostfix, HarmonyPatch(typeof(LiftBuildingToolbarTooltipWidget), "Build")]
        static void Lift(LiftBuildingToolbarTooltipWidget __instance, TextMeshProUGUI ___m_Description) { if (__instance.Target != null) ___m_Description.text += Price(Prices.Describe(__instance.Target.BuidlingDescriptor)); }
        [HarmonyPostfix, HarmonyPatch(typeof(BuildingToolbarMaintenanceTooltipWidget), "Build")]
        static void Maintenance(BuildingToolbarMaintenanceTooltipWidget __instance, TextMeshProUGUI ___m_Description) { if (__instance.Target != null) ___m_Description.text += Price(Prices.Describe(__instance.Target.BuidlingDescriptor)); }
        [HarmonyPostfix, HarmonyPatch(typeof(BuildingToolbarServiceTooltipWidget), "Build")]
        static void Service(BuildingToolbarServiceTooltipWidget __instance, TextMeshProUGUI ___m_Description)
        {
            if (__instance.Target == null) return;
            var d = __instance.Target.BuidlingDescriptor;
            ___m_Description.text += Price(Prices.Describe(d) + Loc.T("  |  Vente : ", "  |  Sells for: ") + Fmt.Euro(Prices.Building(d).Sale * Plugin.IncomeMultiplier.Value) + Loc.T(" par skieur", " per skier"));
        }
        [HarmonyPostfix, HarmonyPatch(typeof(BuildingToolbarSlopeTooltipWidget), "Build")]
        static void Slope(BuildingToolbarSlopeTooltipWidget __instance, TextMeshProUGUI ___m_Description) { if (__instance.Target != null) ___m_Description.text += Price(Prices.Describe(__instance.Target.BuidlingDescriptor)); }
        [HarmonyPostfix, HarmonyPatch(typeof(PropBuildingToolbarTooltipWidget), "Build")]
        static void Prop(PropBuildingToolbarTooltipWidget __instance, TextMeshProUGUI ___m_NameText) { if (__instance.Target != null) ___m_NameText.text += Price(Fmt.Euro(Prices.Prop(__instance.Target.Descriptor))); }

        [HarmonyPostfix, HarmonyPatch(typeof(LiftSelectionModernizeWidget), "Build")]
        static void Modernize(LiftSelectionModernizeWidget __instance, TextMeshProUGUI ___m_DescriptionText)
        {
            var lift = Traverse.Create(__instance).Property("Target").GetValue<LiftScript>();
            var target = lift?.Template.ModernizeTarget;
            if (target != null) ___m_DescriptionText.text += Price(Fmt.Euro(UpgradePatch.Cost(lift, target)));
        }

        [HarmonyPostfix, HarmonyPatch(typeof(ResearchesResearchableResearchWidget), "Build")]
        static void Research(ResearchesResearchableResearchWidget __instance, ModelShark.TooltipTrigger ___m_TooltipTrigger) =>
            ___m_TooltipTrigger.SetText("Description", LocalizationUtils.GetTranslation("RESEARCH_DESC_" + __instance.Research.Id) + Price(Fmt.Euro(Prices.Research(__instance.Research))));
    }
}
