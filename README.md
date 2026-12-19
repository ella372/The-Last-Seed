# The Last Seed

Lojë aventure 3D e ndërtuar në Unity. Lojtari kontrollon robotin e fundit kopshtar, që mban farën e fundit të Pemës së Zemrës, dhe synon ta rikthejë jetën në një botë të vdekur.

## Anëtaret e ekipit

- Pranvera Haliti
- Ajshe Asllani
- Ela Tafilaj
- Hana Xhemajli

## Qëllimi i lojës

Të ringjallen pemët e vdekura në 4 nivele dhe të mundet Golemi i Hirit në nivelin e fundit, që Pema e Zemrës të kthehet dhe bota të marrë jetë përsëri.

## Mekanika e lojës

- **Mbledhja:** roboti mbledh Farat e Jetës, pika uji, hekurishte, qeliza jete dhe kujtime (kristale vjollcë).
- **Mbjellja dhe ujitja:** fara mbillet te një pemë e vdekur (E). Pastaj pema ujitet 3 herë me kovën, që mbushet te stacionet e ujit. Pas çdo ujitjeje pema rritet disa sekonda dhe duhet mbrojtur nga armiqtë.
- **Luftimi:** roboti gjuan ujë. Ka edhe tri aftësi: Bloom (Q) godet gjithçka përreth, mburoja (F) kthen plumbat, dhe bomba me fara (R) dëmton dhe ngadalëson armiqtë.
- **Përparimi:** kur të gjitha pemët e nivelit marrin jetë, toka gjelbërohet dhe hapet portali për në nivelin tjetër. Me hekurishtet përmirësohet roboti te Punëtoria e Bolt-it.
- **Robotët:** Fidani (i balancuar), Drini (i rëndë, më shumë jetë dhe dëm) dhe Lira (e shpejtë, por me pak jetë).

## Nivelet

1. Fushat e Ndryshkura
2. Këneta Toksike
3. Majat e Ngrira
4. Shkretëtira e Zjarrtë (bosi: Golemi i Hirit)

## Si ta luash

**Online (versioni final për demo):** https://the-last-seed-web.vercel.app/
Hapet në shfletues, në laptop ose telefon, pa instalim.
Kodi QR për prezantimin (kolegët skanojnë dhe luajnë): https://the-last-seed-web.vercel.app/qr.html

Loja hostohet në Vercel nga dosja `web/` e degës `main`: çdo push në `main` e përditëson lojën online vetë.

Versioni final është **versioni web** në `web/index.html`: një skedar i vetëm HTML me three.js, që përmban të gjithë lojën. Ky është versioni që hostohet dhe prezantohet.

Projekti Unity në këtë repo (`Assets/Scripts/TheLastSeed3D`) është versioni i parë i lojës së re 3D. Mbetet si referencë dhe nuk ka përmirësimet e fundit (muzika, vështirësia, yjet, harta). Për ta hapur: Unity 6 (6000.6.7f1) → `Assets/Scenes/SampleScene` → Play.

## Kontrollet

| Tasti | Veprimi |
| --- | --- |
| WASD / shigjetat | lëvizja |
| Klik i majtë / J | gjuaj ujë |
| Space | kërce |
| Shift / K | dash |
| E | mbill, ujit, mbush kovën, hap arkën, fol |
| Q | Bloom |
| F | mburojë |
| R | bombë me fara |
| Esc / P | pauzë |
| Klik i djathtë / Z, X | rrotullo kamerën |
| M | harta |
| H | fshih / shfaq kartën e kontrolleve |

## Veçoritë e versionit final

- 4 nivele dhe bosi final, me 3 robotë për të zgjedhur.
- Vështirësia: Lehtë, Normale, Vështirë.
- Kombo kur mund armiqtë shpejt njëri pas tjetrit, me hekurishte shtesë.
- Pemët e ringjallura shërojnë robotin kur qëndron pranë tyre.
- 1–3 yje në fund të çdo niveli, sipas kohës dhe dëmit të marrë.
- Muzikë e krijuar nga kodi për çdo nivel, që ndryshon me armiqtë, natën dhe bosin.
- Harta (M), cikli ditë/natë, arka, dyqani i përmirësimeve.

## Teknologjitë

- **Versioni final (web):** HTML, CSS, JavaScript, three.js r128, Web Audio API.
- **Versioni Unity:** Unity 6, URP, C#, Input System.
- Në të dy versionet, modelet 3D, UI-ja dhe zërat krijohen nga kodi, pa asete të jashtme. Fizika (graviteti, lëvizja, përplasjet me rrathë) është shkruar vetë, pa motor fizike.

## Dokumentimi i projektit

Te `docs/` ndodhen:

- `GDD_v1.0.md`: dizajni i lojës finale (mekanikat, nivelet, rregullat e testueshme);
- `PLANI_I_PUNES.md`: si organizohet puna;
- `MESIME.md`: mësimet për diskutim.

Dokumentet e mëposhtme dorëzohen veçmas dhe nuk ndodhen në këtë repo:

- Project Charter v0.1: analiza e ideve, Problem Statement, rregullat e lojës, komponenti algoritmik dhe kufizimet e projektit.
- Project Charter v0.2: analiza e lojtarit dhe kontekstit të përdorimit, Player & Use Context Canvas, historitë e lojtarit dhe rreziqet e përvojës.
- Game Design Document (GDD) v0.1: Core Gameplay Loop, Game States, rregullat e testueshme, kushtet e fitores, rastet e testimit dhe Playtest Report.

Këto dokumente u shkruan për versionin e parë të lojës (grid me turne). Ku ndryshojnë nga GDD v1.0 dhe ky README, vlejnë GDD v1.0 dhe README, sepse përshkruajnë lojën finale.
