# Mësime për diskutim

Gjashtë mësime nga zhvillimi i lojës, secili me një ngjarje që ndodhi realisht në projekt.

1. **Versioni i mjetit duhet të jetë i njëjtë për të gjithë.** Skriptat e reja nuk u kompiluan tri herë rresht (ValueTuple, FindFirstObjectByType, TextMeshPro), sepse u testuan në një projekt me Unity 2019.1, ndërsa repo ishte në Unity 6. *Diskutim:* si e fiksojmë versionin dhe e kontrollojmë para çdo PR?

2. **Ndryshimet e paruajtura bllokojnë Pull-in.** Pull-i u ndal nga ndryshime lokale në skriptat e lojës së vjetër dhe u zgjidh me një degë backup. *Diskutim:* commit të vegjël, degë për çdo punë, PR para merge-it.

3. **Një ndryshim mund të prishë diçka tjetër.** Gjatë kthimit në një version të mëparshëm, arkat pushuan së hapuri (B-04 te PBT9). *Diskutim:* pse regression testing duhet pas çdo fix-i.

4. **Dokumentimi vjetërohet bashkë me kodin.** README dhe issues përshkruanin ende lojën me grid dhe turne, pasi loja kishte ndryshuar. *Diskutim:* README dhe issues përditësohen në të njëjtin PR me kodin.

5. **Dy versione të së njëjtës lojë krijojnë kontradikta.** Përmirësimet e fundit (muzika, vështirësia, yjet) u bënë vetëm në versionin web, jo në Unity. U vendos që versioni web të jetë versioni final dhe kjo u shkrua qartë te README. *Diskutim:* një burim i vetëm i së vërtetës për lojën.

6. **Testuesi real gjen atë që kodi s'e tregon.** Pyetja "ku duhet ta mbjell farën?" dhe teksti që del jashtë kartës u gjetën vetëm duke luajtur. Edhe ngjyrat që "dukeshin mirë" në kod u gjykuan si shumë të ndritshme kur u pa loja. *Diskutim:* kush e luan lojën çdo javë dhe si e regjistrojmë?

7. **Hostimi zbulon probleme të reja.** Fillimisht provuam GitHub Pages, por kërkonte të drejta admin dhe një degë të veçantë; profesori na kërkoi të mos e përdorim. E kaluam lojën në Vercel, që e merr drejt nga dosja `web/` dhe bën deploy vetë pas çdo push. *Diskutim:* pse ia vlen të hostohet herët, jo vetëm para prezantimit.
