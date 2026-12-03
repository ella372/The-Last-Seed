using UnityEngine;

// =====================================================================
//  THE LAST SEED – të dhënat e lojës (nivelet, personazhet, armiqtë, historia)
// =====================================================================

public class LSLevel
{
    public string name, intro, chapter, chapterText;
    public Color sky, g1, g2, hi, rock, sunCol, ambSky, ambGround;
    public float fogStart, fogEnd, amp, slip, sunInt;
    public string pool;              // water | toxic | ice | lava
    public int pools, wpools, shrines, count;
    public string[] decor, enemies;
    public bool boss;
    public string npcKind, npcName;
    public string[] npcLines, memories;
    public Color[] flowers;
}

public class LSChar
{
    public string id, name, desc;
    public Color col;
    public float hp, spd, dmg, dashCd;
    public LSChar(string id, string name, Color col, float hp, float spd, float dmg, float dashCd, string desc)
    { this.id = id; this.name = name; this.col = col; this.hp = hp; this.spd = spd; this.dmg = dmg; this.dashCd = dashCd; this.desc = desc; }
}

public class LSEnemyDef
{
    public string name, ai;
    public float hp, spd, dmg, rad, aggro, range, rate, pspd;
    public int scrap;
    public Color pcol;
}

public class LSUpgrade
{
    public string key, label; public int baseCost, step;
    public LSUpgrade(string k, string l, int b, int s) { key = k; label = l; baseCost = b; step = s; }
    public int Cost(int lv) => baseCost + lv * step;
}

public static class LSData
{
    static Color C(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }

    public static readonly LSChar[] Chars =
    {
        new LSChar("fidan", "Fidani", C("#4a90d9"), 100, 9.5f, 10, .8f,  "Robot kopshtar, i balancuar në gjithçka. Zgjedhja më e mirë për fillim."),
        new LSChar("drini", "Drini",  C("#d9822b"), 160, 7.8f, 15, 1.1f, "Robot i rëndë: shumë jetë dhe gjuajtje e fortë, por i ngadaltë."),
        new LSChar("lira",  "Lira",   C("#a35bd6"), 75,  12f,  8,  .4f,  "Robot rrufe: shumë i shpejtë, dash pothuajse pa pritje, por ka pak jetë."),
    };

    public static readonly LSUpgrade[] Upgrades =
    {
        new LSUpgrade("hp", "Jetë maksimale +20", 12, 8),
        new LSUpgrade("dmg", "Dëm i gjuajtjes +3", 15, 10),
        new LSUpgrade("spd", "Shpejtësi +7%", 12, 8),
        new LSUpgrade("water", "Rezervuar uji +6", 10, 6),
    };

    public static LSEnemyDef Enemy(string t)
    {
        switch (t)
        {
            case "beetle": return new LSEnemyDef { name = "Brumbulli i Ndryshkur", hp = 30, spd = 5.5f, ai = "chase", dmg = 10, rad = .9f, aggro = 24, scrap = 2 };
            case "shroom": return new LSEnemyDef { name = "Kërpudha Helmuese", hp = 45, spd = 0, ai = "turret", dmg = 12, rad = 1f, aggro = 21, range = 20, rate = 2.2f, pspd = 10, pcol = C("#b46cff"), scrap = 3 };
            case "slime":  return new LSEnemyDef { name = "Llumi Toksik", hp = 36, spd = 4.4f, ai = "hop", dmg = 12, rad = 1f, aggro = 22, scrap = 2 };
            case "wolf":   return new LSEnemyDef { name = "Ujku i Akullit", hp = 42, spd = 8.8f, ai = "chase", dmg = 14, rad = 1f, aggro = 28, scrap = 3 };
            case "drone":  return new LSEnemyDef { name = "Droni i Ngrirë", hp = 30, spd = 6.5f, ai = "flyer", dmg = 10, rad = .9f, aggro = 26, range = 21, rate = 1.7f, pspd = 15, pcol = C("#ff3355"), scrap = 3 };
            case "imp":    return new LSEnemyDef { name = "Djalli i Zjarrit", hp = 24, spd = 10.5f, ai = "chase", dmg = 12, rad = .8f, aggro = 26, scrap = 2 };
            default:       return new LSEnemyDef { name = "Golemi i Hirit", hp = 950, spd = 2.8f, ai = "boss", dmg = 25, rad = 3.2f, aggro = 999, scrap = 60, pcol = C("#ff6a00") };
        }
    }

    public static readonly string[] Prologue =
    {
        "Dikur e gjithë bota ishte e gjelbër. Në qendër të saj rritej Pema e Zemrës, rrënjët e së cilës i jepnin jetë çdo fushe, kënete, mali dhe shkretëtire.",
        "Një ditë makinat e mëdha nisën ta shpojnë tokën. Nga thellësia u zgjua Hiri: një zjarr i zi që dogji Pemën e Zemrës dhe e ktheu Rojtarin e saj në Golemin e Hirit.",
        "Para se të shuhej, Pema e Zemrës la një farë të fundit dhe një robot të vogël kopshtar për ta ruajtur. Ky je ti."
    };
    public static readonly string[] CineCaptions =
    {
        "Dikur e gjithë bota ishte e gjelbër, dhe në zemër të saj rritej Pema e Zemrës.",
        "Pastaj nga thellësia u zgjua Hiri. Pemët u thanë, lumenjtë u helmuan dhe Rojtari u kthye në gur e zjarr.",
        "Mbeti vetëm një farë… dhe një robot i vogël për ta mbjellë."
    };
    public static readonly string[] Ending =
    {
        "Golemi ra në gjunjë. Hiri doli nga trupi i tij si tym i zi dhe u shpërnda në erë.",
        "Nga gurët e tij mbiu një fidan i vogël: Pema e Zemrës u kthye. Rojtari i vjetër hapi sytë, këtë herë të gjelbër.",
        "Bolt, Mira, Ulli dhe Ari erdhën në qendër të botës. Fara e fundit nuk humbi kurrë: ajo ishte gjithmonë me ty."
    };

    public static LSLevel[] Levels()
    {
        return new[]
        {
            new LSLevel {
                name = "Fushat e Ndryshkura", chapter = "Kapitulli 1 · Zgjimi",
                chapterText = "Roboti zgjohet në Fushat e Ndryshkura, ku makinat e vjetra ende flenë. Bolt, roboti plak, po e pret prej kohësh.",
                intro = "Toka është e vdekur dhe plot hekurishte. Gjej Farat e Jetës, mbill dhe ujit 3 pemët e vdekura.",
                sky = C("#ead9b2"), fogStart = 30, fogEnd = 115, ambSky = C("#fff1d6"), ambGround = C("#6b5236"), sunCol = C("#ffd9a0"), sunInt = 1.3f,
                g1 = C("#8f8450"), g2 = C("#6e6238"), hi = C("#a39276"), rock = C("#8f8478"), amp = 3.5f, slip = 1,
                pool = "water", pools = 5, wpools = 0, shrines = 3, count = 16,
                decor = new[] { "deadtree", "deadtree", "rock", "ruin", "grave" }, enemies = new[] { "beetle", "beetle", "shroom" },
                npcKind = "bolt", npcName = "Bolt, roboti plak",
                npcLines = new[] {
                    "Më në fund, një robot që punon! Unë jam Bolt, kujdestari i vjetër i këtyre fushave.",
                    "Ndiq shigjetën e verdhë: të çon te Fara e Jetës, pastaj te pema e vdekur me rreze drite.",
                    "Pasi ta mbjellësh, pema ka etje. Mbush kovën te stacioni i ujit (pusi me çati blu) dhe ujite 3 herë me E.",
                    "Pas çdo ujitjeje pema rritet disa sekonda dhe armiqtë sulmojnë. Mbroje!",
                    "F = mburojë që kthen plumbat, R = bombë me fara, Q = Bloom kur shiriti mbushet.",
                    "Dikur ishim njëqind robotë kopshtarë. Kur makinat shpuese zgjuan Hirin, mbeta vetëm unë…" },
                memories = new[] {
                    "Ditari i fermerit: “Sot pusi u tha. Toka nxeh nga poshtë, sikur dikush po zgjohet.”",
                    "Kujtimi i Bolt-it: “Ishim njëqind robotë kopshtarë. Kur erdhën makinat shpuese, mbeta vetëm unë.”" },
                flowers = new[] { C("#e8823a"), C("#e8c04a"), C("#f2ead8") }
            },
            new LSLevel {
                name = "Këneta Toksike", chapter = "Kapitulli 2 · Helmi i fabrikës",
                chapterText = "Një fabrikë e braktisur ka derdhur helm në kënetë. Mira, bretkosa e fundit, e di ku fshihet burimi i pastër.",
                intro = "Pellgjet jeshile të djegin. Kur një pemë ringjallet, pellgjet përreth pastrohen.",
                sky = C("#748a66"), fogStart = 16, fogEnd = 78, ambSky = C("#c9e6a8"), ambGround = C("#2b2a1e"), sunCol = C("#d8ffb0"), sunInt = .85f,
                g1 = C("#4c4a33"), g2 = C("#34361f"), hi = C("#5d5a45"), rock = C("#5b5a4a"), amp = 2f, slip = 1,
                pool = "toxic", pools = 11, wpools = 2, shrines = 4, count = 20,
                decor = new[] { "gshroom", "gshroom", "rock", "deadtree", "grave" }, enemies = new[] { "slime", "slime", "shroom", "beetle" },
                npcKind = "frog", npcName = "Mira, bretkosa",
                npcLines = new[] {
                    "Krrok! Unë jam Mira. Kjo kënetë dikur ishte plot lule…",
                    "Pellgjet jeshile të djegin dhe të ngadalësojnë. Kërce mbi to ose kalo me dash!",
                    "Kur ringjall një pemë, pellgjet helmuese përreth bëhen ujë i pastër.",
                    "Kujdes me llumin: kur e mund, ndahet në dy copa më të vogla!" },
                memories = new[] {
                    "Shënim i fabrikës: “Mbetjet i hodhëm në kënetë. Askush nuk do ta vërejë.” Mira e vërejti.",
                    "Kujtimi i Mirës: “Nëna ime këndonte çdo natë. Pas helmit, këneta heshti.”" },
                flowers = new[] { C("#6fd0d8"), C("#d87ab8"), C("#b8e06a") }
            },
            new LSLevel {
                name = "Majat e Ngrira", chapter = "Kapitulli 3 · Zemrat e ngrira",
                chapterText = "Për t'u fshehur nga Hiri, shpirtrat e pyllit i ngrinë zemrat në akull. Ulli i ka ruajtur për njëqind vjet.",
                intro = "Male me borë, liqene akulli ku rrëshqet dhe ujqër që gjuajnë në tufë.",
                sky = C("#d9e8f3"), fogStart = 24, fogEnd = 105, ambSky = C("#ffffff"), ambGround = C("#8aa0b8"), sunCol = C("#ffffff"), sunInt = 1.05f,
                g1 = C("#e9eff5"), g2 = C("#c4d3e2"), hi = C("#ffffff"), rock = C("#8fa3b6"), amp = 6f, slip = .35f,
                pool = "ice", pools = 7, wpools = 2, shrines = 4, count = 20,
                decor = new[] { "pine", "pine", "rock", "crystal" }, enemies = new[] { "wolf", "wolf", "drone" },
                npcKind = "yeti", npcName = "Ulli, jeti i butë",
                npcLines = new[] {
                    "Brrr… Mirë se erdhe në Majat e Ngrira. Unë jam Ulli, mos ki frikë.",
                    "Toka këtu rrëshqet, kurse liqenet e akullit edhe më shumë. Lëviz me kujdes.",
                    "Ujqërit vrapojnë shpejt. Përdor dash për t'u shmangur dhe godit nga larg.",
                    "Shpirtrat e pyllit i ngrinë zemrat për t'u fshehur nga Hiri. Uji i pastër që sjell ti i shkrin ngadalë." },
                memories = new[] {
                    "Gdhendje në akull: “E ngrimë zemrën që Hiri të mos e gjejë. Kush sjell ujë të pastër, na zgjon.”",
                    "Kujtimi i Ullit: “Kam numëruar 36 500 netë. Sonte më në fund pashë dritë të gjelbër.”" },
                flowers = new[] { C("#f2f2f2"), C("#9fc8f0"), C("#c9b8f0") }
            },
            new LSLevel {
                name = "Shkretëtira e Zjarrtë", chapter = "Kapitulli 4 · Rojtari i humbur",
                chapterText = "Në zemër të shkretëtirës fle Golemi i Hirit. Ari beson se brenda tij ende rreh zemra e vjetër e Rojtarit.",
                intro = "Llavë, hi dhe djaj zjarri. Ringjall 3 pemët dhe zgjo Golemin e Hirit në qendër.",
                sky = C("#5a2a1e"), fogStart = 18, fogEnd = 88, ambSky = C("#ff9a6a"), ambGround = C("#1a0d0a"), sunCol = C("#ff8a4a"), sunInt = 1.1f,
                g1 = C("#3d312c"), g2 = C("#26201d"), hi = C("#4a3b35"), rock = C("#2f2a28"), amp = 4.5f, slip = 1,
                pool = "lava", pools = 10, wpools = 1, shrines = 3, count = 22, boss = true,
                decor = new[] { "basalt", "basalt", "rock", "deadtree" }, enemies = new[] { "imp", "imp", "drone", "beetle" },
                npcKind = "bird", npcName = "Ari, feniksi",
                npcLines = new[] {
                    "Unë jam Ari, feniksi i fundit. Zjarri ka përpirë gjithçka këtu.",
                    "Mos shkel në llavë! Kur një pemë ringjallet, llava përreth ftohet.",
                    "Kur të tria pemët marrin jetë, Golemi i Hirit zgjohet në qendër.",
                    "Golemi gjuan topa zjarri, bën valë (kërce mbi to!) dhe thërret djaj.",
                    "Golemi dikur ishte Rojtari i Pemës së Zemrës. Ndoshta, nëse e mund, Hiri do ta lërë të lirë." },
                memories = new[] {
                    "Pllakë e djegur: “Unë, Rojtari, betohem ta mbroj Pemën e Zemrës deri në frymën e fundit.”",
                    "Kujtimi i Arit: “Rojtari më mbajti në pëllëmbë kur isha zog i vogël. Ai nuk është i lig, është i sëmurë.”" },
                flowers = new[] { C("#e8622a"), C("#e8b43a"), C("#b8301a") }
            },
        };
    }
}
