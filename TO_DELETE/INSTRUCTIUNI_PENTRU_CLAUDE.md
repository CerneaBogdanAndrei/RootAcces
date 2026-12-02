# Pentru Claude: curățenie înainte de livrare

Utilizatorul vrea proiectul gata de încărcat (Google Drive / predare). Rămâne doar **jocul de bază** și documentația lui.
Se șterge tot ce ține de **asistentul AI** (Claude) și botul de playthrough din etapa P14 (o unealtă de testare, nu
parte din joc). La final, șterge și acest folder.

`main` e la v1.5, cu P14 merge-uit: botul terminat **și** reparațiile jocului găsite de el. Unity Editor trebuie să fie
închis; scripturile batch refuză să ruleze altfel.

## Atenție: „AI” din joc NU se șterge

`RootAccess/Assets/_Project/Scripts/AI/`, assembly-ul `RootAccess.AI`, `RootAccess.AI.csproj` și mențiunile de „AI” din
`ARCHITECTURE.md`, `RUBRIC.md`, `ROADMAP.md` și `Documentatie/DOCUMENTATIE.md` sunt **inteligența artificială a
inamicilor**: gardieni, drone, A*. Fac parte din joc și din barem. **Nu le atinge.**

## 0. Pregătire

1. Citește `CLAUDE.md` înainte să-l ștergi: are regulile proiectului (fără YAML scris de mână, comenzi, ce verifici în
   log-uri).
2. Fă un branch nou din `main` actualizat: `git checkout main && git pull && git checkout -b chore/livrare`.

## 1. Șterge ce ține de asistentul AI

| Ce | Cum |
|---|---|
| `CLAUDE.md` | șterge fișierul |
| `NEXT_PROMPT.md` | șterge fișierul, după ce citești „Probleme deschise” de mai jos |
| `SETUP_REPORT.md` | șterge fișierul (raportul sesiunii de setup făcute de Claude) |
| `README.md` | scoate rândul de tabel `\| [CLAUDE.md](CLAUDE.md) \| reguli pentru sesiunile Claude Code \|` |
| `RELEASE_REPORT.md` | linia 5 trimite la `SETUP_REPORT.md`: reformulează fraza fără link |
| `ROADMAP.md` | linia ~137 pomenește `SETUP_REPORT`: reformulează fără el |
| `.gitignore` | scoate linia `.claude/settings.local.json` și comentariul de deasupra ei, dacă există |
| `.claude/` | dacă apare un astfel de folder în repo, șterge-l |
| `TO_DELETE/` | șterge-l la final, cu tot cu acest fișier |

Verificare: căutarea `grep -rIil "claude\|anthropic" --exclude-dir=.git --exclude-dir=Library --exclude-dir=Logs
--exclude-dir=Temp --exclude-dir=Builds --exclude-dir=dist .` nu trebuie să mai găsească nimic.

## 2. Șterge botul de playthrough (P14), dar păstrează reparațiile jocului

**Atenție, s-a schimbat față de varianta veche a acestui fișier.** P14 a fost terminat și merge-uit în `main` (v1.5).
Aceleași fișiere conțin acum și reparații ale jocului găsite de bot, deci **nu** mai folosi
`git checkout main -- ...` și nici nu reveni la v1.4. Scoate doar ce ține de bot:

| Ce | Cum |
|---|---|
| `RootAccess/Assets/_Project/Scripts/Playthrough/` + `Playthrough.meta` | `git rm -r` |
| `scripts/playthrough.ps1` | `git rm` |
| `Scripts/Hacking/AssemblyInfo.cs` | scoate rândul `[assembly: InternalsVisibleTo("RootAccess.Playthrough")]` |
| `-ra-invulnerable` | scoate `InvulnerableArg` + `Invulnerable` din `Core/Dev/CommandLineAutomation.cs` și `_ignoreDamage` din `Player/PlayerHealth.cs` |
| traseul nivelurilor (opțional) | `Gameplay/World/RouteStep.cs`, `LevelRoute.cs` (+ `.meta`), metoda `LevelLayout.Route(...)` cu apelurile ei, `_route`/`_routeRoot` și crearea `LevelRoute` în `LevelLayout`/`SceneBuilder`; poți și să le lași (sunt date, desenate doar ca gizmo-uri) |
| documentația botului | `CLAUDE.md` dispare oricum; în `ARCHITECTURE.md`, `ROADMAP.md` (P14), `README.md` și `Documentatie/DOCUMENTATIE.md` scoate mențiunile despre `playthrough.ps1` / assembly-ul `Playthrough` (reparațiile din P14 rămân descrise) |

**Nu atinge reparațiile jocului din P14** (fiecare are test):
`Core/TriggerQueries.cs` și folosirea lui în `PlayerInteractor` și `EmpGrenade`; zona `EmpHitbox` a camerelor și lăzile cu
X înghețat (`PrefabFactory`); turnul din `LevelLayout.NodeChain`; checkpoint-ul `l6_cp_mid` (`SceneBuilder`); cronometrul
camerei din `SecurityCamera`; `HackingOverlay.OnCancel` intern; `PlayerController.WallContact`; fundalul listei de
obiective și tab-urile terminalului (`UIRootBuilder`); `-ra-save-dir` (`CommandLineAutomation`, `SessionService`,
scripturile); testele `InteractionTests`, `KeyboardInputTests` și cel nou din `HackingTerminalTests`.

- Șterge și `RootAccess/Logs/Playthrough/`, care e ignorat de git.
- `RootAccess/RootAccess.Playthrough.csproj` e generat de IDE: dispare singur sau îl ștergi.
- Apoi regenerează conținutul (`./scripts/build.ps1 -RebuildContent`) și citește log-urile (`RootAccess/Logs/*.log`):
  fără `error CS`, `Exception`, `Compilation failed` sau `[RootAccess][FAIL]`.

## 3. Ce PĂSTREZI

- Tot proiectul Unity: `RootAccess/Assets` (fără `Playthrough`), `Packages`, `ProjectSettings`.
- Generatoarele din `Scripts/Editor`: conținutul e generat din cod și fără ele proiectul nu se poate reface.
- Testele EditMode și PlayMode (sunt dovadă la punctul 12 din barem) și `RubricValidator`.
- Scripturile din `scripts/` (build, test, capture, smoke, package, co-op), mai puțin `playthrough.ps1`.
- `Tests/PlayMode/KeyboardInputTests.cs` și testul `DisabledCamera_StaysOffWhileTheDoorIsHacked`: testează jocul.
- Comutatoarele `-ra-*` din `CommandLineAutomation`: sunt pentru capturi și smoke-test, nu țin de AI.
- `Documentatie/`, `README.md`, `ARCHITECTURE.md`, `RUBRIC.md`, `ROADMAP.md`, `ASSETS.md`, `RELEASE_REPORT.md`.
- `Tests/PlayMode/InteractionTests.cs`: testează jocul, nu botul. Vezi punctul 4.

## 4. Probleme deschise (spune-le utilizatorului)

- Problemele vechi din `NEXT_PROMPT.md` (interacțiunea cu E, dialogul) sunt rezolvate în P14: E era un bug real
  (reparat, cu `InteractionTests`), dialogul era o problemă a botului.
- Sugestiile rămase sunt de echilibru, nu bug-uri: dronele din nivelul 6 te urmăresc până la nacele; sălile cu turele
  din nivelurile 3 și 6 sunt grele fără EMP. Decizia e a utilizatorului.

## 5. Verificare finală

1. `./scripts/build.ps1 -RebuildContent`.
2. `./scripts/test.ps1`. Așteptat: EditMode 136, PlayMode 57 (testele P14 rămân). Totul verde.
3. `./scripts/unity-batch.ps1 -Step rubric -ExecuteMethod RootAccess.EditorTools.RubricValidator.RunBatch` → 16/16 PASS.
4. Actualizează numărul de teste în `README.md` și `Documentatie/DOCUMENTATIE.md` (secțiunea „Testare și calitate”),
   dacă s-a schimbat.
5. Commit („chore: pregătire pentru livrare, fără fișierele asistentului AI și fără botul de playthrough”), PR în
   română, merge în `main` după verificări.

## 6. Pachetul pentru încărcare

- `./scripts/package-for-drive.ps1 -Build` face `dist/RootAccess_Project.zip` și `dist/RootAccess_Windows.zip`.
- **Fără `-IncludeGit`**: istoria git rămâne în afara arhivei (două mesaje vechi de commit pomenesc Claude).
- **Nu urca nimic pe Google Drive până nu cere utilizatorul explicit.** Spune-i doar unde sunt arhivele și cât de mari
  sunt.
- Nu rescrie istoria git și nu șterge nimic de pe GitHub (commit-uri, descrieri de PR) fără acordul explicit al
  utilizatorului.
- Folderul de memorie al lui Claude, din afara repo-ului (`C:\Users\...\.claude\`), nu face parte din proiect: nu-l
  atinge.
