using System.Collections.Generic;
using UnityEngine;

// Ndërtimi i nivelit: terreni, pellgjet, pemët-shenjtore, stacionet, arkat, dekori
public partial class LSGame
{
    void ClearWorld()
    {
        if (world != null) Destroy(world.gameObject);
        world = new GameObject("Bota").transform;
        pools.Clear(); flats.Clear(); colliders.Clear(); shrines.Clear(); stations.Clear(); chests.Clear(); pickups.Clear();
        enemies.Clear(); projs.Clear(); parts.Clear(); shocks.Clear(); bombs.Clear(); flora.Clear(); purified.Clear(); dying.Clear();
        boss = null; portalOpen = false; dlgI = -1; dlgT = 0; bot = null;
    }

    void BuildLevel(int i)
    {
        ClearWorld();
        LV = i; L = levels[i];
        cam.backgroundColor = L.sky;
        RenderSettings.fogColor = L.sky; RenderSettings.fogStartDistance = L.fogStart; RenderSettings.fogEndDistance = L.fogEnd;
        RenderSettings.ambientSkyColor = L.ambSky; RenderSettings.ambientEquatorColor = Color.Lerp(L.ambSky, L.ambGround, .5f); RenderSettings.ambientGroundColor = L.ambGround;
        sun.color = L.sunCol; sun.intensity = L.sunInt;
        clock = 0; NK = 0; nightWas = false; greenK = 0; greening = false;

        // pozicionet e pemëve dhe pellgjet
        flats.Add(new Circle(0, 0, 10));
        var sp = new List<Vector2>(); float off = Rnd(0, Mathf.PI * 2);
        for (int k = 0; k < L.shrines; k++)
        {
            float a = off + k / (float)L.shrines * Mathf.PI * 2 + Rnd(-.3f, .3f), r = Rnd(36, 52);
            sp.Add(new Vector2(Mathf.Sin(a) * r, Mathf.Cos(a) * r)); flats.Add(new Circle(sp[k].x, sp[k].y, 7));
        }
        for (int k = 0; k < L.pools; k++) AddPool(L.pool);
        for (int k = 0; k < L.wpools; k++) AddPool("water");

        BuildTerrain();
        foreach (var p in pools)
        {
            var d = LSArt.Cyl(world, PoolMat(p.type), new Vector3(p.x, -.35f, p.z), new Vector3(p.r * 2, .02f, p.r * 2));
            p.rend = d.GetComponent<MeshRenderer>(); p.rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        foreach (var s in sp) shrines.Add(MakeShrine(s.x, s.y));

        // stacionet e ujit: një pranë fillimit dhe një pranë çdo peme
        stations.Add(MakeStation(-7, 5));
        foreach (var q in sp)
        {
            float l = q.magnitude, ux = -q.x / l, uz = -q.y / l; bool done = false;
            foreach (float o in new[] { 0f, 4f, -4f, 7f, -7f })
            {
                foreach (float d in new[] { 12f, 15f, 10f })
                {
                    float x = q.x + ux * d - uz * o, z = q.y + uz * d + ux * o; bool bad = false;
                    foreach (var p in pools) if (Dist(x, z, p.x, p.z) < p.r + 2) bad = true;
                    if (!bad) { stations.Add(MakeStation(x, z)); done = true; break; }
                }
                if (done) break;
            }
        }

        // dekori
        for (int k = 0; k < 140; k++)
        {
            FreeSpot(13, 68, 9, out float x, out float z);
            var t = Pick(L.decor); var g = LSArt.Decor(t, Rnd(.8f, 1.6f), L.rock, LV, out float r);
            g.SetParent(world, false); g.position = new Vector3(x, H(x, z), z); g.rotation = Quaternion.Euler(0, Rnd(0, 360), 0);
            colliders.Add(new Circle(x, z, r));
        }
        for (int k = 0; k < 40; k++)
        {
            float a = k / 40f * Mathf.PI * 2, r = Rnd(70, 82), x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r;
            var g = LSArt.Decor(Pick(L.decor), Rnd(2f, 3.4f), L.rock, LV, out _); g.SetParent(world, false); g.position = new Vector3(x, H(x, z) - .5f, z);
        }

        // miku
        npc = LSArt.NPC(L.npcKind); npc.SetParent(world, false); npc.position = new Vector3(6, H(6, 3), 3); colliders.Add(new Circle(6, 3, 1));

        // portali (i fshehur deri në fund)
        portal = Node("Portali", 0, -7);
        for (int s = -1; s <= 1; s += 2) LSArt.Sph(portal, LSArt.Mat(LSArt.Hex("#6a5a7a")), new Vector3(s * 2.8f, .6f, 0), new Vector3(1.2f, 1.4f, 1.2f));
        for (int k = 0; k < 16; k++) { float a = k / 16f * Mathf.PI * 2; LSArt.Sph(portal, LSArt.Mat(LSArt.Hex("#b46cff"), 2f), new Vector3(Mathf.Cos(a) * 2.3f, 2.6f + Mathf.Sin(a) * 2.3f, 0), Vector3.one * .55f); }
        portalSwirl = LSArt.Cyl(portal, LSArt.Mat(LSArt.Hex("#d9b3ff"), 1.3f, 0, .8f, .6f), new Vector3(0, 2.6f, 0), new Vector3(4.2f, .02f, 4.2f), new Vector3(90, 0, 0)).transform;
        portal.gameObject.SetActive(false);

        // objektet e mbledhshme
        AddPickup("seed", 4, -6);
        for (int k = 0; k < L.shrines; k++) { FreeSpot(16, 66, 7, out float x, out float z); AddPickup("seed", x, z); }
        for (int k = 0; k < 9; k++) { FreeSpot(10, 66, 7, out float x, out float z); AddPickup("water", x, z); }
        for (int k = 0; k < 7; k++) { FreeSpot(10, 66, 7, out float x, out float z); AddPickup("cell", x, z); }
        for (int k = 0; k < 16; k++) { FreeSpot(8, 66, 7, out float x, out float z); AddPickup("scrap", x, z, 2); }
        for (int k = 0; k < 2; k++) { FreeSpot(20, 66, 7, out float x, out float z); AddPickup("memory", x, z, k); }
        for (int k = 0; k < 5; k++) { FreeSpot(14, 66, 7, out float x, out float z); chests.Add(MakeChest(x, z)); }

        // armiqtë
        for (int k = 0; k < L.count; k++) { FreeSpot(24, 66, 0, out float x, out float z); SpawnEnemy(Pick(L.enemies), x, z); }
        foreach (var s in shrines) for (int k = 0; k < 2; k++) { float a = Rnd(0, Mathf.PI * 2); SpawnEnemy(Pick(L.enemies), s.x + Mathf.Sin(a) * Rnd(7, 11), s.z + Mathf.Cos(a) * Rnd(7, 11)); }

        // lule dhe bar të vegjël
        for (int k = 0; k < 260; k++)
        {
            float x = Rnd(-72, 72), z = Rnd(-72, 72); if (InPool(x, z) != null) continue;
            var g = new GameObject("Bar").transform; g.SetParent(world, false); g.position = new Vector3(x, H(x, z), z);
            if (k % 3 == 0) LSArt.Sph(g, LSArt.Mat(Pick(L.flowers), .2f), new Vector3(0, .35f, 0), Vector3.one * .3f);
            LSArt.Cone(g, LSArt.Mat(Color.Lerp(L.g1, L.hi, .3f) * 1.1f), new Vector3(0, .25f, 0), new Vector3(.25f, .5f, .25f));
        }

        // lojtari, shigjeta, feneri
        bot = LSArt.Robot(LSData.Chars[ch].col); bot.root.SetParent(world, false); bot.root.localScale = Vector3.one * 1.2f;
        lantern = new GameObject("Feneri").AddComponent<Light>(); lantern.type = LightType.Point; lantern.range = 16; lantern.color = new Color(1f, .85f, .6f); lantern.intensity = 0;
        lantern.transform.SetParent(bot.root, false); lantern.transform.localPosition = new Vector3(0, 2.5f, 0);
        arrow = new GameObject("Shigjeta").transform; arrow.SetParent(world, false);
        LSArt.Cone(arrow, LSArt.Mat(LSArt.Hex("#ffd23f"), 1.4f), new Vector3(0, 0, 1.5f), new Vector3(.55f, .8f, .55f), new Vector3(90, 0, 0));
        LSArt.Box(arrow, LSArt.Mat(LSArt.Hex("#ffd23f"), 1.4f), new Vector3(0, 0, .85f), new Vector3(.22f, .08f, .7f));

        ApplyStats();
        px = 0; pz = 3; vx = vz = 0; face = Mathf.PI; hp = mhp; water = mw; bloom = 0; seeds = 0; can = 0; dashT = dashCd = 0; inv = 1; shootCd = 0; jz = jv = 0; jumps = 0;
        pwTri = pwSpd = pwSh = 0; shT = shCd = bmCd = 0;
        camYaw = 0; camDist = 16; spawnT = 8;
        ui.SetBoss("", -1); ui.Dialog(null);
    }

    void AddPool(string type)
    {
        for (int k = 0; k < 40; k++)
        {
            float r = type == "water" ? Rnd(3.5f, 5f) : Rnd(4f, 8.5f), x = Rnd(-60, 60), z = Rnd(-60, 60); bool bad = false;
            foreach (var f in flats) if (Dist(x, z, f.x, f.z) < r + f.r + 5) bad = true;
            foreach (var p in pools) if (Dist(x, z, p.x, p.z) < r + p.r + 4) bad = true;
            if (bad) continue;
            pools.Add(new Pool { x = x, z = z, r = r, type = type }); return;
        }
    }

    Material PoolMat(string t)
    {
        switch (t)
        {
            case "toxic": return LSArt.Mat(LSArt.Hex("#8bff3a"), .8f, 0, .7f, .85f);
            case "ice": return LSArt.Mat(LSArt.Hex("#d2f0ff"), .15f, .2f, .95f, .93f);
            case "lava": return LSArt.Mat(LSArt.Hex("#ff5a00"), 2f, 0, .4f);
            case "cooled": return LSArt.Mat(LSArt.Hex("#3a3230"), 0, 0, .2f);
            default: return LSArt.Mat(LSArt.Hex("#3aa0d8"), .25f, 0, .95f, .82f);
        }
    }
    void SetPoolType(Pool p, string t) { p.type = t; p.rend.sharedMaterial = PoolMat(t); }

    // ------------------------------------------------------------------ terreni
    void BuildTerrain()
    {
        var mesh = new Mesh { name = "Terreni", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        int n = SEG + 1; var v = new Vector3[n * n]; var uv = new Vector2[n * n]; var tri = new int[SEG * SEG * 6];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float x = -SZ / 2 + SZ * i / SEG, z = -SZ / 2 + SZ * j / SEG;
                v[j * n + i] = new Vector3(x, H(x, z), z); uv[j * n + i] = new Vector2((float)i / SEG, (float)j / SEG);
            }
        int t = 0;
        for (int j = 0; j < SEG; j++)
            for (int i = 0; i < SEG; i++)
            {
                int a = j * n + i, b = a + 1, c = a + n, d = c + 1;
                tri[t++] = a; tri[t++] = c; tri[t++] = b; tri[t++] = b; tri[t++] = c; tri[t++] = d;
            }
        mesh.vertices = v; mesh.uv = uv; mesh.triangles = tri; mesh.RecalculateNormals(); mesh.RecalculateBounds();
        var go = new GameObject("Terreni"); go.transform.SetParent(world, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        groundTex = new Texture2D(TEX, TEX, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        groundPix = new Color[TEX * TEX];
        PaintGround(0, 0, TEX, TEX);
        var m = LSArt.Unique(Color.white, 0, 0, .1f);
        m.SetTexture("_BaseMap", groundTex); m.SetTexture("_MainTex", groundTex);
        mr.sharedMaterial = m;
    }

    void PaintGround(int x0, int y0, int x1, int y1)
    {
        x0 = Mathf.Clamp(x0, 0, TEX); x1 = Mathf.Clamp(x1, 0, TEX); y0 = Mathf.Clamp(y0, 0, TEX); y1 = Mathf.Clamp(y1, 0, TEX);
        Color grass1 = LSArt.Hex("#63c24a"), grass2 = LSArt.Hex("#3f9a3a");
        for (int y = y0; y < y1; y++)
            for (int x = x0; x < x1; x++)
            {
                float wx = -SZ / 2 + SZ * (x + .5f) / TEX, wz = -SZ / 2 + SZ * (y + .5f) / TEX;
                float n = Noise(wx * .08f, wz * .08f, LV * 7 + 5), h = H(wx, wz);
                var c = Color.Lerp(L.g1, L.g2, n);
                if (h > 3.5f) c = Color.Lerp(c, L.hi, Mathf.Clamp((h - 3.5f) / 9f, 0, .85f));
                if (h < -.4f) c *= .72f;
                c *= .92f + Noise(wx * .6f, wz * .6f, 11) * .16f;
                float g = 0;
                foreach (var f in purified) { float d = Dist(wx, wz, f.x, f.z) + (n - .5f) * 7; g = Mathf.Max(g, 1 - SS(f.cur * .65f, f.cur, d)); }
                if (g > 0) c = Color.Lerp(c, Color.Lerp(grass1, grass2, n), g * (h > 8 ? .4f : 1));
                c.a = 1;
                groundPix[y * TEX + x] = c;
            }
        groundTex.SetPixels(groundPix); groundTex.Apply(true);
    }

    void RepaintPurified()
    {
        foreach (var f in purified)
        {
            if (Mathf.Abs(f.cur - f.painted) < .5f && f.cur < f.r) continue;
            if (f.painted >= f.r) continue;
            f.painted = f.cur;
            float k = TEX / SZ; int cx = (int)((f.x + SZ / 2) * k), cy = (int)((f.z + SZ / 2) * k), rr = (int)((f.cur + 4) * k);
            PaintGround(cx - rr, cy - rr, cx + rr, cy + rr);
        }
    }

    // ------------------------------------------------------------------ objektet
    Shrine MakeShrine(float x, float z)
    {
        var s = new Shrine { x = x, z = z };
        s.g = Node("Pema_" + shrines.Count, x, z);
        for (int i = 0; i < 10; i++) { float a = i / 10f * Mathf.PI * 2; LSArt.Sph(s.g, LSArt.Mat(L.rock, 0, 0, .15f), new Vector3(Mathf.Cos(a) * 3.4f, .3f, Mathf.Sin(a) * 3.4f), new Vector3(.9f, .7f, .9f)); }
        LSArt.Cyl(s.g, LSArt.Mat(LSArt.Hex("#6a6058")), new Vector3(0, .08f, 0), new Vector3(4.6f, .09f, 4.6f));
        s.dead = new GameObject("Vdekur").transform; s.dead.SetParent(s.g, false);
        var bark = LSArt.Mat(LSArt.Hex("#3e3024"));
        LSArt.Cyl(s.dead, bark, new Vector3(0, 1.9f, 0), new Vector3(.65f, 1.9f, .65f));
        LSArt.Box(s.dead, bark, new Vector3(.6f, 2.9f, 0), new Vector3(.2f, 1.6f, .2f), new Vector3(0, 0, -40));
        LSArt.Box(s.dead, bark, new Vector3(-.5f, 3.3f, 0), new Vector3(.2f, 1.9f, .2f), new Vector3(0, 0, 46));
        LSArt.Box(s.dead, bark, new Vector3(.1f, 3.8f, .2f), new Vector3(.2f, 1.4f, .2f), new Vector3(30, 0, 12));
        s.beam = LSArt.Cyl(s.g, LSArt.Mat(LSArt.Hex("#d4ff6a"), 1.2f, 0, .5f, .22f), new Vector3(0, 16, 0), new Vector3(.7f, 16, .7f));
        s.ring = LSArt.Cyl(s.g, LSArt.Mat(LSArt.Hex("#d4ff6a"), 1.5f, 0, .5f, .35f), new Vector3(0, .2f, 0), new Vector3(9f, .01f, 9f)).transform;
        s.sap = new GameObject("Fidani").transform; s.sap.SetParent(s.g, false); s.sap.localScale = Vector3.one * .05f; s.sap.gameObject.SetActive(false);
        LSArt.Cyl(s.sap, LSArt.Mat(LSArt.Hex("#6b4a2b")), new Vector3(0, 1.3f, 0), new Vector3(.7f, 1.3f, .7f));
        LSArt.Sph(s.sap, LSArt.Mat(LSArt.Hex("#4fbf4a")), new Vector3(0, 3.4f, 0), new Vector3(3.4f, 2.8f, 3.4f));
        LSArt.Sph(s.sap, LSArt.Mat(LSArt.Hex("#3fa83f")), new Vector3(1.2f, 2.8f, .4f), new Vector3(2f, 1.7f, 2f));
        LSArt.Sph(s.sap, LSArt.Mat(LSArt.Hex("#6fd65a")), new Vector3(-.9f, 4.1f, -.4f), new Vector3(1.9f, 1.6f, 1.9f));
        for (int i = 0; i < 7; i++) LSArt.Sph(s.sap, LSArt.Mat(Pick(new[] { LSArt.Hex("#ff7ab6"), LSArt.Hex("#ffd23f"), Color.white }), .6f), new Vector3(Rnd(-1.6f, 1.6f), Rnd(2.6f, 4.6f), Rnd(-1.6f, 1.6f)), Vector3.one * .35f);
        colliders.Add(new Circle(x, z, .9f));
        return s;
    }

    Station MakeStation(float x, float z)
    {
        var g = Node("Stacioni", x, z);
        for (int i = 0; i < 8; i++) { float a = i / 8f * Mathf.PI * 2; LSArt.Box(g, LSArt.Mat(LSArt.Hex("#8a8478")), new Vector3(Mathf.Cos(a) * 1.05f, .45f, Mathf.Sin(a) * 1.05f), new Vector3(.62f, .9f, .55f), new Vector3(0, -a * Mathf.Rad2Deg, 0)); }
        LSArt.Cyl(g, LSArt.Mat(LSArt.Hex("#3aa0d8"), .7f, 0, .9f, .9f), new Vector3(0, .78f, 0), new Vector3(1.7f, .05f, 1.7f));
        for (int s = -1; s <= 1; s += 2) LSArt.Box(g, LSArt.Mat(LSArt.Hex("#6b4a2b")), new Vector3(s * 1.2f, 1.4f, 0), new Vector3(.18f, 2.8f, .18f));
        LSArt.Cone(g, LSArt.Mat(LSArt.Hex("#3f7fbf")), new Vector3(0, 3.25f, 0), new Vector3(3.3f, 1.2f, 3.3f));
        LSArt.Cyl(g, LSArt.Mat(LSArt.Hex("#9aa7b0"), 0, .5f), new Vector3(.35f, 1.7f, 0), new Vector3(.42f, .22f, .42f));
        var drop = LSArt.Sph(g, LSArt.Mat(LSArt.Hex("#5ac8ff"), 1.6f), new Vector3(0, 4.6f, 0), new Vector3(.6f, .8f, .6f)).transform;
        LSArt.Cyl(g, LSArt.Mat(LSArt.Hex("#5ac8ff"), 1f, 0, .5f, .2f), new Vector3(0, 11, 0), new Vector3(.4f, 10, .4f));
        colliders.Add(new Circle(x, z, 1.5f));
        return new Station { x = x, z = z, drop = drop };
    }

    Chest MakeChest(float x, float z)
    {
        var g = Node("Arka", x, z); g.rotation = Quaternion.Euler(0, Rnd(0, 360), 0);
        LSArt.Box(g, LSArt.Mat(LSArt.Hex("#8b5a2b")), new Vector3(0, .4f, 0), new Vector3(1.3f, .8f, .9f));
        LSArt.Box(g, LSArt.Mat(LSArt.Hex("#ffc93c"), .6f, .6f), new Vector3(0, .42f, .46f), new Vector3(.25f, .3f, .05f));
        var lid = new GameObject("Kapaku").transform; lid.SetParent(g, false); lid.localPosition = new Vector3(0, .8f, -.45f);
        LSArt.Box(lid, LSArt.Mat(LSArt.Hex("#6b4420")), new Vector3(0, .15f, .45f), new Vector3(1.35f, .3f, .95f));
        LSArt.Box(lid, LSArt.Mat(LSArt.Hex("#ffc93c"), .3f, .6f), new Vector3(0, .16f, .45f), new Vector3(1.38f, .08f, .2f));
        var glow = LSArt.Cyl(g, LSArt.Mat(LSArt.Hex("#ffd23f"), 1f, 0, .5f, .2f), new Vector3(0, 5, 0), new Vector3(.25f, 5, .25f));
        colliders.Add(new Circle(x, z, .8f));
        return new Chest { x = x, z = z, lid = lid, glow = glow };
    }

    void AddPickup(string type, float x, float z, int val = 1)
    {
        var g = Node("Objekt_" + type, x, z);
        switch (type)
        {
            case "seed":
                LSArt.Sph(g, LSArt.Mat(LSArt.Hex("#b6ff4a"), 1.6f), Vector3.zero, new Vector3(.6f, .8f, .6f));
                LSArt.Cyl(g, LSArt.Mat(LSArt.Hex("#b6ff4a"), 1f, 0, .5f, .25f), new Vector3(0, 9, 0), new Vector3(.35f, 9, .35f)); break;
            case "water": LSArt.Sph(g, LSArt.Mat(LSArt.Hex("#5ac8ff"), .8f, 0, .9f, .9f), Vector3.zero, new Vector3(.6f, .75f, .6f)); break;
            case "memory":
                LSArt.Sph(g, LSArt.Mat(LSArt.Hex("#b46cff"), 1.6f, 0, .9f, .9f), Vector3.zero, new Vector3(.7f, 1.1f, .7f));
                LSArt.Cyl(g, LSArt.Mat(LSArt.Hex("#b46cff"), 1f, 0, .5f, .22f), new Vector3(0, 9, 0), new Vector3(.3f, 9, .3f)); break;
            case "cell":
                LSArt.Cyl(g, LSArt.Mat(LSArt.Hex("#ff4f7b"), 1f), Vector3.zero, new Vector3(.45f, .4f, .45f));
                LSArt.Cyl(g, LSArt.Mat(LSArt.Hex("#dddddd")), new Vector3(0, .45f, 0), new Vector3(.25f, .08f, .25f)); break;
            default: LSArt.Box(g, LSArt.Mat(LSArt.Hex("#9a9a9a"), 0, .7f, .6f), Vector3.zero, new Vector3(.45f, .3f, .45f)); break;
        }
        g.position += Vector3.up * .8f;
        pickups.Add(new Pickup { type = type, x = x, z = z, g = g, val = val, ph = Rnd(0, 6.28f) });
    }

    void SpawnFlower(float x, float z, float delay)
    {
        if (InPool(x, z) != null || Mathf.Abs(x) > 70 || Mathf.Abs(z) > 70) return;
        var g = new GameObject("Lule").transform; g.SetParent(world, false); g.position = new Vector3(x, H(x, z), z);
        if (Random.value < .6f) LSArt.Cone(g, LSArt.Mat(Pick(new[] { LSArt.Hex("#4fbf4a"), LSArt.Hex("#3fa83f"), LSArt.Hex("#6fd65a") })), new Vector3(0, .35f, 0), new Vector3(.35f, .7f, .35f));
        else
        {
            LSArt.Cyl(g, LSArt.Mat(LSArt.Hex("#3f9a3a")), new Vector3(0, .35f, 0), new Vector3(.06f, .35f, .06f));
            LSArt.Sph(g, LSArt.Mat(Pick(new[] { LSArt.Hex("#ff7ab6"), LSArt.Hex("#ffd23f"), Color.white, LSArt.Hex("#9b7bff") }), .3f), new Vector3(0, .75f, 0), Vector3.one * .32f);
        }
        g.localScale = Vector3.one * .01f;
        flora.Add(new Flora { g = g, t = -delay, s = Rnd(.8f, 1.6f) });
    }
}
