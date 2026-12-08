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

1. Hap projektin me **Unity 6 (6000.6.7f1)**.
2. Hap `Assets/Scenes/SampleScene`.
3. Shtyp **Play**. Gjithçka ndërtohet nga kodi kur nis loja.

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

## Teknologjitë

- Unity 6, Universal Render Pipeline (URP), Input System
- C#
- Modelet 3D, UI-ja (IMGUI) dhe zërat krijohen nga kodi me primitivë të Unity-t, pa asete të jashtme.

Kodi i lojës ndodhet në `Assets/Scripts/TheLastSeed3D`.

## Dokumentimi i projektit

Dokumentet e mëposhtme dorëzohen veçmas dhe nuk ndodhen në këtë repo:

- Project Charter v0.1: analiza e ideve, Problem Statement, rregullat e lojës, komponenti algoritmik dhe kufizimet e projektit.
- Project Charter v0.2: analiza e lojtarit dhe kontekstit të përdorimit, Player & Use Context Canvas, historitë e lojtarit dhe rreziqet e përvojës.
- Game Design Document (GDD) v0.1: Core Gameplay Loop, Game States, rregullat e testueshme, kushtet e fitores, rastet e testimit dhe Playtest Report.

Këto dokumente u shkruan për versionin e parë të lojës. Ku ndryshojnë nga ky README, vlen ky README, sepse përshkruan lojën aktuale.
