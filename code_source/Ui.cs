using System;
using System.IO;
using System.Linq;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SnowtopiaEconomy
{
    /// <summary>Solde à l'écran, fenêtre Finances, prix près du curseur et messages.</summary>
    public class Ui : MonoBehaviour
    {
        static readonly Color Ice = new Color32(0xE9, 0xF2, 0xFA, 0xFF), Light = new Color32(0xCC, 0xDF, 0xEF, 0xFF), Navy = new Color32(0x2F, 0x4B, 0x7C, 0xFF),
            Gold = new Color32(0xED, 0xB9, 0x3B, 0xFF), Green = new Color32(0x2E, 0x8B, 0x57, 0xFF), Red = new Color32(0xC8, 0x3C, 0x3C, 0xFF);

        static readonly (Kind kind, string fr, string en, string icon)[] Rows =
        {
            (Kind.Ticket, "Forfaits vendus", "Ski passes sold", "forfait"), (Kind.Service, "Ventes des services", "Service sales", "chocolat"), (Kind.Bonus, "Primes de satisfaction", "Satisfaction bonuses", "piece"),
            (Kind.Wages, "Salaires", "Wages", "salaires"), (Kind.Upkeep, "Entretien", "Upkeep", "telesiege"), (Kind.Loan, "Remboursement du prêt", "Loan repayment", "banque"),
            (Kind.Build, "Constructions", "Construction", "salaires"), (Kind.Research, "Recherche", "Research", "banque"), (Kind.Refund, "Démolitions", "Demolition refunds", "piece"),
        };

        static Ui s_instance;
        Canvas m_canvas;
        GameObject m_root, m_panel, m_costBox, m_toastBox;
        TextMeshProUGUI m_balance, m_net, m_cost, m_toast, m_ticket, m_demand, m_bank, m_charges, m_visitors, m_visitorsY, m_total, m_totalY;
        readonly TextMeshProUGUI[] m_today = new TextMeshProUGUI[9], m_yesterday = new TextMeshProUGUI[9];
        readonly Button[] m_loans = new Button[3];
        static readonly int[] LoanAmounts = { 10000, 25000, 50000 };
        DateTimeWidget m_clock;
        TMP_FontAsset m_font;
        Sprite m_round;
        float m_toastUntil, m_search;
        bool m_dirty = true, m_wasBroke, m_french;

        void Awake() { s_instance = this; Economy.Changed += () => m_dirty = true; }

        public static void Toast(string text)
        {
            if (s_instance == null || s_instance.m_root == null) return;
            s_instance.m_toast.text = text;
            s_instance.m_toastBox.SetActive(true);
            s_instance.m_toastUntil = Time.unscaledTime + 3.5f;
        }

        public static void TogglePanel()
        {
            if (s_instance?.m_panel == null) return;
            s_instance.m_panel.SetActive(!s_instance.m_panel.activeSelf);
            s_instance.m_dirty = true;
        }

        void Update()
        {
            if (!Economy.Active) { if (m_root != null) { Destroy(m_root); m_root = null; m_clock = null; m_wasBroke = false; } return; }
            if (m_clock == null)
            {
                if ((m_search -= Time.unscaledDeltaTime) > 0) return;
                m_search = 0.5f;
                m_clock = FindObjectsByType<DateTimeWidget>(FindObjectsSortMode.None).FirstOrDefault();
                if (m_clock == null) return;
            }
            if (m_root != null && m_french != Loc.French)
            {
                // La langue du jeu a change : on refait l'interface, fenetre ouverte ou non.
                bool open = m_panel.activeSelf;
                Destroy(m_root); Create(); m_panel.SetActive(open);
            }
            if (m_root == null) Create();

            bool visible = m_clock.isActiveAndEnabled;
            if (m_canvas.enabled != visible) m_canvas.enabled = visible;
            if (visible && Input.GetKeyDown(Plugin.PanelKey.Value)) TogglePanel();
            if (m_toastBox.activeSelf && Time.unscaledTime > m_toastUntil) m_toastBox.SetActive(false);

            bool broke = Economy.State.balance < 0;
            if (broke && !m_wasBroke) Toast(Loc.T("Caisse vide ! Plus de chantier possible avant de repasser au-dessus de 0 €", "Out of money! You can't build again until you are back above €0"));
            m_wasBroke = broke;

            UpdateCost();
            if (m_dirty) { m_dirty = false; Refresh(); }
        }

        // ---------- prix pres du curseur ----------
        void UpdateCost()
        {
            float cost = -1;
            switch ((Interface.InterfaceService as InterfaceController)?.ToolSystem?.CurrentTool)
            {
                case GenericBuildingTool t when t.Controller != null: cost = Prices.Of(t.Controller); break;
                case LiftBuildingTool t: cost = GhostLift(t); break;
                case SlopeConstructionTool t when t.m_intervals != null: cost = Prices.Of(t); break;
                case GenericPropsTool t when t.PropDescriptor != null: cost = Prices.Prop(t.PropDescriptor); break;
            }
            bool show = cost >= 0;
            if (m_costBox.activeSelf != show) m_costBox.SetActive(show);
            if (!show) return;
            m_cost.text = Fmt.Euro(cost);
            m_cost.color = Economy.CanAfford(cost) ? Navy : Red;
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)m_root.transform, Input.mousePosition, null, out var p);
            ((RectTransform)m_costBox.transform).anchoredPosition = p + new Vector2(28, -34);
        }

        static readonly AccessTools.FieldRef<LiftBuildingTool, BuildingController> LiftGhost = AccessTools.FieldRefAccess<LiftBuildingTool, BuildingController>("m_liftController");
        static float GhostLift(LiftBuildingTool t) { var c = LiftGhost(t); return c == null ? -1 : Prices.Of(c); }

        // ---------- contenu ----------
        void Refresh()
        {
            var s = Economy.State;
            m_balance.text = Fmt.Euro(s.balance);
            m_balance.color = s.balance < 0 ? Red : Navy;
            Money(m_net, s.today.Operating);
            if (!m_panel.activeSelf) return;

            for (int i = 0; i < Rows.Length; i++) { Money(m_today[i], s.today.Get(Rows[i].kind)); Money(m_yesterday[i], s.yesterday.Get(Rows[i].kind)); }
            Money(m_total, s.today.Total); Money(m_totalY, s.yesterday.Total);
            m_visitors.text = s.today.visitors.ToString(); m_visitorsY.text = s.yesterday.visitors.ToString();
            m_charges.text = Loc.T("Charges actuelles : ", "Current running costs: ") + Fmt.Euro(Economy.HourlyWages + Economy.HourlyUpkeep + (s.loanRemaining > 0 ? s.loanPerHour : 0)) + Loc.T(" par heure", " per hour");
            m_ticket.text = Fmt.Euro(s.ticket);
            int demand = Mathf.RoundToInt(Economy.CurrentDemand * 100);
            m_demand.text = Loc.T("Prix juste : <b>", "Fair price: <b>") + Fmt.Euro(Economy.FairPrice) + Loc.T("</b>   Affluence : <b><color=#", "</b>   Demand: <b><color=#") + ColorUtility.ToHtmlStringRGB(demand < 90 ? Red : Green) + ">" + demand + Loc.T(" %", "%") + "</color></b>";
            bool loan = s.loanRemaining > 0;
            m_bank.text = loan ? Loc.T("Reste à rembourser : <b>", "Left to repay: <b>") + Fmt.Euro(s.loanRemaining) + "</b>" : Loc.T("Emprunter (+10 %, remboursé sur 10 jours) :", "Borrow (+10%, repaid over 10 days):");
            foreach (var b in m_loans) b.gameObject.SetActive(!loan);
        }

        static void Money(TextMeshProUGUI t, double v) { t.text = Fmt.Signed(v); t.color = Math.Round(v) == 0 ? Navy : v > 0 ? Green : Red; }

        // ---------- creation ----------
        void Create()
        {
            m_french = Loc.French;
            var clockText = AccessTools.FieldRefAccess<DateTimeWidget, TextMeshProUGUI>("m_text")(m_clock);
            m_font = clockText.font;
            EnsureEuro(m_font);
            m_round = Rounded();

            m_root = new GameObject("SnowtopiaEconomyCanvas", typeof(RectTransform));
            m_root.layer = LayerMask.NameToLayer("UI");
            m_canvas = m_root.AddComponent<Canvas>();
            m_canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            m_canvas.sortingOrder = 30;
            var scaler = m_root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            var model = clockText.canvas != null ? clockText.canvas.rootCanvas.GetComponent<CanvasScaler>() : null;
            if (model != null) { scaler.screenMatchMode = model.screenMatchMode; scaler.matchWidthOrHeight = model.matchWidthOrHeight; }
            m_root.AddComponent<GraphicRaycaster>();

            var pill = Box("Solde", m_root.transform, 150, 8, 310, 44, Ice);
            pill.gameObject.AddComponent<Button>().onClick.AddListener(TogglePanel);
            Icon(pill.transform, "piece", 5, 3, 38);
            m_balance = Text(pill.transform, 50, 0, 145, 44, 23, Navy, TextAlignmentOptions.Left, true);
            m_net = Text(pill.transform, 190, 0, 108, 44, 17, Navy, TextAlignmentOptions.Right);

            CreatePanel();

            var cost = Box("Prix", m_root.transform, 0, 0, 130, 34, Ice);
            cost.raycastTarget = false;
            cost.rectTransform.anchorMin = cost.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            m_cost = Text(cost.transform, 0, 0, 130, 34, 19, Navy, TextAlignmentOptions.Center, true);
            m_costBox = cost.gameObject; m_costBox.SetActive(false);

            var toast = Box("Message", m_root.transform, 0, 0, 760, 48, Navy);
            toast.raycastTarget = false;
            toast.rectTransform.anchorMin = toast.rectTransform.anchorMax = toast.rectTransform.pivot = new Vector2(0.5f, 1);
            toast.rectTransform.anchoredPosition = new Vector2(0, -110);
            m_toast = Text(toast.transform, 10, 0, 740, 48, 21, Color.white, TextAlignmentOptions.Center, true);
            m_toastBox = toast.gameObject; m_toastBox.SetActive(false);
            m_dirty = true;
        }

        void CreatePanel()
        {
            const float W = 600;
            var panel = Box("Finances", m_root.transform, 150, 60, W, 812, Ice);
            m_panel = panel.gameObject;
            var banner = Picture(panel.transform, "banniere", 8, 8, W - 16, 146);
            banner.preserveAspect = false;
            Text(panel.transform, 28, 14, 360, 46, 32, Navy, TextAlignmentOptions.Left, true).text = "Finances";
            Btn(panel.transform, "X", W - 52, 16, 36, 36, TogglePanel);

            float y = 162;
            Text(panel.transform, 290, y, 140, 26, 17, Navy, TextAlignmentOptions.Right, true).text = Loc.T("Aujourd'hui", "Today");
            Text(panel.transform, 440, y, 130, 26, 17, Navy, TextAlignmentOptions.Right, true).text = Loc.T("Hier", "Yesterday");
            y += 28;
            for (int i = 0; i < Rows.Length; i++, y += 32)
            {
                if (i % 2 == 0) Box("Fond", panel.transform, 16, y, W - 32, 32, Light).raycastTarget = false;
                Icon(panel.transform, Rows[i].icon, 22, y + 2, 28);
                Line(panel.transform, y, Loc.T(Rows[i].fr, Rows[i].en), out m_today[i], out m_yesterday[i], false);
            }
            y += 4;
            Line(panel.transform, y, "Total", out m_total, out m_totalY, true); y += 30;
            Line(panel.transform, y, Loc.T("Visiteurs arrivés", "Visitors arrived"), out m_visitors, out m_visitorsY, false); y += 30;
            m_charges = Text(panel.transform, 58, y, 500, 28, 17, Navy, TextAlignmentOptions.Left); y += 38;

            Box("Forfait", panel.transform, 16, y, W - 32, 104, Light).raycastTarget = false;
            Icon(panel.transform, "forfait", 26, y + 10, 50);
            Text(panel.transform, 86, y + 12, 130, 40, 21, Navy, TextAlignmentOptions.Left, true).text = Loc.T("Forfait", "Ski pass");
            Btn(panel.transform, "-5", 186, y + 12, 44, 40, () => Economy.SetTicket(Economy.State.ticket - 5));
            Btn(panel.transform, "-1", 234, y + 12, 44, 40, () => Economy.SetTicket(Economy.State.ticket - 1));
            m_ticket = Text(panel.transform, 280, y + 12, 80, 40, 25, Navy, TextAlignmentOptions.Center, true);
            Btn(panel.transform, "+1", 362, y + 12, 44, 40, () => Economy.SetTicket(Economy.State.ticket + 1));
            Btn(panel.transform, "+5", 410, y + 12, 44, 40, () => Economy.SetTicket(Economy.State.ticket + 5));
            Btn(panel.transform, Loc.T("Prix juste", "Fair price"), 462, y + 12, 112, 40, () => Economy.SetTicket(Mathf.RoundToInt(Economy.FairPrice)));
            m_demand = Text(panel.transform, 86, y + 62, 480, 30, 18, Navy, TextAlignmentOptions.Left);
            y += 112;

            Box("Banque", panel.transform, 16, y, W - 32, 92, Light).raycastTarget = false;
            Icon(panel.transform, "banque", 26, y + 18, 54);
            m_bank = Text(panel.transform, 92, y + 8, 480, 30, 18, Navy, TextAlignmentOptions.Left);
            for (int i = 0; i < 3; i++) { int a = LoanAmounts[i]; m_loans[i] = Btn(panel.transform, Fmt.Euro(a), 92 + i * 162, y + 44, 152, 38, () => Economy.Borrow(a)); }
            y += 100;
            panel.rectTransform.sizeDelta = new Vector2(W, y);
            m_panel.SetActive(false);
        }

        void Line(Transform p, float y, string label, out TextMeshProUGUI today, out TextMeshProUGUI yesterday, bool bold)
        {
            Text(p, 58, y, 250, 32, 18, Navy, TextAlignmentOptions.Left, bold).text = label;
            today = Text(p, 290, y, 140, 32, 18, Navy, TextAlignmentOptions.Right, bold);
            yesterday = Text(p, 440, y, 130, 32, 18, Navy, TextAlignmentOptions.Right, bold);
        }

        // ---------- briques ----------
        static T Make<T>(string name, Transform parent, float x, float y, float w, float h) where T : Graphic
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = parent.gameObject.layer };
            go.transform.SetParent(parent, false);
            var g = go.AddComponent<T>();
            var r = g.rectTransform;
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1);
            r.anchoredPosition = new Vector2(x, -y);
            r.sizeDelta = new Vector2(w, h);
            return g;
        }

        Image Box(string name, Transform p, float x, float y, float w, float h, Color c)
        {
            var i = Make<Image>(name, p, x, y, w, h);
            i.sprite = m_round; i.type = Image.Type.Sliced; i.color = c;
            return i;
        }

        TextMeshProUGUI Text(Transform p, float x, float y, float w, float h, float size, Color c, TextAlignmentOptions a, bool bold = false)
        {
            var t = Make<TextMeshProUGUI>("Texte", p, x, y, w, h);
            t.font = m_font; t.fontSize = size; t.color = c; t.alignment = a; t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.enableAutoSizing = true; t.fontSizeMax = size; t.fontSizeMin = 10;
            if (bold) t.fontStyle = FontStyles.Bold;
            return t;
        }

        Button Btn(Transform p, string label, float x, float y, float w, float h, Action click)
        {
            var i = Box("Bouton " + label, p, x, y, w, h, Gold);
            var b = i.gameObject.AddComponent<Button>();
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            b.onClick.AddListener(() => click());
            Text(i.transform, 0, 0, w, h, 18, Navy, TextAlignmentOptions.Center, true).text = label;
            return b;
        }

        void Icon(Transform p, string name, float x, float y, float size) => Picture(p, name, x, y, size, size);

        static readonly System.Collections.Generic.Dictionary<string, Sprite> s_sprites = new System.Collections.Generic.Dictionary<string, Sprite>();
        static Image Picture(Transform p, string name, float x, float y, float w, float h)
        {
            var i = Make<Image>(name, p, x, y, w, h);
            i.raycastTarget = false; i.preserveAspect = true;
            if (!s_sprites.TryGetValue(name, out var s) || s == null)
            {
                string f = Path.Combine(Plugin.Folder, "images", name + ".png");
                if (File.Exists(f))
                {
                    var t = new Texture2D(2, 2, TextureFormat.RGBA32, true) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
                    ImageConversion.LoadImage(t, File.ReadAllBytes(f));
                    s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f));
                    s.hideFlags = HideFlags.HideAndDontSave;
                    s_sprites[name] = s;
                }
                else Plugin.Log.LogWarning("Image absente : " + f);
            }
            i.sprite = s; i.enabled = s != null;
            return i;
        }

        Sprite Rounded()
        {
            if (m_round != null) return m_round;
            const int n = 48; const float r = 14;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float dx = Mathf.Max(r - x - 0.5f, x + 0.5f - (n - r), 0), dy = Mathf.Max(r - y - 0.5f, y + 0.5f - (n - r), 0);
                t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(r - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f)));
            }
            t.Apply();
            var s = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(16, 16, 16, 16));
            s.hideFlags = HideFlags.HideAndDontSave;
            return s;
        }

        /// <summary>Si la police du jeu n'a pas le signe euro, on lui ajoute une police de secours qui l'a.</summary>
        static void EnsureEuro(TMP_FontAsset font)
        {
            if (font.HasCharacter('€', true, true)) { Plugin.Log.LogInfo("Signe euro : present dans " + font.name); return; }
            var other = Resources.FindObjectsOfTypeAll<TMP_FontAsset>().FirstOrDefault(f => f != font && f.HasCharacter('€', false, true));
            if (other == null) other = TMP_FontAsset.CreateFontAsset(Font.CreateDynamicFontFromOSFont("Arial", 40));
            if (other == null) { Plugin.Log.LogWarning("Aucune police avec le signe euro"); return; }
            if (font.fallbackFontAssetTable == null) font.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset>();
            font.fallbackFontAssetTable.Add(other);
            Plugin.Log.LogInfo("Signe euro : fourni par " + other.name);
        }
    }
}
