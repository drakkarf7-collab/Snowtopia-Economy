using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace SnowtopiaEconomy
{
    public enum Kind { Ticket, Service, Bonus, Refund, Build, Research, Wages, Upkeep, Loan }

    [Serializable]
    public class DayReport
    {
        public double[] v = new double[9];
        public int visitors;
        /// <summary>Résultat d'exploitation : sans les investissements ni les remboursements de démolition.</summary>
        public double Operating => Get(Kind.Ticket) + Get(Kind.Service) + Get(Kind.Bonus) + Get(Kind.Wages) + Get(Kind.Upkeep) + Get(Kind.Loan);
        public double Total => v.Sum();
        public double Get(Kind k) => v[(int)k];
    }

    [Serializable]
    public class EconomyState
    {
        public int version = 1;
        public double balance;
        public int ticket = 35;
        public double loanRemaining;
        public double loanPerHour;
        public int day;
        public DayReport today = new DayReport();
        public DayReport yesterday = new DayReport();
    }

    public static class Economy
    {
        public const int MinTicket = 10, MaxTicket = 120;
        public const float LoanInterest = 0.10f, LoanDays = 10;

        public static EconomyState State = new EconomyState();
        /// <summary>Vrai seulement quand une montagne est chargée et jouable.</summary>
        public static bool Active;
        /// <summary>Vrai pendant la restauration d'une partie : rien ne doit être facturé.</summary>
        public static bool Loading;

        public static float FairPrice = 35, HourlyWages, HourlyUpkeep;
        static float s_pendingHours, s_refresh;

        public static event Action Changed;

        // ---------- cycle de vie ----------
        public static void NewGame()
        {
            State = new EconomyState { balance = Plugin.StartMoney.Value, day = CurrentDay() };
            Begin();
        }

        public static string SaveFolder => Path.Combine(Application.persistentDataPath, "SnowtopiaEconomy");
        static string SidecarOf(string savePath) => Path.Combine(SaveFolder, Path.GetFileNameWithoutExtension(savePath) + ".json");

        public static void LoadFor(string savePath, int reputation)
        {
            string p = SidecarOf(savePath);
            EconomyState s = null;
            try { if (File.Exists(p)) s = JsonUtility.FromJson<EconomyState>(File.ReadAllText(p)); }
            catch (Exception e) { Plugin.Log.LogWarning("Economie illisible, nouveau budget : " + e.Message); }
            if (s == null || s.today?.v == null || s.today.v.Length != 9 || s.yesterday?.v == null || s.yesterday.v.Length != 9)
                s = new EconomyState { balance = Plugin.StartMoney.Value * (1 + Mathf.Max(0, reputation)), day = CurrentDay() };
            State = s;
            Begin();
        }

        public static void SaveFor(string savePath)
        {
            if (!Active) return;
            try
            {
                Directory.CreateDirectory(SaveFolder);
                string p = SidecarOf(savePath), tmp = p + ".tmp";
                File.WriteAllText(tmp, JsonUtility.ToJson(State, true));
                if (File.Exists(p)) File.Delete(p);
                File.Move(tmp, p);
            }
            catch (Exception e) { Plugin.Log.LogError("Sauvegarde de l'economie impossible : " + e); }
        }

        static void Begin() { s_pendingHours = 0; s_refresh = 0; Active = true; Changed?.Invoke(); }
        public static void Stop() { Active = false; Changed?.Invoke(); }

        static int CurrentDay() => GameDateMapping.GetDate(Game.GameTimeHours.Time).Days;

        // ---------- mouvements ----------
        public static bool CanAfford(double cost) => !Active || cost <= 0 || State.balance >= cost;

        public static void Add(Kind kind, double amount)
        {
            if (!Active || amount == 0) return;
            State.balance += amount;
            State.today.v[(int)kind] += amount;
            Changed?.Invoke();
        }

        /// <summary>Refuse l'achat avec un message si le solde ne suffit pas.</summary>
        public static bool Check(double cost)
        {
            if (CanAfford(cost)) return true;
            Ui.Toast(Loc.T("Fonds insuffisants : il manque ", "Not enough money: you need another ") + Fmt.Euro(Math.Ceiling(cost - State.balance)));
            return false;
        }

        // ---------- visiteurs ----------
        public static void OnVisitorArrived(VisitorProfile profile)
        {
            if (!Active) return;
            State.today.visitors++;
            Add(Kind.Ticket, State.ticket * Mathf.Max(1, profile.VisitorStayTimeInDays) * Plugin.IncomeMultiplier.Value);
        }

        public static void OnVisitorLeft(float satisfaction) =>
            Add(Kind.Bonus, Math.Round(Mathf.Clamp01((satisfaction - 30f) / 70f) * 20f) * Plugin.IncomeMultiplier.Value);

        public static void OnServed(BuildingDescriptor d) => Add(Kind.Service, Prices.Building(d).Sale * Plugin.IncomeMultiplier.Value);

        public static float Demand(float ticket, float fair) =>
            ticket <= fair ? 1f + 0.25f * (1f - ticket / fair) : Mathf.Max(0.1f, Mathf.Pow(fair / ticket, 2f));
        public static float CurrentDemand => Active ? Demand(State.ticket, FairPrice) : 1f;

        public static void SetTicket(int value) { State.ticket = Mathf.Clamp(value, MinTicket, MaxTicket); Changed?.Invoke(); }

        // ---------- banque ----------
        public static bool Borrow(double amount)
        {
            if (!Active || State.loanRemaining > 0) return false;
            State.loanRemaining = amount * (1 + LoanInterest);
            State.loanPerHour = State.loanRemaining / (LoanDays * GameDateMapping.DayLengthInHours);
            State.balance += amount; // un emprunt n'est pas un revenu : il n'apparait pas dans le bilan
            Changed?.Invoke();
            return true;
        }

        // ---------- temps ----------
        public static void Tick(float hours)
        {
            if (!Active) return;
            s_refresh -= Time.unscaledDeltaTime;
            if (s_refresh <= 0) { s_refresh = 1f; Recompute(); }

            int day = CurrentDay();
            if (day > State.day) { Settle(); State.day = day; State.yesterday = State.today; State.today = new DayReport(); Changed?.Invoke(); }
            s_pendingHours += Mathf.Max(0, hours);
            if (s_pendingHours >= 0.1f) Settle();
        }

        static void Settle()
        {
            float h = s_pendingHours; s_pendingHours = 0;
            if (h <= 0) return;
            Add(Kind.Wages, -HourlyWages * h);
            Add(Kind.Upkeep, -HourlyUpkeep * h);
            if (State.loanRemaining > 0)
            {
                double pay = Math.Min(State.loanRemaining, State.loanPerHour * h);
                State.loanRemaining -= pay;
                if (State.loanRemaining < 0.01) State.loanRemaining = 0;
                Add(Kind.Loan, -pay);
            }
        }

        /// <summary>Recalcule charges horaires et prix juste du forfait selon l'état de la station.</summary>
        public static void Recompute()
        {
            float upkeep = 0, slopes = 0, lifts = 0;
            var services = new System.Collections.Generic.HashSet<string>();
            foreach (var b in Game.BuildingService.Buildings)
            {
                if (b.State != EConstructionState.Complete || b.Descriptor.ObjectType != EDescriptorObjectType.Prefab) continue;
                bool open = b.OpenGestion == null || b.OpenGestion.IsOpen;
                if (!open) continue;
                if (b.Script is LiftScript) { var p = Prices.Lift(b.Descriptor.ID); upkeep += p.HourlyCost; lifts += p.Prestige; }
                else if (b.Script is SlopeScript s) { foreach (var sec in s.Slope.Sections) { upkeep += 0.05f * sec.Curve.Length; } slopes += 1.2f; }
                else { upkeep += Prices.Building(b.Descriptor).HourlyCost; if (b.Script is VisitorNeedBuildingScript) services.Add(b.Descriptor.ID); }
            }
            HourlyUpkeep = upkeep * Plugin.CostMultiplier.Value;
            HourlyWages = Game.WorkService.Workers.Count(w => w.Slot != null) * Plugin.HourlyWage.Value;
            FairPrice = Mathf.Round(35 + Mathf.Min(18, slopes) + Mathf.Min(20, lifts) + Mathf.Min(15, 1.5f * services.Count) + 6 * Mathf.Clamp(Game.GoodwillService.LevelAct, 0, 3));
            Changed?.Invoke();
        }
    }
}
