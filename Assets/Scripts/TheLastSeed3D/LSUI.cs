using System;
using System.Collections.Generic;
using UnityEngine;

// =====================================================================
//  UI moderne (panele xhami të errët) me IMGUI – nuk kërkon asnjë paketë
//  (as TextMeshPro, as Unity UI). Projektuar për 1920x1080 dhe shkallëzohet.
// =====================================================================
public class LSUI : MonoBehaviour
{
    public static readonly Color Glass = new Color(.055f, .07f, .095f, .82f);
    public static readonly Color Glass2 = new Color(1, 1, 1, .09f);
    public static readonly Color Ink = new Color(.95f, .96f, .94f);
    public static readonly Color Ink2 = new Color(.95f, .96f, .94f, .7f);
    public static readonly Color Acc = new Color(.78f, .96f, .42f);

    public class B { public string label; public bool primary; public Action act; public B(string l, bool p, Action a) { label = l; primary = p; act = a; } }
    public class Card { public string title, body; public Color color; public bool selected; public Action onClick; }
    class ToastItem { public string msg; public float t; }
    class Floater { public string s; public Color c; public float size, age; public Vector3 world; }

    public Action OnSkip;
    Texture2D roundTex, vigTex, whiteTex;
    GUIStyle sPanel, sBtn, sBtnP;
    readonly Dictionary<string, GUIStyle> textStyles = new Dictionary<string, GUIStyle>();
    float scale = 1, W = 1920, Hh = 1080;
    Camera cam;

    // gjendja e HUD
    bool hudOn;
    string heroName = "", power = "", objTop = "", obj = "", clock = "Dita", prompt, dialog, bossName = "";
    float hp, mhp = 1, w, mw = 1, bloom, bossFrac = -1, hurtA;
    int seeds, can, canMax = 2, mem, scrap;
    float fCd, fMax = 1, rCd, rMax = 1; bool fActive;
    readonly List<ToastItem> toasts = new List<ToastItem>();
    readonly List<Floater> floaters = new List<Floater>();

    // menyja
    bool menuOn, menuLeft, menuVertical; float menuDim;
    string mTitle, mSub; string[] mParas; List<Card> mCards; List<B> mButtons;

    // kinematika
    bool cineOn, gateOn; string capText = ""; float capA, logoA;

    // ------------------------------------------------------------------ ndërtimi
    public void Build()
    {
        whiteTex = Texture2D.whiteTexture;
        int S = 64, R = 18;
        roundTex = new Texture2D(S, S, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < S; y++)
            for (int x = 0; x < S; x++)
            {
                float dx = Mathf.Max(0, Mathf.Max(R - x - .5f, x + .5f - (S - R))), dy = Mathf.Max(0, Mathf.Max(R - y - .5f, y + .5f - (S - R)));
                roundTex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(R - Mathf.Sqrt(dx * dx + dy * dy) + .5f)));
            }
        roundTex.Apply();
        int V = 128; vigTex = new Texture2D(V, V, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < V; y++) for (int x = 0; x < V; x++)
            {
                float dx = (x - V / 2f) / (V / 2f), dy = (y - V / 2f) / (V / 2f), d = Mathf.Sqrt(dx * dx + dy * dy);
                vigTex.SetPixel(x, y, new Color(1, 1, 1, Mathf.SmoothStep(0, 1, (d - .55f) / .6f)));
            }
        vigTex.Apply();
    }

    void EnsureStyles()
    {
        if (sPanel != null) return;
        sPanel = new GUIStyle { normal = { background = roundTex }, border = new RectOffset(18, 18, 18, 18) };
        sBtn = new GUIStyle { normal = { background = roundTex, textColor = Ink }, hover = { background = roundTex, textColor = Color.white }, active = { background = roundTex, textColor = Ink },
            border = new RectOffset(18, 18, 18, 18), alignment = TextAnchor.MiddleCenter, fontSize = 24, fontStyle = FontStyle.Bold, wordWrap = true, padding = new RectOffset(16, 16, 8, 8) };
        sBtnP = new GUIStyle(sBtn); sBtnP.normal.textColor = new Color(.05f, .1f, .07f); sBtnP.hover.textColor = Color.black; sBtnP.active.textColor = new Color(.05f, .1f, .07f);
    }

    GUIStyle Txt(int size, TextAnchor al = TextAnchor.UpperLeft, bool bold = false, bool wrap = true)
    {
        string key = size + "|" + al + "|" + bold + "|" + wrap;
        if (!textStyles.TryGetValue(key, out var s))
        {
            s = new GUIStyle { fontSize = size, alignment = al, fontStyle = bold ? FontStyle.Bold : FontStyle.Normal, wordWrap = wrap, richText = true, clipping = TextClipping.Overflow };
            s.normal.textColor = Color.white;
            textStyles[key] = s;
        }
        return s;
    }

    void Panel(Rect r, Color c) { var old = GUI.color; GUI.color = c; GUI.Box(r, GUIContent.none, sPanel); GUI.color = old; }
    void Label(Rect r, string s, int size, Color c, TextAnchor al = TextAnchor.UpperLeft, bool bold = false, bool shadow = false)
    {
        var st = Txt(size, al, bold); var old = GUI.color;
        if (shadow) { GUI.color = new Color(0, 0, 0, c.a * .8f); GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), s, st); }
        GUI.color = c; GUI.Label(r, s, st); GUI.color = old;
    }
    void Bar(Rect r, float frac, Color c)
    {
        Panel(r, new Color(1, 1, 1, .13f));
        frac = Mathf.Clamp01(frac);
        if (frac > .01f) Panel(new Rect(r.x, r.y, Mathf.Max(r.height, r.width * frac), r.height), c);
    }
    bool Button(Rect r, string label, bool primary)
    {
        var old = GUI.color; GUI.color = primary ? Acc : new Color(1, 1, 1, .14f);
        bool hit = GUI.Button(r, label, primary ? sBtnP : sBtn);
        GUI.color = old;
        if (hit) LSAudio.Play("pick");
        return hit;
    }

    // ------------------------------------------------------------------ API për lojën
    public void ShowHUD(bool on) { hudOn = on; }
    public void SetStatus(string n, float h, float mh, float wa, float mwa, float bl, string pw) { heroName = n; hp = h; mhp = Mathf.Max(1, mh); w = wa; mw = Mathf.Max(1, mwa); bloom = bl; power = pw; }
    public void SetSlots(int s, int c, int cm, int m, int sc) { seeds = s; can = c; canMax = cm; mem = m; scrap = sc; }
    public void SetObjective(string top, string main) { objTop = top; obj = main; }
    public void SetClock(string s) { clock = s; }
    public void SetBoss(string n, float frac) { bossName = n; bossFrac = frac; }
    public void SetAbilities(float fc, float fm, bool fa, float rc, float rm, float bl) { fCd = fc; fMax = fm; fActive = fa; rCd = rc; rMax = rm; bloom = bl; }
    public void Prompt(string s) { prompt = s; }
    public void Dialog(string s) { dialog = s; }
    public void Hurt() { hurtA = .55f; }
    public void Toast(string msg) { toasts.Add(new ToastItem { msg = msg }); if (toasts.Count > 4) toasts.RemoveAt(0); }
    public void Float(Vector3 world, string s, Color c, float size = 30)
    {
        if (floaters.Count > 40) floaters.RemoveAt(0);
        floaters.Add(new Floater { world = world, s = s, c = c, size = size });
    }
    public void Tick(float dt, Camera c)
    {
        cam = c; hurtA = Mathf.Max(0, hurtA - dt * 2.5f);
        for (int i = toasts.Count - 1; i >= 0; i--) { toasts[i].t += dt; if (toasts[i].t > 3.3f) toasts.RemoveAt(i); }
        for (int i = floaters.Count - 1; i >= 0; i--) { var f = floaters[i]; f.age += dt; f.world += Vector3.up * dt * 1.4f; if (f.age > 1.1f) floaters.RemoveAt(i); }
    }

    public void Menu(string title, string sub, string[] paragraphs, List<Card> cards, List<B> buttons, bool leftSide = false, float dim = .7f, bool vertical = false)
    {
        menuOn = true; mTitle = title; mSub = sub; mParas = paragraphs; mCards = cards; mButtons = buttons; menuLeft = leftSide; menuDim = dim; menuVertical = vertical;
    }
    public void CloseMenu() { menuOn = false; }
    public bool MenuOpen => menuOn;

    public void CineVisible(bool on, bool gate) { cineOn = on; gateOn = gate; if (!on) { capA = 0; logoA = 0; } }
    public void CineCaption(string s, float a) { if (s != null) capText = s; capA = a; }
    public void CineLogo(float a) { logoA = a; }

    // ------------------------------------------------------------------ vizatimi
    void OnGUI()
    {
        if (roundTex == null) return;
        EnsureStyles();
        scale = Screen.height / 1080f; W = Screen.width / scale; Hh = 1080;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1));
        GUI.depth = 0;

        var old = GUI.color;
        GUI.color = new Color(0, 0, 0, .45f); GUI.DrawTexture(new Rect(0, 0, W, Hh), vigTex, ScaleMode.StretchToFill); GUI.color = old;
        if (hurtA > 0) { GUI.color = new Color(1, .15f, .15f, hurtA); GUI.DrawTexture(new Rect(0, 0, W, Hh), vigTex, ScaleMode.StretchToFill); GUI.color = old; }

        if (hudOn && !cineOn) DrawHUD();
        if (menuOn && !cineOn) DrawMenu();
        if (cineOn) DrawCine();
    }

    void DrawHUD()
    {
        // statusi
        Panel(new Rect(18, 18, 330, 210), Glass);
        Label(new Rect(36, 26, 300, 36), heroName, 28, Ink, TextAnchor.UpperLeft, true);
        float y = 70;
        DrawStat(ref y, "Jeta", Mathf.CeilToInt(hp) + "/" + Mathf.RoundToInt(mhp), hp / mhp, new Color(1f, .42f, .42f));
        DrawStat(ref y, "Uji", Mathf.FloorToInt(w) + "/" + Mathf.RoundToInt(mw), w / mw, new Color(.25f, .71f, 1f));
        DrawStat(ref y, "Bloom · Q", bloom >= 100 ? "GATI!" : Mathf.FloorToInt(bloom) + "%", bloom / 100f, Acc);
        if (!string.IsNullOrEmpty(power)) Label(new Rect(36, 198, 300, 26), power, 18, Acc);

        // slotet
        string[] lab = { "Fara", "Kova", "Kujtime", "Hekur" };
        string[] val = { seeds.ToString(), can + "/" + canMax, mem + "/8", scrap.ToString() };
        for (int i = 0; i < 4; i++)
        {
            var r = new Rect(18 + i * 84, 240, 76, 76); Panel(r, Glass);
            Label(new Rect(r.x, r.y + 8, r.width, 36), val[i], 30, Ink, TextAnchor.UpperCenter, true);
            Label(new Rect(r.x, r.y + 48, r.width, 24), lab[i], 15, Ink2, TextAnchor.UpperCenter);
        }

        // objektivi
        var o = new Rect(W / 2 - 400, 18, 800, 86); Panel(o, Glass);
        Label(new Rect(o.x + 10, o.y + 10, o.width - 20, 26), objTop, 18, Ink2, TextAnchor.UpperCenter);
        Label(new Rect(o.x + 10, o.y + 40, o.width - 20, 40), obj, 26, Ink, TextAnchor.UpperCenter, true);

        // ora
        var ck = new Rect(W - 218, 18, 200, 60); Panel(ck, Glass);
        Label(ck, clock, 24, Ink, TextAnchor.MiddleCenter, true);

        // bosi
        if (bossFrac >= 0)
        {
            var b = new Rect(W / 2 - 320, 118, 640, 72); Panel(b, Glass);
            Label(new Rect(b.x, b.y + 8, b.width, 30), bossName, 22, Ink, TextAnchor.UpperCenter, true);
            Bar(new Rect(b.x + 20, b.y + 44, b.width - 40, 14), bossFrac, new Color(1f, .45f, .2f));
        }

        // aftësitë
        string[] ak = { "F\nMburojë", "R\nBombë", "Q\nBloom" };
        float[] cd = { fActive ? 0 : fCd / Mathf.Max(.01f, fMax), rCd / Mathf.Max(.01f, rMax), 1 - bloom / 100f };
        for (int i = 0; i < 3; i++)
        {
            var r = new Rect(18 + i * 104, Hh - 112, 94, 94); Panel(r, i == 0 && fActive ? new Color(.25f, .55f, .8f, .85f) : Glass);
            float k = Mathf.Clamp01(cd[i]);
            if (k > 0) { var old = GUI.color; GUI.color = new Color(0, 0, 0, .55f); GUI.DrawTexture(new Rect(r.x, r.y + r.height * (1 - k), r.width, r.height * k), whiteTex); GUI.color = old; }
            Label(r, ak[i], 20, Ink, TextAnchor.MiddleCenter, true);
        }

        // njoftimet
        for (int i = 0; i < toasts.Count; i++)
        {
            var t = toasts[i]; float a = t.t < .2f ? t.t / .2f : t.t > 2.8f ? Mathf.Max(0, 1 - (t.t - 2.8f) / .5f) : 1;
            float tw = Mathf.Min(900, 60 + t.msg.Length * 11.5f); var r = new Rect(W / 2 - tw / 2, 210 + i * 60, tw, 52);
            Panel(r, new Color(Glass.r, Glass.g, Glass.b, Glass.a * a));
            Label(r, t.msg, 22, new Color(Ink.r, Ink.g, Ink.b, a), TextAnchor.MiddleCenter, true);
        }

        // numrat lundrues
        if (cam != null)
            foreach (var f in floaters)
            {
                var sp = cam.WorldToScreenPoint(f.world); if (sp.z <= 0) continue;
                float x = sp.x / scale, yy = (Screen.height - sp.y) / scale, a = 1 - Mathf.Max(0, (f.age - .6f) / .5f);
                Label(new Rect(x - 150, yy - 25, 300, 50), f.s, Mathf.RoundToInt(f.size), new Color(f.c.r, f.c.g, f.c.b, a), TextAnchor.MiddleCenter, true, true);
            }

        // prompti dhe dialogu
        if (!string.IsNullOrEmpty(prompt))
        {
            float pw = Mathf.Max(300, 60 + prompt.Length * 12); var r = new Rect(W / 2 - pw / 2, Hh - 260, pw, 56);
            Panel(r, Glass); Label(r, prompt, 24, Ink, TextAnchor.MiddleCenter, true);
        }
        if (!string.IsNullOrEmpty(dialog))
        {
            var r = new Rect(W / 2 - 500, Hh - 190, 1000, 166); Panel(r, Glass);
            Label(new Rect(r.x + 24, r.y + 18, r.width - 48, r.height - 30), dialog, 24, Ink);
        }
    }

    void DrawStat(ref float y, string label, string value, float frac, Color c)
    {
        Label(new Rect(36, y, 200, 24), label, 18, Ink2);
        Label(new Rect(36, y, 294, 24), value, 18, Ink, TextAnchor.UpperRight, true);
        Bar(new Rect(36, y + 27, 294, 10), frac, c);
        y += 44;
    }

    void DrawMenu()
    {
        var old = GUI.color; GUI.color = new Color(.02f, .03f, .05f, menuDim); GUI.DrawTexture(new Rect(0, 0, W, Hh), whiteTex); GUI.color = old;
        float cw = menuLeft ? 760 : 1000, pad = 44, inner = cw - pad * 2;
        var al = menuLeft ? TextAnchor.UpperLeft : TextAnchor.UpperCenter;
        int titleSize = mTitle.Length > 18 ? 54 : 72;
        // lartësia e përmbajtjes
        float h = pad;
        if (!string.IsNullOrEmpty(mSub)) h += Txt(22, al, true).CalcHeight(new GUIContent(mSub), inner) + 10;
        h += Txt(titleSize, al, true).CalcHeight(new GUIContent(mTitle), inner) + 16;
        if (mParas != null) foreach (var p in mParas) h += Txt(24, al).CalcHeight(new GUIContent(p), inner) + 14;
        if (mCards != null && mCards.Count > 0) h += 206;
        if (mButtons != null && mButtons.Count > 0) h += menuVertical ? mButtons.Count * 66 + 6 : 72;
        h += pad - 10;
        h = Mathf.Min(h, Hh - 40);
        var card = new Rect(menuLeft ? 90 : W / 2 - cw / 2, Hh / 2 - h / 2, cw, h);
        Panel(card, new Color(.055f, .07f, .095f, .94f));
        float y = card.y + pad, x = card.x + pad;
        if (!string.IsNullOrEmpty(mSub)) { float sh = Txt(22, al, true).CalcHeight(new GUIContent(mSub), inner); Label(new Rect(x, y, inner, sh), mSub, 22, Acc, al, true); y += sh + 10; }
        float th = Txt(titleSize, al, true).CalcHeight(new GUIContent(mTitle), inner); Label(new Rect(x, y, inner, th), mTitle, titleSize, Ink, al, true); y += th + 16;
        if (mParas != null) foreach (var p in mParas) { float ph = Txt(24, al).CalcHeight(new GUIContent(p), inner); Label(new Rect(x, y, inner, ph), p, 24, Ink2, al); y += ph + 14; }
        if (mCards != null && mCards.Count > 0)
        {
            float cwid = 210, total = mCards.Count * cwid + (mCards.Count - 1) * 14, cx = menuLeft ? x : card.x + cw / 2 - total / 2;
            foreach (var c in mCards)
            {
                var r = new Rect(cx, y, cwid, 192);
                Panel(r, c.selected ? new Color(Acc.r, Acc.g, Acc.b, .25f) : Glass2);
                Panel(new Rect(r.x + 16, r.y + 16, 46, 46), c.color);
                Label(new Rect(r.x + 74, r.y + 22, r.width - 84, 40), c.title, 28, Ink, TextAnchor.UpperLeft, true);
                Label(new Rect(r.x + 16, r.y + 72, r.width - 32, r.height - 80), c.body, 16, Ink2);
                if (c.selected) Panel(new Rect(r.x + 10, r.yMax - 8, r.width - 20, 6), Acc);
                if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { LSAudio.Play("pick"); var a = c.onClick; a?.Invoke(); return; }
                cx += cwid + 14;
            }
            y += 206;
        }
        if (mButtons != null && mButtons.Count > 0)
        {
            if (menuVertical)
            {
                foreach (var b in mButtons) { if (Button(new Rect(x, y, inner, 56), b.label, b.primary)) { b.act?.Invoke(); return; } y += 66; }
            }
            else
            {
                float total = 0; foreach (var b in mButtons) total += Mathf.Max(200, 40 + b.label.Length * 13) + 12; total -= 12;
                float bx = menuLeft ? x : card.x + cw / 2 - total / 2;
                foreach (var b in mButtons)
                {
                    float bw = Mathf.Max(200, 40 + b.label.Length * 13);
                    if (Button(new Rect(bx, y, bw, 58), b.label, b.primary)) { b.act?.Invoke(); return; }
                    bx += bw + 12;
                }
            }
        }
    }

    void DrawCine()
    {
        var old = GUI.color;
        if (gateOn)
        {
            GUI.color = new Color(.03f, .05f, .05f, 1); GUI.DrawTexture(new Rect(0, 0, W, Hh), whiteTex); GUI.color = old;
            float pulse = .55f + Mathf.Sin(Time.unscaledTime * 3) * .35f;
            Label(new Rect(0, Hh / 2 - 120, W, 160), "The Last Seed", 120, Acc, TextAnchor.MiddleCenter, true);
            Label(new Rect(0, Hh / 2 + 50, W, 50), "Kliko ose shtyp një tast për të filluar", 30, new Color(1, 1, 1, pulse), TextAnchor.MiddleCenter);
            return;
        }
        GUI.color = Color.black; GUI.DrawTexture(new Rect(0, 0, W, 130), whiteTex); GUI.DrawTexture(new Rect(0, Hh - 130, W, 130), whiteTex); GUI.color = old;
        if (capA > 0) Label(new Rect(W / 2 - 700, Hh - 330, 1400, 150), capText, 36, new Color(1, 1, 1, capA), TextAnchor.MiddleCenter, false, true);
        if (logoA > 0)
        {
            Label(new Rect(0, Hh / 2 - 130, W, 180), "The Last Seed", 140, new Color(Acc.r, Acc.g, Acc.b, logoA), TextAnchor.MiddleCenter, true, true);
            Label(new Rect(0, Hh / 2 + 50, W, 50), "F A R A   E   F U N D I T", 30, new Color(1, 1, 1, logoA), TextAnchor.MiddleCenter, false, true);
        }
        if (Button(new Rect(W - 200, Hh - 210, 170, 52), "Kalo  ›", false)) OnSkip?.Invoke();
    }
}
