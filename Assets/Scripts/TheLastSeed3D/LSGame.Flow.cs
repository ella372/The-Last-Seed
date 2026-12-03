using System.Collections.Generic;
using UnityEngine;

// Rrjedha e lojës: hyrja kinematografike, menyja, nivelet, dyqani, pauza, fundi
public partial class LSGame
{
    // ------------------------------------------------------------------ hyrja
    void Gate()
    {
        phase = "gate"; face = .35f; ui.CloseMenu(); ui.CineVisible(true, true);
    }
    void StartCine()
    {
        phase = "cine"; cineT = 0; capIdx = -2; ui.CineVisible(true, false); LSAudio.Play("plant");
    }
    void TickCine(float dt)
    {
        cineT += dt;
        int i = cineT < 1.2f ? -1 : cineT < 5.4f ? 0 : cineT < 9.8f ? 1 : cineT < 13.6f ? 2 : 3;
        if (i != capIdx) { capIdx = i; if (i == 3) LSAudio.Play("bloom"); }
        if (i >= 0 && i < 3)
        {
            float start = i == 0 ? 1.2f : i == 1 ? 5.4f : 9.8f, end = i == 0 ? 5.4f : i == 1 ? 9.8f : 13.6f;
            float a = Mathf.Min(SS(start, start + .8f, cineT), 1 - SS(end - .7f, end, cineT));
            ui.CineCaption(LSData.CineCaptions[i], a);
        }
        else ui.CineCaption(null, 0);
        ui.CineLogo(i == 3 ? SS(13.6f, 14.8f, cineT) : 0);
        if (cineT > 17f || LSInput.Pause()) EndCine();
    }
    void EndCine()
    {
        if (phase != "cine") return;
        ui.CineVisible(false, false);
        Title();
    }

    // ------------------------------------------------------------------ menyja kryesore
    void Title()
    {
        phase = "title"; face = .35f; vx = vz = 0; jz = 0;
        var sv = Load();
        var cards = new List<LSUI.Card>();
        for (int i = 0; i < LSData.Chars.Length; i++)
        {
            var c = LSData.Chars[i]; int idx = i;
            cards.Add(new LSUI.Card
            {
                title = c.name, color = c.col, selected = i == ch,
                body = "Jeta " + c.hp + " · Shpejt " + c.spd + " · Dëm " + c.dmg + "\n" + c.desc,
                onClick = () => { ch = idx; RebuildRobot(); happyT = 1.2f; Title(); }
            });
        }
        var btns = new List<LSUI.B>
        {
            new LSUI.B("Lojë e re", true, () => { LV = 0; scrap = 0; kills = 0; mem = 0; up = new int[4]; Prologue(); })
        };
        if (sv != null && sv.lvl > 0)
            btns.Add(new LSUI.B("Vazhdo · Niveli " + (sv.lvl + 1), false, () => { LV = sv.lvl; scrap = sv.scrap; kills = sv.kills; mem = sv.mem; up = sv.up != null && sv.up.Length == 4 ? sv.up : new int[4]; StartLevel(); }));
        ui.Menu("The Last Seed", "Fara e fundit",
            new[] { "Robot i fundit, fara e fundit. Mblidh Farat e Jetës, ujiti dhe ktheje botën në jetë, nga fushat e ndryshkura deri te vullkani i Golemit të Hirit.",
                    "Zgjidh robotin:" },
            cards, btns, true, .25f);
    }

    void RebuildRobot()
    {
        if (bot != null) Destroy(bot.root.gameObject);
        bot = LSArt.Robot(LSData.Chars[ch].col); bot.root.SetParent(world, false); bot.root.localScale = Vector3.one * 1.2f;
        lantern = new GameObject("Feneri").AddComponent<Light>(); lantern.type = LightType.Point; lantern.range = 16; lantern.color = new Color(1f, .85f, .6f); lantern.intensity = 0;
        lantern.transform.SetParent(bot.root, false); lantern.transform.localPosition = new Vector3(0, 2.5f, 0);
    }

    void Prologue()
    {
        ui.Menu("Fara e Fundit", "Prologu", LSData.Prologue, null,
            new List<LSUI.B> { new LSUI.B("Fillo aventurën  ›", true, StartLevel) });
    }

    const string Controls = "WASD lëviz · Klik i majtë / J gjuaj ujë · Space kërce (2× kërcim i dyfishtë) · Shift dash · E mbill / ujit / hap / fol · Q Bloom · F mburojë · R bombë me fara · Esc pauzë · Klik i djathtë / Z X rrotullo kamerën · rrota zoom";

    // ------------------------------------------------------------------ nivelet
    void StartLevel()
    {
        scrapStart = scrap; upStart = (int[])up.Clone();
        BuildLevel(LV); Save(); phase = "intro";
        var enemyNames = new List<string>();
        foreach (var t in L.enemies) { var n = LSData.Enemy(t).name; if (!enemyNames.Contains(n)) enemyNames.Add(n); }
        var paras = new List<string> { L.chapter + "\n" + L.chapterText, L.intro, "Armiqtë: " + string.Join(", ", enemyNames.ToArray()) + (L.boss ? " + BOS: Golemi i Hirit" : "") + "\nMiku: " + L.npcName };
        if (LV == 0) paras.Add(Controls);
        ui.Menu(L.name, "Niveli " + (LV + 1) + " nga " + levels.Length, paras.ToArray(), null,
            new List<LSUI.B> { new LSUI.B("Fillo", true, () => {
                ui.CloseMenu(); phase = "play";
                Toast("Ndiq shigjetën e verdhë pranë robotit");
                if (LV == 0) { Toast("Fol me " + L.npcName.Split(',')[0] + " (shtyp E pranë tij)"); Toast("F = mburojë · R = bombë me fara · Q = Bloom"); }
            }) });
    }

    void LevelDone()
    {
        LSAudio.Play("bloom"); phase = "shop"; ui.Prompt(null); ui.Dialog(null);
        LV++; Save();
        if (LV >= levels.Length) { Win(); return; }
        Shop();
    }

    void Shop()
    {
        var list = new List<LSUI.B>();
        for (int i = 0; i < LSData.Upgrades.Length; i++)
        {
            var u = LSData.Upgrades[i]; int idx = i, cost = u.Cost(up[i]);
            list.Add(new LSUI.B(u.label + "  (niveli " + up[i] + ")  ·  " + cost + " hekur", false, () =>
            {
                if (scrap < cost) { Toast("Nuk ke mjaft hekurishte"); return; }
                scrap -= cost; up[idx]++; Save(); Shop();
            }));
        }
        list.Add(new LSUI.B("Vazhdo  ›", true, StartLevel));
        ui.Menu("Niveli u kalua!", "Punëtoria e Bolt-it",
            new[] { "Ke " + scrap + " hekurishte. Përmirëso robotin para botës tjetër.", "Tjetra: " + levels[LV].name }, null, list, false, .7f, true);
    }

    void Pause()
    {
        phase = "pause"; ui.Prompt(null);
        int alive = 0; foreach (var s in shrines) if (s.state == "alive") alive++;
        ui.Menu("Pauzë", "Niveli " + (LV + 1) + " · " + L.name,
            new[] { "Pemë të gjalla " + alive + "/" + shrines.Count + " · Kujtime " + mem + "/8", Controls }, null,
            new List<LSUI.B>
            {
                new LSUI.B("Vazhdo", true, Resume),
                new LSUI.B("Rifillo nivelin", false, () => { scrap = scrapStart; up = (int[])upStart.Clone(); StartLevel(); }),
                new LSUI.B("Menyja", false, () => { scrap = scrapStart; up = (int[])upStart.Clone(); Save(); Title(); }),
                new LSUI.B("Zëri: " + (LSAudio.I != null && LSAudio.I.muted ? "Jo" : "Po"), false, () => { LSAudio.I.ToggleMute(); Pause(); })
            });
    }
    void Resume() { if (phase != "pause") return; ui.CloseMenu(); phase = "play"; }

    void Die()
    {
        phase = "dead"; ui.Prompt(null); Burst(new Vector3(px, 1, pz), LSArt.Hex("#ffb703"), 30, 7);
        ui.Menu("Roboti u fik!", L.name,
            new[] { "Jeta mbaroi. Provo përsëri: hekurishtet e mbledhura në këtë nivel humbasin." }, null,
            new List<LSUI.B>
            {
                new LSUI.B("Provo përsëri", true, () => { scrap = scrapStart; up = (int[])upStart.Clone(); StartLevel(); }),
                new LSUI.B("Menyja", false, () => { scrap = scrapStart; Save(); Title(); })
            });
    }

    void Win()
    {
        phase = "win"; PlayerPrefs.DeleteKey("ls_save");
        var p = new List<string>(LSData.Ending) { "Armiq të mundur: " + kills + " · Kujtime: " + mem + "/8 · Hekurishte: " + scrap };
        ui.Menu("Bota u ringjall!", "Fundi", p.ToArray(), null,
            new List<LSUI.B> { new LSUI.B("Luaj përsëri", true, () => { LV = 0; BuildLevel(0); Title(); }) });
    }
}
