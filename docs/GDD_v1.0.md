# The Last Seed – Game Design Document v1.0 (versioni final)

Ky dokument përshkruan lojën finale. GDD v0.1 dhe Project Charter v0.1–v0.2 u shkruan për versionin e parë të lojës (grid izometrik me turne). Ku ato ndryshojnë nga ky dokument, vlen ky dokument.

## 1. Përmbledhja

| | |
| --- | --- |
| Zhanri | Aventurë 3D në kohë reale, me luftim të lehtë dhe eksplorim |
| Platforma | Shfletues (desktop dhe telefon), versioni web me three.js |
| Lojtari | Një lojtar, 15–25 minuta për të gjithë lojën |
| Publiku | Studentë dhe lojtarë të rastësishëm, 12+ vjeç |
| Ideja | Roboti i fundit kopshtar mbjell Farat e Jetës dhe e rikthen botën në jetë |

## 2. Problemi dhe qëllimi

Loja trajton temën e shkatërrimit të mjedisit dhe ripërtëritjes së natyrës. Qëllimi i lojtarit është të ringjallë pemët e vdekura në 4 nivele dhe të mundë Golemin e Hirit, që Pema e Zemrës të rikthehet.

## 3. Cikli kryesor (core loop)

1. Merr Farën e Jetës.
2. Mbille te një pemë e vdekur (E).
3. Mbush kovën te një stacion uji dhe ujite pemën 3 herë.
4. Mbroje pemën nga armiqtë ndërsa rritet (6 sekonda pas çdo ujitjeje).
5. Kur të gjitha pemët e nivelit marrin jetë, toka gjelbërohet dhe hapet portali.
6. Te Punëtoria e Bolt-it, përdor hekurishtet për përmirësime, pastaj vazhdo te niveli tjetër.

## 4. Gjendjet e lojës

Porta → hyrja kinematografike → menyja (zgjedhja e robotit dhe e vështirësisë) → prologu → hyrja e nivelit → loja → pauza / vdekja / dyqani → niveli tjetër → fitorja.

## 5. Robotët

| Roboti | Jeta | Shpejtësia | Dëmi | Karakteri |
| --- | --- | --- | --- | --- |
| Fidani | 100 | 9.5 | 10 | I balancuar, për fillestarë |
| Drini | 160 | 7.8 | 15 | I rëndë dhe i fortë, por i ngadaltë |
| Lira | 75 | 12 | 8 | Shumë e shpejtë, dash pa pritje, pak jetë |

## 6. Nivelet

| Niveli | Ambienti | Veçoria |
| --- | --- | --- |
| 1. Fushat e Ndryshkura | Fushë okër me pemë të thata | Hyrje e butë, Bolt-i shpjegon lojën |
| 2. Këneta Toksike | Pellgje toksike, mjegull | Pellgjet ngadalësojnë dhe dëmtojnë |
| 3. Majat e Ngrira | Borë dhe akull | Akulli e bën robotin të rrëshqasë |
| 4. Shkretëtira e Zjarrtë | Lavë dhe bazalt | Bosi final: Golemi i Hirit |

## 7. Mekanikat

- **Luftimi:** gjuajtje uji (klik / J), Bloom (Q) që godet gjithçka përreth, mburoja (F) që kthen predhat, bomba me fara (R) që dëmton dhe ngadalëson.
- **Lëvizja:** WASD, kërcim i dyfishtë (Space), dash (Shift).
- **Burimet:** jeta, uji, Bloom, fara, kova (2 mbushje), hekurishte, kujtime (8 gjithsej).
- **Cikli ditë/natë:** natën armiqtë bëhen më të fortë, ndaj lojtari qëndron pranë dritës.
- **Arkat:** japin fuqi të përkohshme ose hekurishte.
- **Vështirësia:** Lehtë (armiqtë 70% jetë, 60% dëm), Normale, Vështirë (135% jetë, 140% dëm).
- **Kombo:** armiqtë e mundur brenda 3 sekondave japin hekurishte shtesë (deri +5).
- **Aura e pemës:** pranë një peme të ringjallur, jeta dhe uji rimbushen ngadalë.
- **Yjet:** 1–3 yje në fund të nivelit: 1 për përfundimin, 1 për kohën (nën 4:00 + 1 min për nivel), 1 për dëmin e vogël (nën 60 + 20 për nivel).
- **Harta (M)** dhe karta e kontrolleve (H).

## 8. Kushtet e fitores dhe të humbjes

- **Fitore e nivelit:** të gjitha pemët e nivelit marrin jetë dhe lojtari hyn në portal.
- **Fitore e lojës:** Golemi i Hirit mundet në nivelin 4.
- **Humbje:** jeta bie në 0. Lojtari rifillon nivelin aktual, me hekurishtet dhe përmirësimet që kishte në fillim të tij.

## 9. Rregulla të testueshme

| Rregulla | Si testohet |
| --- | --- |
| Pema bëhet e gjallë pas 3 ujitjeve dhe 3 × 6 s rritje | Mbill, ujit 3 herë, prit: gjendja dead → thirsty → grow → alive |
| Portali hapet vetëm kur të gjitha pemët jetojnë | Numëruesi "pemë të gjalla" duhet të jetë 3/3 |
| Mburoja e mban jetën të pandryshuar | Me F aktive, kontakti me armikun nuk ul jetën |
| Bomba dëmton dhe ngadalëson | Armiku i goditur humbet jetë dhe lëviz më ngadalë |
| Pauza e ngrin lojën | Pozicioni nuk ndryshon gjatë pauzës |

Rastet e plota të testimit dhe evidenca janë te PBT9 (Test Plan, Bug Backlog, Fix Evidence, Regression, Alpha Gate).

## 10. Teknologjia

- **Versioni final:** HTML, CSS, JavaScript, three.js r128, Web Audio API, në `web/index.html`.
- **Versioni Unity (referencë):** Unity 6, URP, C#, Input System, në `Assets/Scripts/TheLastSeed3D`.
- Modelet 3D, UI-ja, muzika dhe zërat krijohen nga kodi, pa asete të jashtme.
- Fizika është e shkruar vetë: graviteti (32 njësi/s²), lëvizja me inerci dhe fërkim, përplasjet me rrathë në 2D, terreni me funksion zhurme `H(x, z)`.

## 11. Hostimi

Loja hostohet falas në Vercel, nga dosja `web/` e degës `main`: https://the-last-seed-web.vercel.app/
Çdo push në `main` bën deploy automatik. Faqja me kod QR për demon: https://the-last-seed-web.vercel.app/qr.html
