using System.Collections.Generic;
using UnityEngine;

// Loja në lëvizje: lojtari, armiqtë, predhat, aftësitë, pemët, dita/nata
public partial class LSGame
{
    // ------------------------------------------------------------------ armiqtë dhe efektet
    Enemy SpawnEnemy(string type, float x, float z, bool forced = false, bool small = false)
    {
        var D = LSData.Enemy(type);
        var g = LSArt.Enemy(type, LV); g.SetParent(world, false);
        float s = small ? .55f : 1f; g.localScale = Vector3.one * s; g.position = new Vector3(x, H(x, z), z);
        float hpv = D.hp * (small ? .35f : 1f) * (type == "golem" ? 1f : 1f + LV * .15f);
        var e = new Enemy { type = type, D = D, g = g, x = x, z = z, hp = hpv, mhp = hpv, cd = Rnd(.5f, 2), forced = forced, small = small, wa = Rnd(0, 6.28f), ph = Rnd(0, 6.28f), rad = D.rad * s, sc = s };
        e.armL = g.Find("KrahuM"); e.armR = g.Find("KrahuD"); e.inner = g.Find("Brenda");
        enemies.Add(e);
        return e;
    }
    Enemy SpawnNear(float cx, float cz, float r0, float r1, bool forced, string type = null)
    {
        for (int k = 0; k < 20; k++)
        {
            float a = Rnd(0, 6.28f), r = Rnd(r0, r1), x = cx + Mathf.Sin(a) * r, z = cz + Mathf.Cos(a) * r;
            if (Mathf.Abs(x) > 70 || Mathf.Abs(z) > 70 || InPool(x, z) != null) continue;
            bool bad = false; foreach (var c in colliders) if (Dist(x, z, c.x, c.z) < c.r + 1) { bad = true; break; }
            if (bad) continue;
            string t = type;
            if (t == null) { do t = Pick(L.enemies); while (forced && t == "shroom" && L.enemies.Length > 1); }
            Burst(new Vector3(x, 1, z), new Color(.15f, .15f, .15f), 8, 4);
            return SpawnEnemy(t, x, z, forced);
        }
        return null;
    }
    void AddProj(float x, float z, float vxp, float vzp, bool fromP, float dm, Color c, float size)
    {
        var m = LSArt.Sph(world, LSArt.Mat(c, 2f), new Vector3(x, H(x, z) + 1.1f, z), Vector3.one * size).transform;
        m.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        projs.Add(new Proj { x = x, z = z, vx = vxp, vz = vzp, fromP = fromP, dmg = dm, m = m });
    }
    void Burst(Vector3 p, Color c, int n, float sp = 6)
    {
        for (int i = 0; i < n && parts.Count < 220; i++)
        {
            var m = LSArt.Box(world, LSArt.Mat(c, .8f), p, Vector3.one * Rnd(.12f, .28f)).transform;
            m.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            parts.Add(new Part { m = m, v = new Vector3(Rnd(-1, 1) * sp, Rnd(.3f, 1.2f) * sp, Rnd(-1, 1) * sp), life = Rnd(.4f, .9f) });
        }
    }
    void Shockwave(float x, float z, Color c, float max, float speed, float dm)
    {
        var mat = LSArt.Unique(c, 1.5f, 0, .5f, .6f);
        var m = LSArt.Cyl(world, mat, new Vector3(x, H(x, z) + .3f, z), new Vector3(2, .02f, 2)).transform;
        shocks.Add(new Shock { x = x, z = z, max = max, speed = speed, dmg = dm, m = m, mat = mat });
    }

    // ------------------------------------------------------------------ veprimet e lojtarit
    void Hurt(float d, bool cont)
    {
        if (phase != "play" || pwSh > 0 || shT > 0) return;
        if (!cont)
        {
            if (inv > 0 || dashT > 0) return;
            inv = .5f; hurtT = .5f; Shake(.25f); ui.Hurt(); LSAudio.Play("hurt");
            ui.Float(new Vector3(px, py + 2.6f, pz), "-" + Mathf.RoundToInt(d), new Color(1f, .42f, .35f), 34);
        }
        hp -= d;
        if (hp <= 0) { hp = 0; Die(); }
    }
    Enemy AimTarget()
    {
        Enemy best = null; float bd = 1e9f;
        foreach (var e in enemies)
        {
            if (e.dead) continue;
            float dx = e.x - px, dz = e.z - pz, d = Mathf.Sqrt(dx * dx + dz * dz); if (d > 22) continue;
            float da = Mathf.Abs(Mathf.DeltaAngle(Mathf.Atan2(dx, dz) * Mathf.Rad2Deg, face * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
            float sc = d + da * 9; if ((da < 1.1f || d < 8) && sc < bd) { bd = sc; best = e; }
        }
        return best;
    }
    void Shoot()
    {
        if (shootCd > 0) return;
        if (water < 1) { if (noW <= 0) { Toast("Pa ujë! Gjej pellg uji, pika uji ose stacion"); noW = 3; } return; }
        shootCd = .17f; water -= 1;
        float dx = Mathf.Sin(face), dz = Mathf.Cos(face); var t = AimTarget();
        if (t != null) { float a = Mathf.Max(.01f, Dist(t.x, t.z, px, pz)); dx = (t.x - px) / a; dz = (t.z - pz) / a; face = Mathf.Atan2(dx, dz); }
        foreach (float ang in pwTri > 0 ? new[] { -.22f, 0f, .22f } : new[] { 0f })
        {
            float c = Mathf.Cos(ang), s = Mathf.Sin(ang), ux = dx * c + dz * s, uz = -dx * s + dz * c;
            AddProj(px + ux * .9f, pz + uz * .9f, ux * 26, uz * 26, true, dmg, LSArt.Hex("#5ac8ff"), .4f);
        }
        LSAudio.Play("shoot");
    }
    void Jump() { if (jumps >= 2) return; jv = jumps > 0 ? 10 : 12; jumps++; LSAudio.Play("jump"); Burst(new Vector3(px, py + .2f, pz), Color.white, 5, 2.5f); }
    void Dash()
    {
        if (dashCd > 0) return; dashCd = LSData.Chars[ch].dashCd; dashT = .2f; LSAudio.Play("dash");
        float l = Mathf.Sqrt(vx * vx + vz * vz); if (l < .5f) { dashX = Mathf.Sin(face); dashZ = Mathf.Cos(face); } else { dashX = vx / l; dashZ = vz / l; }
        Burst(new Vector3(px, .4f, pz), new Color(.85f, .85f, .85f), 8, 3);
    }
    void DoBloom()
    {
        if (bloom < 100) { Toast("Bloom mbushet duke mundur armiq dhe ringjallur pemë"); return; }
        bloom = 0; Burst(new Vector3(px, 1, pz), LSArt.Hex("#d4ff6a"), 40, 10); Shockwave(px, pz, LSArt.Hex("#d4ff6a"), 11, 26, 0); Shake(.35f); LSAudio.Play("bloom");
        foreach (var e in enemies.ToArray())
        {
            if (e.dead) continue; float d = Dist(e.x, e.z, px, pz);
            if (d < 11) { if (e.D.ai != "boss") { float k = (11 - d) * 1.1f, q = Mathf.Max(d, .01f); e.x += (e.x - px) / q * k; e.z += (e.z - pz) / q * k; } HitEnemy(e, 75); }
        }
        hp = Mathf.Min(mhp, hp + 30); Toast("BLOOM!");
    }
    void ShieldUp()
    {
        if (shCd > 0) { Toast("Mburoja mbushet edhe " + Mathf.CeilToInt(shCd) + " s"); return; }
        shT = 3.5f; shCd = 12; LSAudio.Play("shield"); Burst(new Vector3(px, 1.2f, pz), LSArt.Hex("#7fd3ff"), 18, 5);
        ui.Float(new Vector3(px, py + 2.8f, pz), "Mburojë!", LSArt.Hex("#8fdcff"));
    }
    void SeedBomb()
    {
        if (bmCd > 0) { Toast("Bomba me fara mbushet edhe " + Mathf.CeilToInt(bmCd) + " s"); return; }
        bmCd = 8; LSAudio.Play("jump");
        var t = AimTarget(); float tx, tz;
        if (t != null && Dist(t.x, t.z, px, pz) < 16) { tx = t.x; tz = t.z; } else { tx = px + Mathf.Sin(face) * 8; tz = pz + Mathf.Cos(face) * 8; }
        var g = LSArt.Sph(world, LSArt.Mat(LSArt.Hex("#b6ff4a"), 1.6f), new Vector3(px, py + 1, pz), new Vector3(.5f, .65f, .5f)).transform;
        bombs.Add(new Bomb { g = g, x0 = px, z0 = pz, x1 = tx, z1 = tz });
    }

    void Interact()
    {
        foreach (var s in shrines)
            if (s.state == "thirsty" && Dist(px, pz, s.x, s.z) < 5)
            {
                if (can < 1) { Toast("Kova është bosh! Mbushe te stacioni i ujit (ndiq shigjetën)"); return; }
                can--; s.w++; s.state = "grow"; s.t = 0; s.spawnT = 1; happyT = 1.2f; LSAudio.Play("water");
                Burst(new Vector3(s.x, 2, s.z), LSArt.Hex("#5ac8ff"), 25, 5); Toast("E ujite pemën (" + s.w + "/3). Mbroje derisa të rritet!"); return;
            }
        foreach (var w in stations)
            if (Dist(px, pz, w.x, w.z) < 3.6f)
            {
                can = CANMAX; water = mw; LSAudio.Play("water"); Burst(new Vector3(w.x, 1.5f, w.z), LSArt.Hex("#5ac8ff"), 20, 4);
                Toast("Kova u mbush (" + CANMAX + "/" + CANMAX + ") dhe uji i gjuajtjes u mbush plot!"); return;
            }
        foreach (var s in shrines)
            if (s.state == "dead" && Dist(px, pz, s.x, s.z) < 5)
            {
                if (seeds < 1) { Toast("Të duhet një Farë e Jetës"); return; }
                seeds--; happyT = 1.5f; s.state = "thirsty"; s.w = 0; s.t = 0; s.sap.gameObject.SetActive(true); s.sap.localScale = Vector3.one * .05f;
                LSAudio.Play("plant"); Toast("Fara u mboll! Tani ujite 3 herë me kovën"); return;
            }
        foreach (var c in chests)
            if (!c.open && Dist(px, pz, c.x, c.z) < 3.2f)
            {
                c.open = true; c.lid.localEulerAngles = new Vector3(-110, 0, 0); c.glow.SetActive(false); LSAudio.Play("open");
                Burst(new Vector3(c.x, 1.2f, c.z), LSArt.Hex("#ffd23f"), 25, 6); happyT = 1.5f;
                switch (Random.Range(0, 5))
                {
                    case 0: pwTri = 15; Toast("Gjuajtje e trefishtë për 15 sekonda!"); break;
                    case 1: pwSpd = 15; Toast("Rrota të shpejta për 15 sekonda!"); break;
                    case 2: pwSh = 15; Toast("Mburojë e artë për 15 sekonda!"); break;
                    case 3: scrap += 15; Toast("+15 hekurishte"); break;
                    default: hp = mhp; water = mw; Toast("Jeta dhe uji u mbushën plot!"); break;
                }
                return;
            }
        if (npc != null && Dist(px, pz, 6, 3) < 5)
        {
            var lines = L.npcLines; dlgI = (dlgI + 1) % lines.Length; dlgT = 0;
            ui.Dialog("<b><color=#c8f56a>" + L.npcName + ":</color></b> " + lines[dlgI] + "\n<size=18><color=#ffffffaa>E = vazhdo (" + (dlgI + 1) + "/" + lines.Length + ")</color></size>");
        }
    }

    void HitEnemy(Enemy e, float d)
    {
        if (e.dead) return;
        e.hp -= d; e.hitT = .15f; e.forced = true; LSAudio.Play("hit");
        ui.Float(new Vector3(e.x, e.g.position.y + (e.D.ai == "boss" ? 7 : 2), e.z), "-" + Mathf.RoundToInt(d), d >= 50 ? LSArt.Hex("#ff8a3a") : LSArt.Hex("#ffe14a"), d >= 50 ? 40 : 30);
        if (e.D.ai != "boss" && e.D.ai != "turret") { float dx = e.x - px, dz = e.z - pz, q = Mathf.Max(.01f, Mathf.Sqrt(dx * dx + dz * dz)); e.x += dx / q * .45f; e.z += dz / q * .45f; }
        Burst(new Vector3(e.x, 1, e.z), LSArt.Hex("#9fe3ff"), 4, 4);
        if (e.hp <= 0) KillEnemy(e);
    }
    void KillEnemy(Enemy e)
    {
        e.dead = true; kills++; dying.Add(new Dying { g = e.g, t = 0 }); LSAudio.Play(e.D.ai == "boss" ? "boom" : "pop");
        if (e.D.ai != "boss") bloom = Mathf.Min(100, bloom + 8);
        Burst(new Vector3(e.x, 1, e.z), LSArt.Hex("#ffb03a"), e.D.ai == "boss" ? 80 : 14, e.D.ai == "boss" ? 14 : 6);
        AddPickup("scrap", e.x, e.z, Mathf.Max(1, (int)(e.D.scrap * (e.small ? .5f : 1f))));
        if (Random.value < .18f) AddPickup("cell", e.x + Rnd(-1, 1), e.z + Rnd(-1, 1));
        if (Random.value < .25f) AddPickup("water", e.x + Rnd(-1, 1), e.z + Rnd(-1, 1));
        if (e.type == "slime" && !e.small) for (int k = 0; k < 2; k++) SpawnEnemy("slime", e.x + Rnd(-1.5f, 1.5f), e.z + Rnd(-1.5f, 1.5f), true, true);
        if (e == boss) { boss = null; ui.SetBoss("", -1); Shake(1); Toast("Golemi i Hirit u mund! Portali u hap!"); OpenPortal(); GreenWorld(); }
    }
    void OpenPortal() { portalOpen = true; portal.gameObject.SetActive(true); Burst(portal.position + Vector3.up * 2, LSArt.Hex("#b46cff"), 40, 8); }

    void Purify(Shrine s)
    {
        s.state = "alive"; s.dead.gameObject.SetActive(false); s.beam.SetActive(false); s.ring.gameObject.SetActive(false); s.sap.localScale = Vector3.one;
        purified.Add(new Purif { x = s.x, z = s.z, r = 22, cur = 2 });
        foreach (var p in pools) if (Dist(p.x, p.z, s.x, s.z) < 24) { if (p.type == "toxic") SetPoolType(p, "water"); else if (p.type == "lava") SetPoolType(p, "cooled"); }
        foreach (var e in enemies.ToArray()) if (!e.dead && e.D.ai != "boss" && Dist(e.x, e.z, s.x, s.z) < 13) KillEnemy(e);
        for (int i = 0; i < 60; i++) { float a = Rnd(0, 6.28f), r = Rnd(4, 21); SpawnFlower(s.x + Mathf.Sin(a) * r, s.z + Mathf.Cos(a) * r, i * .02f); }
        LSAudio.Play("bloom"); happyT = 2.5f; bloom = Mathf.Min(100, bloom + 40); hp = Mathf.Min(mhp, hp + 30);
        Burst(new Vector3(s.x, 3, s.z), LSArt.Hex("#d4ff6a"), 50, 9); Shake(.4f);
        int left = 0; foreach (var q in shrines) if (q.state != "alive") left++;
        if (left > 0) Toast("Pema mori jetë! Edhe " + left + ".");
        else if (L.boss) { Toast("Toka po dridhet… Golemi i Hirit u zgjua në qendër!"); boss = SpawnEnemy("golem", 0, -14, true); Shake(1); }
        else { Toast("Të gjitha pemët jetojnë! Portali u hap në qendër."); OpenPortal(); GreenWorld(); }
    }

    // Kur mbaron niveli: e gjithë bota gjelbërohet, valë nga qendra drejt skajeve
    void GreenWorld()
    {
        if (greening) return;
        greening = true;
        purified.Add(new Purif { x = 0, z = 0, r = 135, cur = 4 });
        foreach (var p in pools) { if (p.type == "toxic") SetPoolType(p, "water"); else if (p.type == "lava") SetPoolType(p, "cooled"); }
        foreach (var e in enemies.ToArray()) if (!e.dead && e.D.ai != "boss") KillEnemy(e);
        for (int i = 0; i < 320; i++) { float x = Rnd(-70, 70), z = Rnd(-70, 70); SpawnFlower(x, z, Mathf.Sqrt(x * x + z * z) / 26f + Rnd(0, .3f)); }
        LSAudio.Play("bloom"); Toast("E gjithë bota po merr jetë!");
    }

    // ------------------------------------------------------------------ përditësimi i lojës
    void UpdatePlay(float dt)
    {
        clock += dt; NK = NightK(clock);
        if (NK > .4f && !nightWas) { nightWas = true; Toast("Po bie nata. Armiqtë bëhen më të egër: qëndro pranë dritës!"); LSAudio.Play("night"); }
        if (NK < .05f && nightWas) { nightWas = false; Toast("Agimi! Dita u kthye."); }

        shT -= dt; shCd -= dt; bmCd -= dt; inv -= dt; dashCd -= dt; dashT -= dt; shootCd -= dt; noW -= dt; hurtT -= dt; happyT -= dt;
        pwTri = Mathf.Max(0, pwTri - dt); pwSpd = Mathf.Max(0, pwSpd - dt); pwSh = Mathf.Max(0, pwSh - dt);
        jv -= 32 * dt; jz += jv * dt; if (jz <= 0) { if (jv < -7) sq = Mathf.Min(1, -jv / 22); jz = 0; jv = 0; jumps = 0; }
        sq = Mathf.Max(0, sq - dt * 4);

        if (LSInput.Jump()) Jump();
        if (LSInput.Dash()) Dash();
        if (LSInput.Interact()) Interact();
        if (LSInput.Bloom()) DoBloom();
        if (LSInput.Shield()) ShieldUp();
        if (LSInput.Bomb()) SeedBomb();

        // lëvizja relative ndaj kamerës
        var inp = LSInput.Move();
        float fx = -Mathf.Sin(camYaw), fz = -Mathf.Cos(camYaw), rx = -Mathf.Cos(camYaw), rz = Mathf.Sin(camYaw);
        float mx = fx * inp.y + rx * inp.x, mz = fz * inp.y + rz * inp.x;
        var pool = InPool(px, pz);
        float slip = L.slip; if (pool != null && pool.type == "ice") slip = .06f;
        float mult = (jz > .1f ? 1 : pool != null && pool.type == "toxic" ? .6f : pool != null && pool.type != "ice" ? .8f : 1) * (pwSpd > 0 ? 1.5f : 1);
        if (dashT > 0) { vx = dashX * spd * 3.2f; vz = dashZ * spd * 3.2f; }
        else { float a = Mathf.Min(1, 12 * dt * slip); vx = Mathf.Lerp(vx, mx * spd * mult, a); vz = Mathf.Lerp(vz, mz * spd * mult, a); }
        px += vx * dt; pz += vz * dt; Collide(ref px, ref pz, .6f); px = Mathf.Clamp(px, -72, 72); pz = Mathf.Clamp(pz, -72, 72);
        if (Mathf.Sqrt(mx * mx + mz * mz) > .15f) { float ta = Mathf.Atan2(mx, mz); face += Mathf.DeltaAngle(face * Mathf.Rad2Deg, ta * Mathf.Rad2Deg) * Mathf.Deg2Rad * Mathf.Min(1, dt * 12); }
        py = Mathf.Max(H(px, pz), -.9f);
        if (LSInput.Shoot()) Shoot();
        if (pool != null && jz < .1f) { if (pool.type == "water") water = Mathf.Min(mw, water + 12 * dt); else if (pool.type == "toxic") Hurt(11 * dt, true); else if (pool.type == "lava") Hurt(30 * dt, true); }
        water = Mathf.Min(mw, water + 1 * dt);
        foreach (var f in purified) if (Dist(px, pz, f.x, f.z) < f.r) { hp = Mathf.Min(mhp, hp + 4 * dt); break; }
        if (phase != "play") return;

        UpdateEnemies(dt);
        UpdateProjectiles(dt);
        UpdateBombs(dt);

        // valët
        for (int i = shocks.Count - 1; i >= 0; i--)
        {
            var s = shocks[i]; s.r += s.speed * dt; s.m.localScale = new Vector3(s.r * 2, .02f, s.r * 2);
            var c = s.mat.GetColor("_BaseColor"); c.a = .6f * (1 - s.r / s.max); s.mat.SetColor("_BaseColor", c);
            if (s.dmg > 0 && !s.hit && Mathf.Abs(Dist(px, pz, s.x, s.z) - s.r) < 1.1f && jz < .6f) { s.hit = true; Hurt(s.dmg, false); }
            if (s.r >= s.max) { Destroy(s.m.gameObject); Destroy(s.mat); shocks.RemoveAt(i); }
        }

        // objektet e mbledhshme
        for (int i = pickups.Count - 1; i >= 0; i--)
        {
            var k = pickups[i]; float d = Dist(px, pz, k.x, k.z);
            if (d < 3.5f) { k.x += (px - k.x) * dt * 6; k.z += (pz - k.z) * dt * 6; }
            if (d < 1.2f)
            {
                Destroy(k.g.gameObject); pickups.RemoveAt(i); LSAudio.Play("pick"); Burst(new Vector3(k.x, 1, k.z), new Color(1, .95f, .75f), 6, 3);
                var at = new Vector3(k.x, py + 2, k.z);
                switch (k.type)
                {
                    case "memory":
                        mem++; happyT = 1.5f; dlgI = -1; dlgT = 10;
                        ui.Dialog("<b><color=#c9a0ff>Kujtim:</color></b> " + L.memories[Mathf.Clamp(k.val, 0, L.memories.Length - 1)] + "\n<size=18><color=#ffffffaa>Kujtime të gjetura: " + mem + "/8</color></size>"); break;
                    case "seed": seeds++; happyT = 1.5f; ui.Float(at, "+1 farë", LSArt.Hex("#c6ff6a")); Toast("E more farën! Tani ndiq shigjetën te pema e vdekur."); break;
                    case "water": water = Mathf.Min(mw, water + 8); ui.Float(at, "+8 ujë", LSArt.Hex("#8fdcff")); break;
                    case "cell": hp = Mathf.Min(mhp, hp + 25); ui.Float(at, "+25 jetë", LSArt.Hex("#ff8fa3")); break;
                    default: scrap += k.val; ui.Float(at, "+" + k.val + " hekur", LSArt.Hex("#ffd23f"), 26); break;
                }
            }
        }

        // pemët që rriten
        foreach (var s in shrines)
        {
            if (s.state != "grow") continue;
            s.t += dt; s.sap.localScale = Vector3.one * (.05f + .95f * Mathf.Min(1, (s.w - 1 + s.t / 6f) / 3f));
            s.spawnT -= dt;
            if (s.spawnT < 0) { s.spawnT = Mathf.Max(1.3f, 2.6f - LV * .3f); SpawnNear(s.x, s.z, 14, 19, true); }
            if (s.t >= 6) { if (s.w >= 3) { Purify(s); break; } s.state = "thirsty"; Toast("Pema u rrit pak (" + s.w + "/3). Ujite përsëri!"); }
        }

        // armiq të rinj
        spawnT -= dt;
        if (spawnT < 0)
        {
            spawnT = 7 - NK * 4; int alive = 0; foreach (var e in enemies) if (!e.dead) alive++;
            if (alive < L.count * .7f) for (int k = 0; k < 8; k++) { FreeSpot(0, 66, 0, out float x, out float z); if (Dist(x, z, px, pz) > 32) { SpawnEnemy(Pick(L.enemies), x, z); break; } }
        }

        if (portalOpen && Dist(px, pz, 0, -7) < 2.8f) { LevelDone(); return; }

        // teksti i ndërveprimit
        string pr = null;
        foreach (var w in stations) if (Dist(px, pz, w.x, w.z) < 3.6f) pr = can < CANMAX ? "E · Mbush kovën me ujë" : "Kova është plot";
        foreach (var s in shrines) if (s.state == "thirsty" && Dist(px, pz, s.x, s.z) < 5) pr = can > 0 ? "E · Ujite pemën (" + s.w + "/3)" : "Kova bosh! Shko te stacioni i ujit";
        foreach (var c in chests) if (!c.open && Dist(px, pz, c.x, c.z) < 3.2f) pr = "E · Hap arkën";
        foreach (var s in shrines) if (s.state == "dead" && Dist(px, pz, s.x, s.z) < 5) pr = seeds > 0 ? "E · Mbill Farën e Jetës" : "Të duhet një Farë e Jetës";
        float nd = Dist(px, pz, 6, 3);
        if (pr == null && nd < 5 && dlgI < 0) pr = "E · Fol me " + L.npcName.Split(',')[0];
        if (nd > 7 && dlgI >= 0) { dlgI = -1; ui.Dialog(null); }
        if (dlgT > 0) { dlgT -= dt; if (dlgT <= 0 && dlgI < 0) ui.Dialog(null); }
        ui.Prompt(pr);
    }

    void UpdateEnemies(float dt)
    {
        for (int ei = 0; ei < enemies.Count; ei++)
        {
            var e = enemies[ei];
            if (e.dead) continue;
            var D = e.D; float dx = px - e.x, dz = pz - e.z, d = Mathf.Max(.01f, Mathf.Sqrt(dx * dx + dz * dz));
            e.cd -= dt; e.cc -= dt; e.hitT -= dt; e.ph += dt; e.slow -= dt;
            bool ag = e.forced || d < D.aggro; float? fc = null;
            float sp = D.spd * (e.small ? 1.25f : 1) * (1 + NK * .4f) * (e.slow > 0 ? .35f : 1);
            if (D.ai == "chase" || D.ai == "hop")
            {
                if (D.ai == "hop") sp *= Mathf.Sin(e.ph * 5) > 0 ? 1.5f : .25f;
                if (ag) { e.x += dx / d * sp * dt; e.z += dz / d * sp * dt; fc = Mathf.Atan2(dx, dz); }
                else { e.wt -= dt; if (e.wt < 0) { e.wa = Rnd(0, 6.28f); e.wt = Rnd(1.5f, 4); } e.x += Mathf.Sin(e.wa) * sp * .3f * dt; e.z += Mathf.Cos(e.wa) * sp * .3f * dt; fc = e.wa; }
            }
            else if (D.ai == "turret")
            {
                if (ag) fc = Mathf.Atan2(dx, dz);
                if (d < D.range && e.cd < 0) { e.cd = D.rate; AddProj(e.x + dx / d, e.z + dz / d, dx / d * D.pspd, dz / d * D.pspd, false, D.dmg, D.pcol, .55f); }
            }
            else if (D.ai == "flyer")
            {
                if (ag)
                {
                    fc = Mathf.Atan2(dx, dz); float want = d > 12 ? 1 : d < 7 ? -1 : 0, sx = -dz / d, sz = dx / d, str = Mathf.Sin(e.ph * .8f) * .7f;
                    e.x += (dx / d * want + sx * str) * sp * dt; e.z += (dz / d * want + sz * str) * sp * dt;
                    if (d < D.range && e.cd < 0) { e.cd = D.rate; AddProj(e.x + dx / d, e.z + dz / d, dx / d * D.pspd, dz / d * D.pspd, false, D.dmg, D.pcol, .35f); }
                }
                else { e.x += Mathf.Sin(e.ph * .3f + e.wa) * 2 * dt; e.z += Mathf.Cos(e.ph * .3f + e.wa) * 2 * dt; }
            }
            else // boss
            {
                fc = Mathf.Atan2(dx, dz); if (d > 7) { e.x += dx / d * sp * dt; e.z += dz / d * sp * dt; }
                e.atk -= dt;
                if (e.atk < 0)
                {
                    bool rage = e.hp < e.mhp * .5f; int k = Random.Range(0, 3);
                    if (k == 0) { int n = rage ? 22 : 14; for (int i = 0; i < n; i++) { float a = i / (float)n * 6.28f + e.ph; AddProj(e.x + Mathf.Sin(a) * 3, e.z + Mathf.Cos(a) * 3, Mathf.Sin(a) * 11, Mathf.Cos(a) * 11, false, 14, D.pcol, .8f); } }
                    else if (k == 1) { Shockwave(e.x, e.z, LSArt.Hex("#ff8a2a"), 26, 13, 22); Shake(.5f); LSAudio.Play("boom"); }
                    else for (int i = 0; i < (rage ? 4 : 2); i++) SpawnNear(e.x, e.z, 4, 8, true, "imp");
                    e.atk = rage ? 2.1f : 3.1f;
                }
                if (e.armL != null) e.armL.localEulerAngles = new Vector3(Mathf.Sin(e.ph * 3) * 30, 0, 0);
                if (e.armR != null) e.armR.localEulerAngles = new Vector3(-Mathf.Sin(e.ph * 3) * 30, 0, 0);
                ui.SetBoss("Golemi i Hirit", e.hp / e.mhp);
            }
            if ((D.ai == "chase" || D.ai == "hop" || D.ai == "boss") && d < e.rad + .7f && e.cc < 0 && jz < 1.2f)
            { e.cc = .8f; Hurt(D.dmg, false); vx += dx / d * 12; vz += dz / d * 12; }
            if (D.ai != "boss" && D.ai != "flyer") Collide(ref e.x, ref e.z, e.rad * .8f);
            e.x = Mathf.Clamp(e.x, -72, 72); e.z = Mathf.Clamp(e.z, -72, 72);
            float y = Mathf.Max(H(e.x, e.z), -.9f);
            if (D.ai == "flyer") { y += 2.6f + Mathf.Sin(e.ph * 2) * .3f; if (e.inner != null) e.inner.localEulerAngles = new Vector3(0, e.ph * 230, Mathf.Sin(e.ph) * 9); }
            if (D.ai == "hop") y += Mathf.Max(0, Mathf.Sin(e.ph * 5)) * .9f * (e.small ? .55f : 1);
            e.g.position = new Vector3(e.x, y, e.z);
            if (fc.HasValue) e.face += Mathf.DeltaAngle(e.face * Mathf.Rad2Deg, fc.Value * Mathf.Rad2Deg) * Mathf.Deg2Rad * Mathf.Min(1, dt * 8);
            e.g.rotation = Quaternion.Euler(0, e.face * Mathf.Rad2Deg, 0);
            e.born = Mathf.Min(1, e.born + dt * 2.5f);
            float bs = e.sc * (e.hitT > 0 ? 1.18f : 1) * (.2f + .8f * SS(0, 1, e.born));
            float mv = D.ai == "turret" ? Mathf.Sin(e.ph * 3) * .05f : D.ai == "boss" ? Mathf.Sin(e.ph * 2) * .03f : Mathf.Sin(e.ph * 12) * .07f;
            e.g.localScale = new Vector3(bs * (1 + mv), bs * (1 - mv), bs * (1 + mv));
        }
        // ndarja e armiqve që të mos mbivendosen
        for (int i = 0; i < enemies.Count; i++)
        {
            var a = enemies[i]; if (a.dead || a.D.ai == "boss") continue;
            for (int j = i + 1; j < enemies.Count; j++)
            {
                var b = enemies[j]; if (b.dead || b.D.ai == "boss") continue;
                float dx = a.x - b.x, dz = a.z - b.z, d = Mathf.Sqrt(dx * dx + dz * dz), m = a.rad + b.rad;
                if (d < m && d > 1e-3f) { float p = (m - d) / 2; a.x += dx / d * p; a.z += dz / d * p; b.x -= dx / d * p; b.z -= dz / d * p; }
            }
        }
        enemies.RemoveAll(e => e.dead);
    }

    void UpdateProjectiles(float dt)
    {
        for (int i = projs.Count - 1; i >= 0; i--)
        {
            var p = projs[i];
            if (!p.fromP && shT > 0 && Dist(p.x, p.z, px, pz) < 2) { p.fromP = true; p.vx *= -1.3f; p.vz *= -1.3f; p.dmg = dmg * 2; ui.Float(new Vector3(p.x, 2, p.z), "Kthyer!", LSArt.Hex("#8fdcff"), 24); }
            p.x += p.vx * dt; p.z += p.vz * dt; p.life -= dt;
            p.m.position = new Vector3(p.x, Mathf.Max(H(p.x, p.z), -.9f) + 1.1f, p.z);
            if (Mathf.Abs(p.x) > 74 || Mathf.Abs(p.z) > 74) p.life = 0;
            if (p.life > 0) foreach (var c in colliders) if (Dist(p.x, p.z, c.x, c.z) < c.r) { p.life = 0; Burst(p.m.position, p.fromP ? LSArt.Hex("#5ac8ff") : Color.gray, 3, 3); break; }
            if (p.life > 0)
            {
                if (p.fromP) { foreach (var e in enemies.ToArray()) if (!e.dead && Dist(p.x, p.z, e.x, e.z) < e.rad + .5f) { HitEnemy(e, p.dmg); p.life = 0; break; } }
                else if (Dist(p.x, p.z, px, pz) < .85f && jz < 1) { Hurt(p.dmg, false); p.life = 0; }
            }
            if (p.life <= 0) { Destroy(p.m.gameObject); projs.RemoveAt(i); }
        }
    }

    void UpdateBombs(float dt)
    {
        for (int i = bombs.Count - 1; i >= 0; i--)
        {
            var b = bombs[i]; b.t += dt / .75f; float k = Mathf.Min(1, b.t), x = Mathf.Lerp(b.x0, b.x1, k), z = Mathf.Lerp(b.z0, b.z1, k);
            b.g.position = new Vector3(x, Mathf.Max(H(x, z), -.5f) + .6f + Mathf.Sin(k * Mathf.PI) * 4, z); b.g.Rotate(0, 0, dt * 600);
            if (k >= 1)
            {
                Destroy(b.g.gameObject); bombs.RemoveAt(i); LSAudio.Play("boom"); Shake(.3f);
                Shockwave(x, z, LSArt.Hex("#9dff4a"), 6, 22, 0); Burst(new Vector3(x, 1, z), LSArt.Hex("#9dff4a"), 30, 8);
                foreach (var e in enemies.ToArray()) if (!e.dead && Dist(e.x, e.z, x, z) < 5.5f) { HitEnemy(e, 45); e.slow = 3.5f; }
                for (int j = 0; j < 10; j++) { float a = Rnd(0, 6.28f), r = Rnd(.5f, 4); SpawnFlower(x + Mathf.Sin(a) * r, z + Mathf.Cos(a) * r, j * .03f); }
            }
        }
    }

    float NightK(float t)
    {
        t %= CYC; if (t < DAYL) return 0; if (t < DAYL + DUSK) return (t - DAYL) / DUSK * .5f;
        float n = t - DAYL - DUSK; if (n < 4) return .5f + n / 4 * .35f; if (n > NIGHTL - 6) return Mathf.Max(0, .85f * (NIGHTL - n) / 6); return .85f;
    }

    // ------------------------------------------------------------------ udhëzuesi (shigjeta + objektivi)
    Vector3 Guide(out string text)
    {
        if (boss != null) { text = "Mund Golemin e Hirit! Kërce mbi valët e zjarrit"; return new Vector3(boss.x, 0, boss.z); }
        if (portalOpen) { text = "Ndiq shigjetën dhe hyr në portal"; return new Vector3(0, 0, -7); }
        foreach (var s in shrines) if (s.state == "grow") { text = "Mbroje pemën! Ujitja " + s.w + "/3 · " + Mathf.CeilToInt(6 - s.t) + " s"; return new Vector3(s.x, 0, s.z); }
        Shrine th = null; float bd = 1e9f;
        foreach (var s in shrines) if (s.state == "thirsty") { float d = Dist(px, pz, s.x, s.z); if (d < bd) { bd = d; th = s; } }
        if (th != null)
        {
            if (can > 0) { text = bd < 5 ? "Shtyp E për ta ujitur pemën (" + th.w + "/3)" : "Çoje ujin te pema (" + th.w + "/3) · " + Mathf.RoundToInt(bd) + " m"; return new Vector3(th.x, 0, th.z); }
            Station ws = null; float wd = 1e9f; foreach (var w in stations) { float d = Dist(px, pz, w.x, w.z); if (d < wd) { wd = d; ws = w; } }
            text = wd < 3.6f ? "Shtyp E për të mbushur kovën" : "Mbush kovën te stacioni i ujit · " + Mathf.RoundToInt(wd) + " m"; return new Vector3(ws.x, 0, ws.z);
        }
        if (seeds > 0)
        {
            Shrine ds = null; bd = 1e9f; foreach (var s in shrines) if (s.state == "dead") { float d = Dist(px, pz, s.x, s.z); if (d < bd) { bd = d; ds = s; } }
            if (ds != null) { text = bd < 5 ? "Shtyp E për ta mbjellë farën!" : "Çoje farën te pema e vdekur · " + Mathf.RoundToInt(bd) + " m"; return new Vector3(ds.x, 0, ds.z); }
        }
        Pickup sk = null; bd = 1e9f; foreach (var k in pickups) if (k.type == "seed") { float d = Dist(px, pz, k.x, k.z); if (d < bd) { bd = d; sk = k; } }
        if (sk != null) { text = "Merr Farën e Jetës · " + Mathf.RoundToInt(bd) + " m"; return new Vector3(sk.x, 0, sk.z); }
        text = "Mund armiqtë dhe kërko përreth"; return Vector3.zero;
    }

    void HudTick()
    {
        int alive = 0; foreach (var s in shrines) if (s.state == "alive") alive++;
        Guide(out string g);
        ui.SetObjective("Niveli " + (LV + 1) + " · " + L.name + " · pemë të gjalla " + alive + "/" + shrines.Count, g);
        string pw = ""; if (pwTri > 0) pw += "Trefish " + Mathf.CeilToInt(pwTri) + "  "; if (pwSpd > 0) pw += "Shpejt " + Mathf.CeilToInt(pwSpd) + "  "; if (pwSh > 0) pw += "Mburojë " + Mathf.CeilToInt(pwSh);
        ui.SetStatus(LSData.Chars[ch].name, hp, mhp, water, mw, bloom, pw);
        ui.SetSlots(seeds, can, CANMAX, mem, scrap);
        ui.SetAbilities(Mathf.Max(0, shCd), 12, shT > 0, Mathf.Max(0, bmCd), 8, bloom);
        float tc = clock % CYC; ui.SetClock(tc < DAYL ? "Dita" : tc < DAYL + DUSK ? "Muzgu" : "Nata");
    }

    // ------------------------------------------------------------------ animacionet dhe kamera
    void Cosmetic(float dt)
    {
        for (int i = dying.Count - 1; i >= 0; i--)
        {
            var d = dying[i]; d.t += dt; d.g.localScale *= Mathf.Max(0, 1 - dt * 9); d.g.Rotate(0, dt * 800, 0); d.g.position += Vector3.up * dt * 2;
            if (d.t > .35f) { Destroy(d.g.gameObject); dying.RemoveAt(i); }
        }
        for (int i = parts.Count - 1; i >= 0; i--)
        {
            var q = parts[i]; q.life -= dt; q.v.y -= 18 * dt; q.m.position += q.v * dt; q.m.Rotate(dt * 300, 0, 0);
            if (q.life <= 0) { Destroy(q.m.gameObject); parts.RemoveAt(i); }
        }
        foreach (var f in flora) { f.t += dt; if (f.t > 0 && f.t < 1) f.g.localScale = Vector3.one * Mathf.Max(.01f, f.s * SS(0, 1, f.t)); }
        foreach (var k in pickups) { k.g.position = new Vector3(k.x, H(k.x, k.z) + .8f + Mathf.Sin(T * 2.5f + k.ph) * .2f, k.z); k.g.Rotate(0, dt * 90, 0); }
        foreach (var w in stations) w.drop.localPosition = new Vector3(0, 4.6f + Mathf.Sin(T * 2.5f + w.x) * .25f, 0);
        foreach (var s in shrines) s.ring.Rotate(0, dt * (s.state == "grow" ? 180 : 35), 0);
        if (portalOpen && portalSwirl != null) portalSwirl.Rotate(0, dt * 90, 0, Space.Self);
        bool grew = false; foreach (var f in purified) if (f.cur < f.r) { f.cur = Mathf.Min(f.r, f.cur + dt * (f.r > 60 ? 26 : 12)); grew = true; }
        repaintT -= dt; if (repaintT <= 0 && (grew || purified.Exists(f => f.painted < f.r))) { RepaintPurified(); repaintT = greening ? .3f : .15f; }
        if (greening) greenK = Mathf.Min(1, greenK + dt * .2f);
        if (npc != null)
        {
            npc.position = new Vector3(6, H(6, 3) + Mathf.Abs(Mathf.Sin(T * 2)) * .08f, 3);
            npc.rotation = Quaternion.Euler(0, Mathf.Atan2(px - 6, pz - 3) * Mathf.Rad2Deg, 0);
        }

        // roboti
        if (bot != null)
        {
            float sp = Mathf.Sqrt(vx * vx + vz * vz), run = Mathf.Min(1, sp / 6); bool air = jz > .05f; wph += dt * sp * 1.4f;
            foreach (var w in bot.wheels) w.Rotate(0, dt * sp * 130, 0, Space.Self);
            float sw = Mathf.Sin(wph) * run;
            bot.armL.localEulerAngles = new Vector3(air ? -125 : sw * 50, 0, air ? -22 : -5);
            bot.armR.localEulerAngles = new Vector3(shootCd > -.15f ? -80 : air ? -125 : -sw * 50, 0, air ? 22 : 5);
            if (phase == "title" || phase == "cine") bot.armR.localEulerAngles = new Vector3(-160, 0, 20 + Mathf.Sin(T * 7) * 20);
            bot.body.localEulerAngles = new Vector3(dashT > 0 ? 28 : run * 9, dashT > 0 ? T * 1600 % 360 : 0, 0);
            bot.body.localPosition = new Vector3(0, air ? 0 : Mathf.Sin(T * 2.4f) * .02f + Mathf.Abs(Mathf.Sin(wph)) * .05f * run, 0);
            bot.body.localScale = new Vector3(1 + sq * .25f, 1 - sq * .3f, 1 + sq * .25f);
            bot.head.localEulerAngles = new Vector3(air ? -9 : -run * 5, Mathf.Sin(T * .8f) * 10 * (1 - run), Mathf.Sin(T * 1.3f) * 3.5f * (1 - run) + (happyT > 0 ? Mathf.Sin(T * 12) * 7 : 0));
            bot.ant.localEulerAngles = new Vector3(run * 20, 0, Mathf.Sin(T * 3 + wph) * 10);
            blink -= dt; if (blink < 0) blink = Rnd(2, 5);
            float ey = hurtT > 0 ? .25f : blink < .12f ? .1f : happyT > 0 ? .6f : 1;
            foreach (var e in bot.eyes) e.localScale = new Vector3(.13f, .17f * ey, .05f);
            foreach (var s in bot.smile) { s.gameObject.SetActive(hurtT <= 0); s.localScale = new Vector3(.045f, .035f, .03f) * (happyT > 0 ? 1.3f : 1); }
            LSArt.SetEmission(bot.seedMat, LSArt.Hex("#9dff4a"), bloom >= 100 ? 3.2f : 1.2f + Mathf.Sin(T * 3) * .4f);
            bot.shield.SetActive(pwSh > 0 || shT > 0);
            if (bot.shield.activeSelf) bot.shield.transform.localScale = Vector3.one * (shT > 0 ? 3.3f : 2.8f) * (1 + Mathf.Sin(T * 8) * .04f);
            bot.root.position = new Vector3(px, py + jz, pz);
            bot.root.rotation = Quaternion.Euler(0, face * Mathf.Rad2Deg, 0);
            bool flick = inv > 0 && inv < .5f && Mathf.Sin(T * 40) > 0;
            bot.root.gameObject.SetActive(phase != "dead" && !flick);
        }

        // shigjeta
        if (arrow != null)
        {
            var gp = Guide(out _); float dx = gp.x - px, dz = gp.z - pz, d = Mathf.Max(.01f, Mathf.Sqrt(dx * dx + dz * dz));
            arrow.gameObject.SetActive(phase == "play" && d > 4.5f);
            float o = 1.7f + Mathf.Sin(T * 5) * .25f;
            arrow.position = new Vector3(px + dx / d * o, py + .35f, pz + dz / d * o);
            arrow.rotation = Quaternion.Euler(0, Mathf.Atan2(dx, dz) * Mathf.Rad2Deg, 0);
        }

        // dita dhe nata
        float nk = (phase == "title" || phase == "cine" || phase == "gate") ? 0 : NK;
        if (L != null)
        {
            var night = new Color(.04f, .05f, .1f);
            var sky = Color.Lerp(L.sky, LSArt.Hex("#bfe3ee"), greenK * .75f);
            RenderSettings.fogColor = Color.Lerp(sky, night, nk * .8f); cam.backgroundColor = RenderSettings.fogColor;
            sun.intensity = Mathf.Lerp(L.sunInt, 1.25f, greenK) * (1 - nk * .8f); sun.color = Color.Lerp(L.sunCol, LSArt.Hex("#fff3d6"), greenK);
            RenderSettings.ambientSkyColor = Color.Lerp(L.ambSky, night, nk * .75f);
            RenderSettings.ambientEquatorColor = Color.Lerp(Color.Lerp(L.ambSky, L.ambGround, .5f), night, nk * .75f);
            if (lantern != null) lantern.intensity = nk * 6;
        }
    }

    void UpdateCamera(float dt)
    {
        if (cam == null || bot == null) return;
        float wide = (float)Screen.width / Mathf.Max(1, Screen.height) > 1.3f ? 1 : 0;
        if (phase == "gate" || phase == "cine")
        {
            float e = phase == "gate" ? 0 : SS(0, 1, cineT / 14f), a = Mathf.Lerp(2.7f, .35f, e) + (phase == "gate" ? T * .03f : 0), d = Mathf.Lerp(70, 6.2f, e);
            cam.transform.position = new Vector3(px + Mathf.Sin(a) * d, py + Mathf.Lerp(42, 2.3f, e), pz + Mathf.Cos(a) * d);
            cam.transform.LookAt(new Vector3(Mathf.Lerp(0, px + Mathf.Cos(.35f) * 2.4f * wide, e), Mathf.Lerp(0, py + 1.4f, e), Mathf.Lerp(-12, pz - Mathf.Sin(.35f) * 2.4f * wide, e)));
            return;
        }
        if (phase == "title")
        {
            float a = .35f + Mathf.Sin(T * .25f) * .12f;
            cam.transform.position = new Vector3(px + Mathf.Sin(a) * 6.2f, py + 2.3f, pz + Mathf.Cos(a) * 6.2f);
            cam.transform.LookAt(new Vector3(px + Mathf.Cos(a) * 2.4f * wide, py + 1.4f, pz - Mathf.Sin(a) * 2.4f * wide));
            return;
        }
        if (phase == "play") { camYaw += LSInput.CamRotate(); float z = LSInput.Zoom(); if (Mathf.Abs(z) > .01f) camDist = Mathf.Clamp(camDist - Mathf.Sign(z) * 1.2f, 9, 28); }
        float cx = px + Mathf.Sin(camYaw) * camDist, cz = pz + Mathf.Cos(camYaw) * camDist, cy = Mathf.Max(py + camDist * .7f, H(cx, cz) + 2);
        float k = 1 - Mathf.Exp(-6 * dt);
        var target = new Vector3(cx, cy, cz);
        cam.transform.position = Vector3.Lerp(cam.transform.position, target, k);
        if (shakeT > 0) { shakeT -= dt; cam.transform.position += new Vector3(Rnd(-1, 1), Rnd(-1, 1), 0) * shakeT * .8f; }
        cam.transform.LookAt(new Vector3(px, py + 1.2f, pz));
    }
}
