using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// =====================================================================
//  THE LAST SEED – loja kryesore. Ky komponent ndërton gjithçka nga kodi:
//  botën, robotin, armiqtë, UI-në dhe hyrjen. Mjafton të jetë në skenë
//  (krijohet edhe vetë kur shtyp Play, nëse mungon).
// =====================================================================
public partial class LSGame : MonoBehaviour
{
    // ------------------------------------------------------------------ nisja automatike
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoStart()
    {
        if (FindObjectOfType<LSGame>() == null) new GameObject("TheLastSeed").AddComponent<LSGame>();
    }

    // ------------------------------------------------------------------ llojet e brendshme
    class Pool { public float x, z, r; public string type; public MeshRenderer rend; }
    class Circle { public float x, z, r; public Circle(float x, float z, float r) { this.x = x; this.z = z; this.r = r; } }
    class Shrine { public float x, z, t, spawnT; public int w; public string state = "dead"; public Transform g, dead, sap, ring; public GameObject beam; }
    class Station { public float x, z; public Transform drop; }
    class Chest { public float x, z; public Transform lid; public GameObject glow; public bool open; }
    class Pickup { public string type; public float x, z, ph; public int val; public Transform g; }
    class Enemy
    {
        public string type; public LSEnemyDef D; public Transform g, armL, armR, inner;
        public float x, z, hp, mhp, cd, cc, hitT, ph, wa, wt, rad, atk = 3, slow, born, sc = 1, face;
        public bool forced, small, dead;
    }
    class Proj { public float x, z, vx, vz, dmg, life = 2.2f; public bool fromP; public Transform m; }
    class Part { public Transform m; public Vector3 v; public float life; }
    class Shock { public float x, z, r = 1, max, speed, dmg; public bool hit; public Transform m; public Material mat; }
    class Bomb { public Transform g; public float x0, z0, x1, z1, t; }
    class Flora { public Transform g; public float t, s; }
    class Purif { public float x, z, r, cur, painted; }
    class Dying { public Transform g; public float t; }

    [System.Serializable] class SaveData { public int lvl, ch, scrap, kills, mem; public int[] up = new int[4]; }

    // ------------------------------------------------------------------ gjendja
    LSUI ui; LSAudio au;
    Camera cam; Light sun, lantern;
    Transform world;
    LSLevel[] levels; LSLevel L; int LV;
    string phase = "boot";
    float T;

    const float SZ = 180f; const int SEG = 120; const int TEX = 512;
    readonly List<Pool> pools = new List<Pool>();
    readonly List<Circle> flats = new List<Circle>();
    readonly List<Circle> colliders = new List<Circle>();
    readonly List<Shrine> shrines = new List<Shrine>();
    readonly List<Station> stations = new List<Station>();
    readonly List<Chest> chests = new List<Chest>();
    readonly List<Pickup> pickups = new List<Pickup>();
    readonly List<Enemy> enemies = new List<Enemy>();
    readonly List<Proj> projs = new List<Proj>();
    readonly List<Part> parts = new List<Part>();
    readonly List<Shock> shocks = new List<Shock>();
    readonly List<Bomb> bombs = new List<Bomb>();
    readonly List<Flora> flora = new List<Flora>();
    readonly List<Purif> purified = new List<Purif>();
    readonly List<Dying> dying = new List<Dying>();
    Texture2D groundTex; Color[] groundPix;
    Transform npc, portal, portalSwirl, arrow;
    bool portalOpen;
    Enemy boss;
    int dlgI = -1; float dlgT;

    // lojtari
    LSArt.Bot bot;
    float px, pz, py, vx, vz, face = Mathf.PI, hp = 100, mhp = 100, water = 20, mw = 20, bloom, spd = 9, dmg = 10;
    float dashT, dashCd, dashX, dashZ, inv, shootCd, noW, jz, jv, sq, wph, blink = 2, hurtT, happyT, shT, shCd, bmCd;
    int seeds, can, jumps; const int CANMAX = 2;
    float pwTri, pwSpd, pwSh;
    int ch, scrap, kills, mem, scrapStart; int[] up = new int[4], upStart = new int[4];
    float camYaw, camDist = 16, shakeT, spawnT = 8, repaintT, cineT = 0, clock, NK, greenK; bool nightWas, greening;
    int capIdx = -2;
    const float DAYL = 100, DUSK = 20, NIGHTL = 45, CYC = DAYL + DUSK + NIGHTL;

    // ------------------------------------------------------------------ Unity
    void Start()
    {
        levels = LSData.Levels();
        au = gameObject.AddComponent<LSAudio>();
        ui = gameObject.AddComponent<LSUI>();
        ui.Build();
        ui.OnSkip = EndCine;
        SetupCameraAndLight();
        var s = Load(); ch = s != null ? s.ch : 0;
        BuildLevel(0);
        Gate();
    }

    void SetupCameraAndLight()
    {
        cam = Camera.main;
        if (cam == null) { var cg = new GameObject("Main Camera"); cg.tag = "MainCamera"; cam = cg.AddComponent<Camera>(); cg.AddComponent<AudioListener>(); }
        cam.clearFlags = CameraClearFlags.SolidColor; cam.fieldOfView = 55; cam.nearClipPlane = .1f; cam.farClipPlane = 400;
        foreach (var l in FindObjectsOfType<Light>()) if (l.type == LightType.Directional) { sun = l; break; }
        if (sun == null) { var lg = new GameObject("Dielli"); sun = lg.AddComponent<Light>(); sun.type = LightType.Directional; }
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(48, -35, 0);
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
    }

    void Update()
    {
        float dt = Mathf.Min(Time.deltaTime, .05f);
        T += dt;
        if (phase == "gate") { if (LSInput.AnyKey()) StartCine(); }
        else if (phase == "cine") TickCine(dt);
        else if (phase == "play") { if (LSInput.Pause()) Pause(); else UpdatePlay(dt); }
        else if (phase == "pause") { if (LSInput.Pause()) Resume(); }
        Cosmetic(dt);
        UpdateCamera(dt);
        ui.ShowHUD(phase == "play" || phase == "dead");
        ui.Tick(dt, cam);
        if (phase == "play") HudTick();
    }

    // ------------------------------------------------------------------ ndihmës
    static float SS(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3 - 2 * t); }
    static float Rnd(float a, float b) => Random.Range(a, b);
    static T2 Pick<T2>(T2[] a) => a[Random.Range(0, a.Length)];
    float Noise(float x, float z, int s)
    {
        float a = 0, f = 1, m = .5f;
        for (int i = 0; i < 4; i++) { a += Mathf.PerlinNoise(x * f + s * 17.13f + 100, z * f + s * 9.71f + 100) * m; f *= 2.03f; m *= .5f; }
        return a / .9375f;
    }
    public float H(float x, float z)
    {
        float h = (Noise(x * .035f, z * .035f, LV * 7 + 1) - .5f) * 2f * L.amp + (Noise(x * .12f, z * .12f, LV * 7 + 3) - .5f) * .7f;
        foreach (var f in flats) { float d = Dist(x, z, f.x, f.z); if (d < f.r + 7) h = Mathf.Lerp(0, h, SS(f.r, f.r + 7, d)); }
        foreach (var p in pools) { float d = Dist(x, z, p.x, p.z); if (d < p.r + 3) h = Mathf.Min(h, Mathf.Lerp(-1.3f, h, SS(p.r * .7f, p.r + 3, d))); }
        float e = Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)); if (e > 64) h += Mathf.Pow(e - 64, 1.3f) * .5f;
        return h;
    }
    static float Dist(float ax, float az, float bx, float bz) { float dx = ax - bx, dz = az - bz; return Mathf.Sqrt(dx * dx + dz * dz); }
    Pool InPool(float x, float z) { foreach (var p in pools) if (Dist(x, z, p.x, p.z) < p.r * .95f) return p; return null; }
    void Collide(ref float x, ref float z, float r)
    {
        foreach (var c in colliders)
        {
            float dx = x - c.x, dz = z - c.z, d = Mathf.Sqrt(dx * dx + dz * dz), m = c.r + r;
            if (d < m && d > 1e-4f) { x = c.x + dx / d * m; z = c.z + dz / d * m; }
        }
    }
    bool FreeSpot(float minD, float maxR, float avoidShr, out float fx, out float fz)
    {
        for (int k = 0; k < 60; k++)
        {
            float x = Rnd(-maxR, maxR), z = Rnd(-maxR, maxR);
            if (Mathf.Sqrt(x * x + z * z) < minD) continue;
            bool bad = false;
            foreach (var p in pools) if (Dist(x, z, p.x, p.z) < p.r + 2) { bad = true; break; }
            if (!bad) foreach (var c in colliders) if (Dist(x, z, c.x, c.z) < c.r + 1.6f) { bad = true; break; }
            if (!bad) foreach (var s in shrines) if (Dist(x, z, s.x, s.z) < avoidShr) { bad = true; break; }
            if (bad) continue;
            fx = x; fz = z; return true;
        }
        fx = Rnd(-30, 30); fz = Rnd(-30, 30); return false;
    }
    Transform Node(string name, float x, float z) { var t = new GameObject(name).transform; t.SetParent(world, false); t.position = new Vector3(x, H(x, z), z); return t; }
    void Toast(string s) { ui.Toast(s); }
    void Shake(float t) { shakeT = Mathf.Max(shakeT, t); }

    void ApplyStats()
    {
        var C = LSData.Chars[ch];
        mhp = C.hp + up[0] * 20; dmg = C.dmg + up[1] * 3; spd = C.spd * (1 + up[2] * .07f); mw = 20 + up[3] * 6;
    }

    // ------------------------------------------------------------------ ruajtja
    void Save()
    {
        var s = new SaveData { lvl = LV, ch = ch, scrap = scrap, kills = kills, mem = mem, up = (int[])up.Clone() };
        PlayerPrefs.SetString("ls_save", JsonUtility.ToJson(s)); PlayerPrefs.Save();
    }
    SaveData Load()
    {
        var j = PlayerPrefs.GetString("ls_save", "");
        if (string.IsNullOrEmpty(j)) return null;
        try { return JsonUtility.FromJson<SaveData>(j); } catch { return null; }
    }
}
