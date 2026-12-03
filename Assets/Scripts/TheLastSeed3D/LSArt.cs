using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// =====================================================================
//  Modelet 3D të ndërtuara nga kodi (pa asete të jashtme) + materialet URP
// =====================================================================
public static class LSArt
{
    static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();
    static Shader lit, unlit;
    static Mesh coneMesh;

    static Shader Lit
    {
        get
        {
            if (lit == null) lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null) lit = Shader.Find("Standard");
            return lit;
        }
    }

    /// <summary>Material URP Lit me ngjyrë; emis = shkëlqim, alpha &lt; 1 = transparent.</summary>
    public static Material Mat(Color c, float emis = 0, float metal = .1f, float smooth = .45f, float alpha = 1f)
    {
        string key = ColorUtility.ToHtmlStringRGBA(c) + "|" + emis + "|" + metal + "|" + smooth + "|" + alpha;
        if (cache.TryGetValue(key, out var m) && m != null) return m;
        m = new Material(Lit);
        m.SetColor("_BaseColor", new Color(c.r, c.g, c.b, alpha));
        m.SetColor("_Color", new Color(c.r, c.g, c.b, alpha));
        m.SetFloat("_Metallic", metal);
        m.SetFloat("_Smoothness", smooth);
        m.SetFloat("_Glossiness", smooth);
        if (emis > 0)
        {
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            m.SetColor("_EmissionColor", c * emis);
        }
        if (alpha < 1f) MakeTransparent(m);
        cache[key] = m;
        return m;
    }

    /// <summary>Kopje e pavarur e materialit (për ndryshime gjatë lojës, p.sh. shkëlqim që pulson).</summary>
    public static Material Unique(Color c, float emis = 0, float metal = .1f, float smooth = .45f, float alpha = 1f)
    {
        return new Material(Mat(c, emis, metal, smooth, alpha));
    }

    public static void MakeTransparent(Material m)
    {
        m.SetFloat("_Surface", 1);
        m.SetFloat("_Blend", 0);
        m.SetOverrideTag("RenderType", "Transparent");
        m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        m.SetInt("_ZWrite", 0);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.DisableKeyword("_ALPHATEST_ON");
        m.SetFloat("_Mode", 3);
        m.EnableKeyword("_ALPHABLEND_ON");
        m.renderQueue = (int)RenderQueue.Transparent;
    }

    public static void SetEmission(Material m, Color c, float k)
    {
        if (m == null) return;
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", c * k);
    }

    public static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }

    // ------------------------------------------------------------------ primitivët
    public static GameObject P(PrimitiveType t, Transform par, Material m, Vector3 pos, Vector3 scl, Vector3? rot = null)
    {
        var g = GameObject.CreatePrimitive(t);
        var col = g.GetComponent<Collider>();
        if (col != null) Object.Destroy(col);
        g.transform.SetParent(par, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scl;
        if (rot.HasValue) g.transform.localEulerAngles = rot.Value;
        var r = g.GetComponent<MeshRenderer>();
        r.sharedMaterial = m;
        r.shadowCastingMode = m != null && m.renderQueue >= 3000 ? ShadowCastingMode.Off : ShadowCastingMode.On;
        return g;
    }
    public static GameObject Sph(Transform p, Material m, Vector3 pos, Vector3 s) => P(PrimitiveType.Sphere, p, m, pos, s);
    public static GameObject Cyl(Transform p, Material m, Vector3 pos, Vector3 s, Vector3? rot = null) => P(PrimitiveType.Cylinder, p, m, pos, s, rot);
    public static GameObject Box(Transform p, Material m, Vector3 pos, Vector3 s, Vector3? rot = null) => P(PrimitiveType.Cube, p, m, pos, s, rot);

    public static GameObject Cone(Transform par, Material m, Vector3 pos, Vector3 s, Vector3? rot = null)
    {
        if (coneMesh == null) coneMesh = BuildCone(16);
        var g = new GameObject("Cone");
        g.transform.SetParent(par, false);
        g.transform.localPosition = pos; g.transform.localScale = s;
        if (rot.HasValue) g.transform.localEulerAngles = rot.Value;
        g.AddComponent<MeshFilter>().sharedMesh = coneMesh;
        var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = m;
        return g;
    }

    static Mesh BuildCone(int n)
    {
        // koni me lartësi 1 (nga y=-0.5 në 0.5) dhe rreze 0.5
        var v = new List<Vector3>(); var t = new List<int>();
        for (int i = 0; i < n; i++)
        {
            float a0 = i * Mathf.PI * 2 / n, a1 = (i + 1) * Mathf.PI * 2 / n;
            var p0 = new Vector3(Mathf.Cos(a0) * .5f, -.5f, Mathf.Sin(a0) * .5f);
            var p1 = new Vector3(Mathf.Cos(a1) * .5f, -.5f, Mathf.Sin(a1) * .5f);
            int b = v.Count;
            v.Add(p0); v.Add(new Vector3(0, .5f, 0)); v.Add(p1);
            t.Add(b); t.Add(b + 1); t.Add(b + 2);
            b = v.Count;
            v.Add(p1); v.Add(new Vector3(0, -.5f, 0)); v.Add(p0);
            t.Add(b); t.Add(b + 1); t.Add(b + 2);
        }
        var m = new Mesh { name = "LSCone" };
        m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
        return m;
    }

    static Transform G(string name, Transform par = null)
    {
        var g = new GameObject(name).transform;
        if (par != null) g.SetParent(par, false);
        return g;
    }

    // ------------------------------------------------------------------ roboti i lojtarit
    public class Bot
    {
        public Transform root, body, head, armL, armR, ant;
        public List<Transform> wheels = new List<Transform>();
        public List<Transform> eyes = new List<Transform>();
        public List<Transform> smile = new List<Transform>();
        public Material seedMat, eyeMat;
        public GameObject shield;
    }

    public static Bot Robot(Color col)
    {
        var b = new Bot();
        b.root = G("Lojtari");
        b.body = G("Trupi", b.root);
        Color dark = Hex("#2b3138"), steel = Hex("#b9c4cc"), white = Hex("#f2f4f6"), light = Color.Lerp(col, Color.white, .35f);
        var mDark = Mat(dark, 0, .1f, .2f); var mSteel = Mat(steel, 0, .6f, .7f); var mCol = Mat(col, 0, .25f, .65f); var mWhite = Mat(white, 0, .05f, .75f);
        for (int s = -1; s <= 1; s += 2)
        {
            Sph(b.root, mDark, new Vector3(s * .4f, .24f, 0), new Vector3(.3f, .46f, 1.02f));
            for (int k = 0; k < 3; k++)
            {
                var w = Cyl(b.root, mSteel, new Vector3(s * .56f, .22f, -.3f + k * .3f), new Vector3(.3f, .04f, .3f), new Vector3(0, 0, 90));
                Cyl(w.transform, mCol, new Vector3(0, .6f, 0), new Vector3(.45f, .3f, .45f));
                b.wheels.Add(w.transform);
            }
        }
        Sph(b.body, mCol, new Vector3(0, .78f, 0), new Vector3(.92f, .78f, .78f));
        Sph(b.body, Mat(light, 0, .1f, .6f), new Vector3(0, .74f, .28f), new Vector3(.5f, .44f, .28f));
        Sph(b.body, Mat(Hex("#7cff6a"), 2.2f), new Vector3(-.1f, .78f, .42f), Vector3.one * .06f);
        Sph(b.body, Mat(Hex("#ffd23f"), 2.2f), new Vector3(0, .78f, .42f), Vector3.one * .06f);
        Sph(b.body, Mat(Hex("#5ad8ff"), 2.2f), new Vector3(.1f, .78f, .42f), Vector3.one * .06f);
        Cyl(b.body, Mat(Hex("#9fdcff"), 0, 0, .9f, .55f), new Vector3(0, .86f, -.42f), new Vector3(.32f, .25f, .32f));
        Cyl(b.body, Mat(Hex("#3fb6ff"), .8f), new Vector3(0, .78f, -.42f), new Vector3(.26f, .16f, .26f));
        Sph(b.body, mSteel, new Vector3(0, 1.12f, -.42f), new Vector3(.3f, .12f, .3f));
        b.armL = G("KrahuM", b.body); b.armL.localPosition = new Vector3(-.5f, .9f, .02f);
        b.armR = G("KrahuD", b.body); b.armR.localPosition = new Vector3(.5f, .9f, .02f);
        foreach (var a in new[] { b.armL, b.armR })
        {
            Sph(a, mSteel, Vector3.zero, Vector3.one * .2f);
            Cyl(a, mCol, new Vector3(0, -.2f, 0), new Vector3(.12f, .16f, .12f));
            Sph(a, mWhite, new Vector3(0, -.42f, 0), new Vector3(.18f, .16f, .18f));
        }
        Cyl(b.body, mSteel, new Vector3(0, 1.2f, 0), new Vector3(.24f, .07f, .24f));
        b.head = G("Koka", b.body); b.head.localPosition = new Vector3(0, 1.56f, 0);
        Sph(b.head, mWhite, Vector3.zero, new Vector3(.94f, .8f, .84f));
        Sph(b.head, Mat(Hex("#121c26"), 0, .5f, .9f), new Vector3(0, .02f, .22f), new Vector3(.68f, .44f, .42f));
        b.eyeMat = Mat(Hex("#5af0ff"), 2.4f);
        for (int s = -1; s <= 1; s += 2) b.eyes.Add(Sph(b.head, b.eyeMat, new Vector3(s * .13f, .05f, .42f), new Vector3(.13f, .17f, .05f)).transform);
        // buzëqeshja: harku me 5 pika që ndriçojnë
        for (int i = 0; i < 5; i++)
        {
            float a = Mathf.Lerp(-.9f, .9f, i / 4f);
            b.smile.Add(Sph(b.head, b.eyeMat, new Vector3(Mathf.Sin(a) * .12f, -.1f - Mathf.Cos(a) * .05f + .05f, .43f), new Vector3(.045f, .035f, .03f)).transform);
        }
        for (int s = -1; s <= 1; s += 2) Cyl(b.head, mCol, new Vector3(s * .47f, 0, 0), new Vector3(.2f, .04f, .2f), new Vector3(0, 0, 90));
        b.ant = G("Antena", b.head); b.ant.localPosition = new Vector3(0, .36f, 0);
        Cyl(b.ant, mSteel, new Vector3(0, .2f, 0), new Vector3(.04f, .2f, .04f));
        Sph(b.ant, Mat(Hex("#6fd65a")), new Vector3(.1f, .34f, 0), new Vector3(.22f, .05f, .11f));
        b.seedMat = Unique(Hex("#9dff4a"), 1.6f);
        Sph(b.ant, b.seedMat, new Vector3(0, .46f, 0), new Vector3(.17f, .22f, .17f));
        b.shield = Sph(b.root, Mat(Hex("#7fd3ff"), 1f, 0, .9f, .28f), new Vector3(0, 1.1f, 0), Vector3.one * 2.8f);
        b.shield.SetActive(false);
        return b;
    }

    // ------------------------------------------------------------------ armiqtë
    public static Transform Enemy(string type, int lv)
    {
        var g = G("Armik_" + type);
        switch (type)
        {
            case "beetle":
                Sph(g, Mat(Hex("#9c4a1f"), 0, .3f, .55f), new Vector3(0, .55f, 0), new Vector3(1.3f, .85f, 1.75f));
                Sph(g, Mat(Hex("#3b2214")), new Vector3(0, .48f, .9f), new Vector3(.62f, .52f, .52f));
                for (int s = -1; s <= 1; s += 2) Sph(g, Mat(Hex("#ff3b1f"), 2.2f), new Vector3(s * .16f, .58f, 1.12f), Vector3.one * .13f);
                for (int i = 0; i < 3; i++) for (int s = -1; s <= 1; s += 2)
                        Box(g, Mat(Hex("#2b1a10")), new Vector3(s * .75f, .24f, -.45f + i * .42f), new Vector3(.6f, .08f, .09f), new Vector3(0, 0, s * 30));
                break;
            case "shroom":
                Cyl(g, Mat(Hex("#e9dcc0")), new Vector3(0, .7f, 0), new Vector3(.55f, .7f, .55f));
                Sph(g, Mat(Hex("#8f2f2a"), 0, 0, .5f), new Vector3(0, 1.5f, 0), new Vector3(2f, 1.1f, 2f));
                for (int i = 0; i < 6; i++) { float a = i / 6f * Mathf.PI * 2; Sph(g, Mat(Hex("#f5ecd8")), new Vector3(Mathf.Cos(a) * .62f, 1.86f, Mathf.Sin(a) * .62f), new Vector3(.24f, .12f, .24f)); }
                for (int s = -1; s <= 1; s += 2) Sph(g, Mat(Hex("#ffe14a"), 1.8f), new Vector3(s * .13f, .92f, .27f), new Vector3(.13f, .18f, .08f));
                break;
            case "slime":
                Sph(g, Mat(Hex("#7dff4a"), .3f, 0, .9f, .8f), new Vector3(0, .6f, 0), new Vector3(1.5f, 1.2f, 1.5f));
                Sph(g, Mat(Hex("#3a8a20")), new Vector3(0, .55f, 0), new Vector3(.6f, .5f, .6f));
                for (int s = -1; s <= 1; s += 2) Sph(g, Mat(Hex("#102010")), new Vector3(s * .25f, .82f, .62f), new Vector3(.18f, .24f, .1f));
                break;
            case "wolf":
            {
                Color fur = lv == 2 ? Hex("#dfeaf5") : Hex("#5a524c");
                Box(g, Mat(fur), new Vector3(0, .95f, 0), new Vector3(.75f, .65f, 1.5f));
                Box(g, Mat(fur * .9f), new Vector3(0, 1.2f, .95f), new Vector3(.55f, .5f, .6f));
                Box(g, Mat(fur * .8f), new Vector3(0, 1.08f, 1.32f), new Vector3(.3f, .25f, .35f));
                for (int s = -1; s <= 1; s += 2) { Cone(g, Mat(fur), new Vector3(s * .17f, 1.58f, .9f), new Vector3(.16f, .32f, .16f)); Sph(g, Mat(Hex("#37e0ff"), 2.5f), new Vector3(s * .14f, 1.28f, 1.25f), Vector3.one * .1f); }
                foreach (var p in new[] { new Vector2(-.25f, .5f), new Vector2(.25f, .5f), new Vector2(-.25f, -.5f), new Vector2(.25f, -.5f) })
                    Box(g, Mat(fur * .85f), new Vector3(p.x, .35f, p.y), new Vector3(.18f, .7f, .18f));
                break;
            }
            case "drone":
            {
                var n = G("Brenda", g); n.localPosition = new Vector3(0, 0, 0);
                Sph(n, Mat(Hex("#b8c6d4"), 0, .6f, .7f), Vector3.zero, new Vector3(1.1f, .8f, 1.1f));
                Cyl(n, Mat(Hex("#46e6ff"), 1.5f), Vector3.zero, new Vector3(1.8f, .03f, 1.8f));
                Sph(n, Mat(Hex("#ff2b55"), 2.5f), new Vector3(0, -.05f, .45f), new Vector3(.3f, .3f, .2f));
                for (int s = -1; s <= 1; s += 2) Cyl(n, Mat(Hex("#333a40")), new Vector3(s * 1.1f, .25f, 0), new Vector3(.6f, .02f, .6f));
                break;
            }
            case "imp":
                Sph(g, Mat(Hex("#d8341c"), .35f), new Vector3(0, .75f, 0), Vector3.one * 1.1f);
                for (int s = -1; s <= 1; s += 2)
                {
                    Cone(g, Mat(Hex("#2a120c")), new Vector3(s * .28f, 1.38f, 0), new Vector3(.16f, .45f, .16f), new Vector3(0, 0, -s * 20));
                    Sph(g, Mat(Hex("#ffe14a"), 2.5f), new Vector3(s * .18f, .88f, .45f), new Vector3(.16f, .16f, .08f));
                    Box(g, Mat(Hex("#8c1d0e")), new Vector3(s * .25f, .2f, 0), new Vector3(.15f, .4f, .15f));
                }
                Cone(g, Mat(Hex("#ff8a2a"), 1.5f, 0, .5f, .85f), new Vector3(0, 1.42f, -.12f), new Vector3(.42f, .6f, .42f));
                break;
            default: // golem
            {
                var dk = Mat(Hex("#3a302b"), 0, 0, .2f); var dk2 = Mat(Hex("#2c2420"), 0, 0, .2f);
                Sph(g, dk, new Vector3(0, 3.3f, 0), new Vector3(3.4f, 3.2f, 2.8f));
                Sph(g, dk2, new Vector3(0, 5.5f, .3f), new Vector3(2f, 1.8f, 1.8f));
                Sph(g, Mat(Hex("#ff6a00"), 2.5f), new Vector3(0, 3.4f, 1.25f), new Vector3(1.1f, 1.1f, .8f));
                for (int s = -1; s <= 1; s += 2)
                {
                    Sph(g, Mat(Hex("#ffd23f"), 3f), new Vector3(s * .45f, 5.6f, 1.08f), new Vector3(.35f, .25f, .2f));
                    var arm = G(s < 0 ? "KrahuM" : "KrahuD", g); arm.localPosition = new Vector3(s * 2.5f, 4.4f, 0);
                    Sph(arm, dk, new Vector3(0, -1.2f, 0), new Vector3(1.4f, 2.9f, 1.4f));
                    Sph(g, dk2, new Vector3(s * 1f, 1f, 0), new Vector3(1.4f, 2f, 1.4f));
                }
                break;
            }
        }
        return g;
    }

    // ------------------------------------------------------------------ miqtë (NPC)
    public static Transform NPC(string kind)
    {
        var g = G("Mik_" + kind);
        switch (kind)
        {
            case "bolt":
            {
                var bot = Robot(Hex("#9a7b4f"));
                bot.root.SetParent(g, false); bot.root.localScale = Vector3.one * 1.25f;
                Object.Destroy(bot.shield);
                SetEmission(bot.seedMat, Hex("#ffd23f"), 1.6f);
                break;
            }
            case "frog":
                Cyl(g, Mat(Hex("#3f8f3a")), new Vector3(0, .05f, 0), new Vector3(2.4f, .05f, 2.4f));
                Sph(g, Mat(Hex("#5cc94a")), new Vector3(0, .6f, 0), new Vector3(1.2f, .9f, 1.1f));
                for (int s = -1; s <= 1; s += 2) { Sph(g, Mat(Color.white), new Vector3(s * .3f, 1.05f, .25f), Vector3.one * .38f); Sph(g, Mat(Hex("#111111")), new Vector3(s * .3f, 1.08f, .43f), new Vector3(.16f, .16f, .08f)); }
                Cone(g, Mat(Hex("#e0b55a")), new Vector3(0, 1.3f, 0), new Vector3(.45f, .35f, .45f));
                break;
            case "yeti":
                Sph(g, Mat(Hex("#f5f8fb")), new Vector3(0, 1.3f, 0), new Vector3(1.6f, 2f, 1.4f));
                Sph(g, Mat(Hex("#f5f8fb")), new Vector3(0, 2.55f, 0), Vector3.one * 1.05f);
                Sph(g, Mat(Hex("#7fa8d0")), new Vector3(0, 2.5f, .38f), new Vector3(.7f, .6f, .3f));
                for (int s = -1; s <= 1; s += 2) { Sph(g, Mat(Hex("#111111")), new Vector3(s * .15f, 2.6f, .52f), new Vector3(.1f, .1f, .05f)); Sph(g, Mat(Hex("#f5f8fb")), new Vector3(s * .95f, 1.3f, 0), new Vector3(.5f, 1.4f, .5f)); }
                Box(g, Mat(Hex("#d23f3f")), new Vector3(0, 1.95f, 0), new Vector3(1.25f, .25f, 1.1f));
                break;
            default: // bird
                Cyl(g, Mat(Hex("#3b302c")), new Vector3(0, .3f, 0), new Vector3(.9f, .3f, .9f));
                Sph(g, Mat(Hex("#ff7a1a"), .6f), new Vector3(0, 1.2f, 0), new Vector3(.9f, 1.2f, .9f));
                Sph(g, Mat(Hex("#ffb03a"), .6f), new Vector3(0, 2f, .15f), Vector3.one * .65f);
                Cone(g, Mat(Hex("#ffd23f")), new Vector3(0, 1.95f, .55f), new Vector3(.18f, .35f, .18f), new Vector3(90, 0, 0));
                for (int s = -1; s <= 1; s += 2) { Box(g, Mat(Hex("#ff5a1a"), .8f), new Vector3(s * .7f, 1.3f, 0), new Vector3(1f, .1f, .6f)); Sph(g, Mat(Hex("#111111")), new Vector3(s * .17f, 2.05f, .42f), new Vector3(.08f, .08f, .05f)); }
                Cone(g, Mat(Hex("#ffd23f"), 1.5f), new Vector3(0, 2.5f, 0), new Vector3(.25f, .5f, .25f));
                break;
        }
        return g;
    }

    // ------------------------------------------------------------------ dekori
    public static Transform Decor(string t, float s, Color rock, int lv, out float radius)
    {
        var g = G("Dekor_" + t);
        radius = 1f * s;
        switch (t)
        {
            case "deadtree":
            {
                var bark = Mat(Hex("#3e3024"));
                Cyl(g, bark, new Vector3(0, 1.6f * s, 0), new Vector3(.35f * s, 1.6f * s, .35f * s));
                for (int i = 0; i < 3; i++) Box(g, bark, new Vector3((i - 1) * .4f * s, (2.2f + i * .4f) * s, 0), new Vector3(.12f * s, 1.4f * s, .12f * s), new Vector3(0, i * 97, ((i - 1) * 46) + 12));
                radius = .5f * s; break;
            }
            case "pine":
                Cyl(g, Mat(Hex("#5a3f2a")), new Vector3(0, .6f * s, 0), new Vector3(.4f * s, .6f * s, .4f * s));
                for (int i = 0; i < 3; i++) Cone(g, Mat(i == 2 && lv == 2 ? Hex("#f5fbff") : Hex("#2f5d4a")), new Vector3(0, (1.6f + i * 1.1f) * s, 0), new Vector3((2.6f - i * .7f) * s, 1.8f * s, (2.6f - i * .7f) * s));
                radius = .9f * s; break;
            case "gshroom":
            {
                Cyl(g, Mat(Hex("#d8cdb0")), new Vector3(0, 1.8f * s, 0), new Vector3(.6f * s, 1.8f * s, .6f * s));
                Color cap = new[] { Hex("#3a8a9a"), Hex("#9a3a7a"), Hex("#5a4a9a") }[Random.Range(0, 3)];
                Sph(g, Mat(cap, .15f), new Vector3(0, 3.6f * s, 0), new Vector3(4f * s, 1.6f * s, 4f * s));
                for (int i = 0; i < 4; i++) Sph(g, Mat(Hex("#c6ff6a"), 2f), new Vector3(Mathf.Cos(i * 1.6f) * 1.3f * s, 3.3f * s, Mathf.Sin(i * 1.6f) * 1.3f * s), Vector3.one * .3f * s);
                radius = .5f * s; break;
            }
            case "crystal":
                for (int i = 0; i < 4; i++) Cone(g, Mat(Hex("#9fe3ff"), .4f, 0, .9f, .85f), new Vector3(Random.Range(-.5f, .5f) * s, 1f * s, Random.Range(-.5f, .5f) * s), new Vector3(.6f * s, Random.Range(1.6f, 3f) * s, .6f * s), new Vector3(Random.Range(-20, 20), 0, Random.Range(-20, 20)));
                radius = .8f * s; break;
            case "basalt":
            {
                int n = Random.Range(3, 6);
                for (int i = 0; i < n; i++) { float h = Random.Range(1.5f, 4.5f) * s; Cyl(g, Mat(Hex("#2a2422")), new Vector3(Random.Range(-.6f, .6f) * s, h / 2, Random.Range(-.6f, .6f) * s), new Vector3(.9f * s, h / 2, .9f * s)); }
                Cyl(g, Mat(Hex("#ff5a00"), 1.6f), new Vector3(0, .04f, 0), new Vector3(2.2f * s, .02f, 2.2f * s));
                radius = 1f * s; break;
            }
            case "ruin":
                Box(g, Mat(Hex("#7a5a3a"), 0, .4f, .3f), new Vector3(0, .6f * s, 0), new Vector3(1.6f * s, 1.2f * s, 1.2f * s));
                Cyl(g, Mat(Hex("#8b4a2b"), 0, .4f, .3f), new Vector3(.4f * s, 1.5f * s, 0), new Vector3(.6f * s, .4f * s, .6f * s));
                radius = 1f * s; break;
            case "grave":
                Box(g, Mat(Hex("#8a877c")), new Vector3(0, .5f * s, 0), new Vector3(.9f * s, 1f * s, .25f * s));
                Cyl(g, Mat(Hex("#8a877c")), new Vector3(0, 1f * s, 0), new Vector3(.9f * s, .125f * s, .9f * s), new Vector3(90, 0, 0));
                Sph(g, Mat(Hex("#5f7a3a")), new Vector3(0, .05f, .1f * s), new Vector3(1.3f * s, .2f * s, .6f * s));
                radius = .6f * s; break;
            default: // rock
            {
                var r = Sph(g, Mat(rock, 0, 0, .15f), new Vector3(0, .4f * s, 0), new Vector3(1.8f * s, 1.3f * s, 1.6f * s));
                r.transform.localEulerAngles = new Vector3(Random.Range(0, 40), Random.Range(0, 360), Random.Range(0, 40));
                radius = .85f * s; break;
            }
        }
        return g;
    }
}
