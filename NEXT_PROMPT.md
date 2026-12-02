# Root Access: ce a rămas de făcut (prompt pentru sesiunea următoare)

Data: 02.12.2026 · Repo: `D:\ProiectSPV` · GitHub: https://github.com/CerneaBogdanAndrei/RootAcces · Unity 6000.3.29f1
Citește întâi `CLAUDE.md` (reguli: fără YAML scris de mână, batchmode cu Editorul închis, texte în `Strings.cs`/`SeedContent.cs`
în română + engleză, un branch + PR în română pe etapă, merge doar după teste + build + `RubricValidator`).

## Starea de acum

- `main` are P14 (playthrough automat + reparațiile găsite de el), versiunea afișată **1.5**. Verde: 136 teste EditMode,
  57 PlayMode, validatorul 16/16, 65 de capturi refăcute.
- Botul a jucat campania în română și în engleză până la credite, fără erori în log. Raportul pe niveluri și capturile
  sunt în `RootAccess/Logs/Playthrough/RAPORT.md` (ignorat de git; se regenerează cu `./scripts/playthrough.ps1`).
- Reparații P14: tasta E (trigger-ele ascunse de `queriesHitTriggers`), EMP pe camere, lăzile care blocau tubul,
  turnul din nivelul 5, cronometrul camerei în timpul spargerii ușii, checkpoint `l6_cp_mid`, tab-urile terminalului în
  engleză, fundalul listei de obiective, `-ra-save-dir` pentru scripturi (ROADMAP, secțiunea P14).
- Rulări paralele ale botului: câte o instanță ia ~0,9 GB RAM. Pe mașina utilizatorului merg 3–4 deodată; rulările în
  fundal sunt oprite automat dacă memoria scade prea mult.

## Ce rămâne

- **Curățenia de livrare** (`TO_DELETE/INSTRUCTIUNI_PENTRU_CLAUDE.md`, actualizat pentru P14): doar când o cere
  utilizatorul. Nu mai folosi `git checkout main -- ...` pentru bot: reparațiile jocului stau în aceleași fișiere.
- **Google Drive**: nu urca nimic până nu cere utilizatorul. Arhivele din `dist/` sunt încă cele vechi (v1.0); le
  refaci cu `./scripts/package-for-drive.ps1 -Build` doar când le cere.
- Sugestii de echilibru (decizia utilizatorului): dronele din arena nivelului 6 urmăresc jucătorul până la nacele
  (raza de urmărire e față de jucător, nu față de poziția lor de bază); sălile cu turele din nivelurile 3 și 6 sunt grele
  fără EMP.
- O trecere cronometrată jucată de om (estimarea e ≈ 66 de minute; timpii pe nivel apar pe ecranul „Misiune îndeplinită”).
- `SETUP_REPORT.md` încă pomenește `SETUP_PROMPT.md`, care a fost șters (doar o mențiune istorică).
