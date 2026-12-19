# Plani i punës

Puna organizohet sipas rrjedhës natyrale të zhvillimit, jo sipas personave. Çdo detyrë është një issue në GitHub, me milestone, etiketë dhe person përgjegjës te **Assignees** (jo në titull).

## Rrjedha (milestones)

1. **M1 · Pastrimi** – mbyllen issues e lojës së vjetër (grid, turne), hiqen asetet e papërdorura, README pa kontradikta.
2. **M2 · Forma finale** – versioni web si lojë finale; balancimi i vështirësisë dhe i yjeve; kontrollet në telefon.
3. **M3 · Testimi** – rrjedha e plotë e 4 niveleve, rezolucionet, PBT9 i përditësuar për versionin final.
4. **M4 · Hostimi dhe demoja** – loja online në Vercel (pa GitHub Pages), test në disa pajisje, kod QR për kolegët gjatë prezantimit.

## Statuset e një issue

Backlog → Në punë → Në review (PR) → Testuar → Kryer.
Një issue mbyllet vetëm pasi është testuar, mundësisht me `Closes #N` te PR-ja që e zgjidh.

## Etiketat

`bug` · `enhancement` · `documentation` · `testim` · `ui-ux` · `gameplay` · `hostim`

## Rregullat për një issue të mirë

- Titulli përshkruan punën, pa emër personi.
- Ka kriter pranimi: çfarë duhet të ndodhë që të mbyllet.
- Një issue = punë që kryhet brenda 1–3 ditëve; më e madhe ndahet.
- Lidhet me PR-në që e zgjidh.

## Issues e vjetra

Issues #9–#42 u shkruan për lojën e parë me grid izometrik dhe turne (Move/Wait/End Turn, Moss, healPerTurn). Loja u zëvendësua me versionin 3D (PR #43), prandaj ato u mbyllën me koment. Dublikatat (#25, #28, #42 "Reinforcements në Level 3") u mbyllën si `duplicate`. Detyrat që kanë ende kuptim (testimi i niveleve, rezolucionet, pastrimi i repos) mbetën të hapura dhe u vendosën në milestone-in përkatës.
