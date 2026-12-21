using System.IO;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace SnowtopiaEconomy
{
    [BepInPlugin("snowtopia.economy", "Snowtopia Economy", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource Log;
        public static string Folder;
        public static ConfigEntry<float> StartMoney, CostMultiplier, IncomeMultiplier, HourlyWage;
        public static ConfigEntry<KeyCode> PanelKey;

        void Awake()
        {
            Log = Logger;
            Folder = Path.GetDirectoryName(Info.Location);
            StartMoney = Config.Bind("Equilibrage", "ArgentDeDepart", 25000f, "Budget d'une nouvelle partie");
            CostMultiplier = Config.Bind("Equilibrage", "MultiplicateurCouts", 1f, "1 = normal, 0.5 = facile, 1.5 = difficile");
            IncomeMultiplier = Config.Bind("Equilibrage", "MultiplicateurRevenus", 1f, "1 = normal, 1.5 = facile, 0.7 = difficile");
            HourlyWage = Config.Bind("Equilibrage", "SalaireHoraire", 6f, "Salaire par employe affecte et par heure de jeu");
            PanelKey = Config.Bind("Interface", "ToucheFinances", KeyCode.F7, "Ouvre la fenetre Finances");

            new Harmony("snowtopia.economy").PatchAll(typeof(Plugin).Assembly);
            var go = new GameObject("SnowtopiaEconomy") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            go.AddComponent<Ui>();
            Log.LogInfo("Snowtopia Economy charge");
        }
    }
}
