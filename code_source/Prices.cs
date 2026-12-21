using System.Collections.Generic;
using UnityEngine;

namespace SnowtopiaEconomy
{
    /// <summary>Tous les tarifs du mod, en euros.</summary>
    public static class Prices
    {
        public struct LiftPrice { public float Base, PerMeter, HourlyCost, Prestige; public LiftPrice(float b, float m, float h, float p) { Base = b; PerMeter = m; HourlyCost = h; Prestige = p; } }
        public struct BuildingPrice { public float Price, HourlyCost, Sale; public BuildingPrice(float p, float h, float s = 0) { Price = p; HourlyCost = h; Sale = s; } }

        static readonly Dictionary<string, LiftPrice> Lifts = new Dictionary<string, LiftPrice>
        {
            ["SurfaceLift_A1_1P"] = new LiftPrice(1500, 12, 12, 1),
            ["SurfaceLift_A2_1P"] = new LiftPrice(2200, 14, 16, 1.2f),
            ["SurfaceLift_A2_2P"] = new LiftPrice(4000, 18, 22, 1.5f),
            ["ChairLift_A1_2P"] = new LiftPrice(4000, 20, 28, 2),
            ["ChairLift_A1_4P"] = new LiftPrice(9000, 28, 48, 2.5f),
            ["ChairLift_A3_4P"] = new LiftPrice(16000, 38, 72, 3),
            ["ChairLift_A3_6P"] = new LiftPrice(22000, 45, 90, 3.5f),
            ["GondolaLift_A2_10P"] = new LiftPrice(32000, 50, 120, 4),
            ["GondolaLift_A2_16P"] = new LiftPrice(38000, 55, 140, 4.5f),
            ["GondolaLift_A3_6P"] = new LiftPrice(52000, 65, 170, 5),
            ["GondolaLift_A3_12P"] = new LiftPrice(60000, 70, 190, 5.5f),
        };

        static readonly Dictionary<string, BuildingPrice> Buildings = new Dictionary<string, BuildingPrice>
        {
            ["ConstructorLodge"] = new BuildingPrice(800, 3),
            ["SkipatrolHut"] = new BuildingPrice(1500, 4),
            ["MechanicWorkshop"] = new BuildingPrice(2500, 6),
            ["SnowgroomerWharehouse"] = new BuildingPrice(3500, 10),
            ["ResearchLab"] = new BuildingPrice(5000, 12),
            ["DrinkHouse"] = new BuildingPrice(1800, 3, 5),
            ["SoupHouse"] = new BuildingPrice(2800, 4, 9),
            ["KioskSun"] = new BuildingPrice(2400, 3, 12),
            ["SmallShelter"] = new BuildingPrice(3500, 4, 6),
            ["RentHelmet"] = new BuildingPrice(6000, 7, 12),
            ["RacletteTruck"] = new BuildingPrice(6500, 8, 15),
            ["TeaHouse"] = new BuildingPrice(7500, 8, 8),
            ["FastFood"] = new BuildingPrice(8000, 10, 12),
            ["RepairStation"] = new BuildingPrice(12000, 12, 14),
            ["Solarium"] = new BuildingPrice(14000, 14, 11),
            ["BigShelter"] = new BuildingPrice(15000, 15, 10),
            ["MassageCenter"] = new BuildingPrice(24000, 22, 35),
            ["SkiShop"] = new BuildingPrice(25000, 22, 28),
            ["SelfCateringRestaurant"] = new BuildingPrice(28000, 28, 16),
            ["PanoramicRestaurant"] = new BuildingPrice(32000, 28, 32),
        };

        static float K => Plugin.CostMultiplier.Value;
        static float Round(float v) => Mathf.Round(v / 10f) * 10f;

        public static LiftPrice Lift(string id) => Lifts.TryGetValue(id, out var p) ? p : new LiftPrice(10000, 30, 25, 2);

        /// <summary>Un bâtiment inconnu (autre mod, mise à jour) reçoit un prix déduit de sa durée de chantier.</summary>
        public static BuildingPrice Building(BuildingDescriptor d) =>
            Buildings.TryGetValue(d.ID, out var p) ? p : new BuildingPrice(1000 + 3000 * Mathf.Max(0, d.ConstructionCost), 8, 8);

        public static float LiftCost(string id, float length) { var p = Lift(id); return Round((p.Base + p.PerMeter * length) * K); }

        public static float SlopePerMeter(float width) => width <= 8 ? 6 : width <= 12 ? 9 : 13;

        static float Difficulty(SlopeRating r)
        {
            switch (r)
            {
                case SlopeRating.Flat: return 0.9f;
                case SlopeRating.Easy: return 1f;
                case SlopeRating.Medium: return 1.1f;
                case SlopeRating.Hard: return 1.25f;
                default: return 1.4f;
            }
        }

        public static float SlopeRaw(float length, SlopeRating[] ratings, float width)
        {
            float f = 0;
            if (ratings != null) foreach (var r in ratings) f += Difficulty(r);
            f = ratings == null || ratings.Length == 0 ? 1 : f / ratings.Length;
            return length * SlopePerMeter(width) * f;
        }

        public static float RoundSlope(float raw) => Round(raw * K);

        public static float Prop(PropDescriptor d)
        {
            float a = d.AttractivnessValue;
            return Round((a >= 25 ? 900 : a >= 20 ? 300 : 150) * K);
        }

        public static float Research(AResearchable r) => Round((r.Cost <= 30 ? 1500 : r.Cost <= 60 ? 5000 : 12000) * K);

        public static float LiftLength(Lift lift)
        {
            if (lift?.LiftComponent == null || lift.LiftComponent.EntryStation == null || lift.LiftComponent.ExitStation == null) return 0;
            return Vector3.Distance(lift.EntryPosition, lift.ExitPosition);
        }

        /// <summary>Prix courant d'un bâtiment déjà posé ou en cours de placement.</summary>
        public static float Of(BuildingController b)
        {
            if (b.Script is LiftScript l) return LiftCost(b.Descriptor.ID, LiftLength(l.Lift));
            if (b.Script is SlopeScript s)
            {
                float raw = 0;
                foreach (var sec in s.Slope.Sections) raw += SlopeRaw(sec.Curve.Length, sec.NautralMountainRating?.Array, s.Width);
                return RoundSlope(raw);
            }
            return Round(Building(b.Descriptor).Price * K);
        }

        /// <summary>Prix d'une piste en cours de tracé.</summary>
        public static float Of(SlopeConstructionTool t, bool withCursor = true)
        {
            float width = (t.SlopeBuildingDescriptor.BuildingScript as SlopeScript).Width, raw = 0;
            if (t.m_intervals != null) foreach (var i in t.m_intervals) raw += Interval(i, width);
            if (withCursor && t.m_temporaryInterval != null) raw += Interval(t.m_temporaryInterval, width);
            return RoundSlope(raw);
        }

        static float Interval(SlopeConstructionTool.PlacementInterval i, float width) => SlopeRaw(i.Curve.Length, SlopeRatingUtils.Rate(i.Curve), width);

        public static string Describe(BuildingDescriptor d)
        {
            if (d.BuildingScript is LiftScript) { var p = Lift(d.ID); return Fmt.Euro(p.Base * K) + " + " + Fmt.Euro(p.PerMeter * K) + "/m"; }
            if (d.BuildingScript is SlopeScript s) return Fmt.Euro(SlopePerMeter(s.Width) * K) + "/m";
            return Fmt.Euro(Round(Building(d).Price * K));
        }
    }

    /// <summary>Le mod suit la langue du jeu : francais si le jeu est en francais, anglais sinon.</summary>
    public static class Loc
    {
        public static bool French => (I2.Loc.LocalizationManager.CurrentLanguageCode ?? "").StartsWith("fr", System.StringComparison.OrdinalIgnoreCase);
        public static string T(string fr, string en) => French ? fr : en;
    }

    public static class Fmt
    {
        static readonly System.Globalization.NumberFormatInfo Fr = new System.Globalization.NumberFormatInfo { NumberGroupSeparator = " ", NumberDecimalSeparator = ",", NegativeSign = "-" };
        static readonly System.Globalization.NumberFormatInfo En = System.Globalization.NumberFormatInfo.InvariantInfo;

        /// <summary>25 000 € en francais, €25,000 en anglais.</summary>
        public static string Euro(double v)
        {
            v = System.Math.Round(v);
            if (Loc.French) return v.ToString("N0", Fr) + " €";
            return (v < 0 ? "-€" : "€") + System.Math.Abs(v).ToString("N0", En);
        }
        public static string Signed(double v) => (System.Math.Round(v) > 0 ? "+" : "") + Euro(v);
    }
}
