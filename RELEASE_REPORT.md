# Root Access v1.5: raport de livrare

Data: 02.12.2026 · Versiunea `1.5` · Unity 6000.3.29f1 · Repo: https://github.com/CerneaBogdanAndrei/RootAcces

Raportul descrie starea proiectului la livrare. Jocul complet (poveste, controale, niveluri, mecanici, arhitectură,
barem, capturi) e descris în [Documentatie/DOCUMENTATIE.md](Documentatie/DOCUMENTATIE.md); etapele, în
[ROADMAP.md](ROADMAP.md).

## Ce s-a livrat, pe etape (PR-uri integrate în `main`)

| PR | Etapă | Conținut |
|---|---|---|
| #1 | Shader Graph | grafurile pentru hologramă, dizolvare, neon pulse și iarba cu vânt, generate din noduri reale |
| #2 | P2 | terminalul personal (inventar, abilități, misiuni, magazin, contracte), 8 abilități cu efecte, grenada EMP |
| #3 | P3 | constructorul de niveluri pe segmente, Nivelul 1 refăcut, Nivelul 2, auzul gardienilor, alarme, lunetist, gropi, lanțul de misiuni, tab-ul Călătorie |
| #4 | P4 | Nivelurile 3–5 (ferma de servere, canalizarea cu stavilă, sediul), apa cu refracție (Shader Graph) |
| #5 | P5 | copaci cu oase (2D Animation, SpriteSkin), cutscene-uri Timeline (intro și final) |
| #6 | P6 | timpul pe nivel și recordurile, XP în HUD, briefing în Hub, raportul de durată estimată |
| #7 | P7 | co-op asimetric: ecran împărțit local + LAN (Netcode), consola Operatorului |
| #8 | P8 | documentația cu capturi, README, raportul de livrare, tag-ul `v1.0`, arhivele |
| #9 | P9 | grafică pixel art pictată din cod: personaje cu schelet, 7 biomuri de tile-uri, 43 de piese de decor și lămpi, key art în meniu (v1.1) |
| #10 | P10 | 15 jurnale de date ascunse, tab-ul Jurnale, contractul arhivistului, tuburi de ventilație prin care treci ghemuit |
| #11 | P11 | Nivelul 6, antena Halden: nacele, ventilatoare cu curent de aer, grilaje care cad, arcuri electrice, transmisia apărată, finalul pe antenă (v1.2) |
| #12 | P12 | limba română / engleză din meniu și din Setări, peste 400 de texte traduse (v1.3) |
| #13 | P13 | co-op pe ecran împărțit fără suprapuneri, lista de obiective din HUD cu indiciul spre terminalul de călătorie (v1.4) |
| #14 | P14 | parcurgere completă a jocului și reparațiile găsite: interacțiunea cu tasta E, EMP pe camere, lăzile, nivelurile 3–6, tab-urile în engleză (v1.5) |

## Verificări la livrare

| Verificare | Rezultat |
|---|---|
| `scripts/test.ps1` | EditMode **136/136**, PlayMode **57/57** |
| `scripts/build.ps1 -RebuildContent` | conținutul se regenerează fără erori; `RootAccess.exe` (folder de build de ~114 MB) |
| `RubricValidator` | **16/16 PASS**: toate cele 12 puncte, **Cinematice**, **Multiplayer**, „Durată ≥ 30 min” și „Prezentare barem” |
| `scripts/coop-lan-smoke.ps1` | **8/8**: gazda ascultă, clientul se conectează, primește harta și țintele, ușa se deschide la comanda Operatorului, fără excepții |
| `scripts/capture.ps1` | **65/65** capturi în `Documentatie/screenshots` (1920×1080), fără excepții în log-uri |
| Parcurgere completă | campania în română și în engleză, de la meniu până la credite, cu daune activate, fără erori în log |
| Durata estimată | ≈ 66 de minute (Hub + 6 niveluri + cutscene-uri), din `Logs/PlaytimeEstimate.md` |

## Arhive

Generate cu `./scripts/package-for-drive.ps1 -Build` în `dist/` (în afara git):

| Fișier | Conținut | Mărime |
|---|---|---|
| `RootAccess_Project.zip` | proiectul Unity complet (cod, generatoare, scene, documentație, capturi), fără `Library`/`Temp`/`Logs`/`Builds` | ~35 MB |
| `RootAccess_Windows.zip` | jocul gata de rulat: dezarhivezi și pornești `RootAccess\RootAccess.exe`, fără instalare; `CITESTE-MA.txt` cu cerințele și controalele | ~41 MB |

**Cerințe pentru joc:** Windows 10 sau 11 pe 64 de biți, placă video cu DirectX 11 sau 12 (merg și cele integrate),
~250 MB pe disc, 2 GB RAM. **Pentru proiect:** Unity Hub + editorul 6000.3.29f1 cu *Windows Build Support*; pachetele
Unity se descarcă singure la prima deschidere (`Packages/manifest.json`).

## Ce rămâne de făcut de dezvoltator

1. **Urcarea arhivelor pe Google Drive** (cele două fișiere din `dist/`) și partajarea link-ului.
2. **O trecere completă cronometrată**: timpii reali apar pe ecranul „Misiune îndeplinită” al fiecărui nivel.
3. **Co-op pe două PC-uri**: la prima pornire a gazdei, Windows Firewall cere permisiunea pentru `RootAccess.exe`
   (portul 7777). Testul automat rulează pe același PC.

## Limitări cunoscute

- Grafica și sunetele sunt generate din cod (pixel art pictat procedural, sunete sintetizate); pachetele de artă
  externe rămân opționale (vezi [ASSETS.md](ASSETS.md)).
- Co-op-ul LAN folosește IP direct (fără Relay/join prin internet).
- Dronele nu au rute de patrulare: stau pe loc până văd jucătorul, apoi îl urmăresc cât e la mai puțin de 16 m.
- Dificultatea nu a trecut printr-un playtest cu alți jucători; cele mai grele locuri sunt nacelele din nivelul 6
  (dronele te urmăresc până acolo) și sălile cu turele din nivelurile 3 și 6.
