# Root Access: documentația jocului

Joc 2D side-scrolling de tip **stealth-platformer** într-un oraș cyberpunk, realizat în Unity 6 cu C#, pentru disciplina
„Joc 2D de tip singleplayer/multiplayer în Unity cu C#”.

| | |
|---|---|
| **Gen** | stealth-platformer 2D cu hacking, single-player + co-op asimetric pentru doi jucători |
| **Motor** | Unity 6000.3.29f1 (6.3 LTS), Universal Render Pipeline 2D, Input System, Cinemachine 3, Timeline, 2D Animation, Netcode for GameObjects |
| **Platformă** | Windows x64; tastatură + mouse sau gamepad |
| **Durată** | Ascunzătoarea + 6 niveluri + cutscene-uri, aproximativ 66 de minute la prima trecere (estimare, vezi §11), plus căutarea celor 18 jurnale de date |
| **Limbă** | jocul e în română sau engleză, la alegere din meniu (interfață, dialoguri, misiuni, jurnale, indicii); documentația e în română |
| **Autor** | Cernea Bogdan-Andrei |
| **Versiune** | 1.5 |
| **Cod sursă** | https://github.com/CerneaBogdanAndrei/RootAcces |

![Meniul principal](screenshots/01-meniu-principal.png)

## Cuprins

1. [Povestea](#1-povestea)
2. [Cum pornești jocul](#2-cum-pornești-jocul)
3. [Controale](#3-controale)
4. [Structura jocului](#4-structura-jocului)
5. [Nivelurile](#5-nivelurile)
6. [Mecanici](#6-mecanici)
7. [Co-op asimetric](#7-co-op-asimetric)
8. [Grafică, animație, sunet](#8-grafică-animație-sunet)
9. [Arhitectura tehnică](#9-arhitectura-tehnică)
10. [Maparea pe barem](#10-maparea-pe-barem)
11. [Durata de joc](#11-durata-de-joc)
12. [Testare și calitate](#12-testare-și-calitate)
13. [Build și livrare](#13-build-și-livrare)
14. [Limitări și pași rămași](#14-limitări-și-pași-rămași)
15. [Anexă: capturi de ecran](#15-anexă-capturi-de-ecran)

---

## 1. Povestea

Sectorul 7 e un oraș care nu doarme niciodată, iar rețeaua lui nu uită nimic. Corporațiile dețin serverele; tu ești un
hacker care deține cheile. Lucrezi din **ascunzătoare** (Hub) împreună cu **Operatorul**, o voce în cască care urmărește
camerele orașului și te ghidează prin fiecare misiune.

Povestea urmează un singur fir, misiune după misiune (fiecare deblochează nivelul următor):

1. **Primul contract**: un client anonim vrea datele unui laborator de pe acoperișurile Sectorului 7. Spargi ușa de
   serviciu, recuperezi fragmentul de date și ajungi la punctul de extracție.
2. **Turnul de birouri**: fragmentul conține o adresă, seiful de date al firmei **Halden Systems**, la etajul 2 al
   turnului. Repornești liftul de serviciu și spargi seiful.
3. **Ferma de servere**: seiful trimitea totul către ferma de servere a corporației, unde se află cheia de acces la
   sediu. Treci prin hale păzite de drone și spargi nucleul de servere.
4. **Sub oraș**: sediul e sigilat. Singura intrare nesupravegheată trece prin canalizare, pe sub ziduri, prin apă.
5. **Root Access**: mainframe-ul din vârful sediului. Cu el, orașul întreg răspunde la comanda ta.
6. **Transmisia**: Varga a cerut un singur lucru, ca datele să ajungă înapoi la oameni. Urci pe antena sediului și
   pornești emițătorul, care preia fiecare ecran din oraș.

Jocul începe cu o scenă cinematică (intro) și se încheie cu un final cinematic urmat de credite.

| ![Intro](screenshots/34-cutscene-intro-titlu.png) | ![Finalul](screenshots/36-cutscene-final.png) |
|---|---|

## 2. Cum pornești jocul

### Build-ul gata făcut

Jocul nu se instalează: îl copiezi pe orice PC cu Windows și îl pornești.

1. Dezarhivează `RootAccess_Windows.zip` (oriunde, de exemplu pe Desktop sau pe un stick).
2. Pornește `RootAccess\RootAccess.exe`. Lângă el e `CITESTE-MA.txt` cu cerințele și controalele.
3. Din meniu: **Joc nou** (intro → ascunzătoarea), **Continuă** (ultima salvare), **Co-op**, **Setări**,
   **Limba** (română ↔ engleză), **Prezentare barem**, **Credite**, **Ieșire**.

**Cerințe:** Windows 10 sau 11 pe 64 de biți; o placă video cu DirectX 11 sau 12 (merg și cele integrate, Intel Iris Xe
sau AMD Radeon); ~250 MB pe disc și 2 GB RAM; tastatură + mouse sau gamepad. Salvarea stă în
`%USERPROFILE%\AppData\LocalLow\CerneaBogdanAndrei\Root Access\Saves`.

### Limba jocului

Butonul **Limba: Română** din meniul principal trece tot jocul în engleză (devine *Language: English*); încă un click
îl aduce înapoi. Aceeași alegere există în **Setări → Limbă**, care se deschide și din meniul de pauză, deci limba se
poate schimba și în mijlocul unui nivel. Schimbarea se vede imediat (butoane, HUD, indicii din nivel, misiuni,
jurnale, dialoguri, subtitrări) și se ține minte la următoarea pornire.

| ![Meniul în engleză](screenshots/47-en-meniu-principal.png) | ![Nivelul 1 în engleză](screenshots/49-en-nivel1.png) |
|---|---|
| ![Setări în engleză](screenshots/48-en-setari.png) | ![Misiunile în engleză](screenshots/50-en-terminal-misiuni.png) |

### Din Unity Editor

1. Unity Hub + editorul **6000.3.29f1** cu modulul *Windows Build Support (Mono)*.
2. *Add project from disk* → folderul `RootAccess`. Dacă pornești din `RootAccess_Project.zip`, dezarhivează-l aproape
   de rădăcina discului (de exemplu `C:\Proiecte\`), ca să eviți căile mai lungi de 260 de caractere.
3. Deschide `Assets/_Project/Scenes/Bootstrap/Bootstrap.unity` și apasă Play (orice altă scenă pornește și direct).

## 3. Controale

| Acțiune | Tastatură + mouse | Gamepad |
|---|---|---|
| Mișcare | A / D (sau săgeți) | stick stâng / D-pad |
| Săritură (ținută = mai sus), dublu salt, wall-jump | Space | A / Cross |
| Dash | Shift stânga / click dreapta | RB / R1 |
| Ghemuire (mers fără zgomot) | Ctrl stânga / C / S | B / Circle |
| Interacțiune (terminal, nod, lift, consolă) | E | X / Square |
| Grenadă EMP (spre cursor / stick-ul drept) | G / click stânga | RT / R2 |
| Terminal personal | Tab / I | Select |
| Pauză | Esc | Start |
| Panoul de barem | F1 | — |
| Minijocuri de hacking | săgeți / mouse + Enter, Esc = abandonează | D-pad + A, B = abandonează |
| Cutscene | Enter / Esc = sari peste | A / B |
| **Operator în co-op local** | Numpad 8 / 2 = alege ținta, Numpad 5 = execută | D-pad sus / jos, A = execută |

Tastele pentru Săritură și Interacțiune se pot schimba din **Setări → Controale**. Tot acolo se aleg limba (română sau
engleză) și se reglează volumul (general, muzică, efecte, interfață), rezoluția, fullscreen-ul și VSync.

## 4. Structura jocului

```
Meniu principal ──Joc nou──► Intro (Timeline) ──► Ascunzătoarea (Hub)
       │                                              │  briefing, magazin, abilități, contracte, călătorie
       ├─Continuă──► ultima salvare                   ▼
       ├─Co-op──► Local / Găzduiește LAN / Alătură-te   Nivelul 1 ──► Nivelul 2 ──► … ──► Nivelul 6 ──► Final (Timeline) ──► Credite
       └─Prezentare barem (14 camere)                 (fiecare ieșire: „Misiune îndeplinită”, deblocare, salvare)
```

### Ce ai de făcut (lista de obiective)

În dreapta sus, HUD-ul arată contractul activ și **toate obiectivele lui**, în ordine:

- pasul de făcut acum e evidențiat (cyan, cu `>` în față);
- pașii terminați sunt bifați `[x]` și tăiați;
- bonusul opțional („nu declanșa alarma”) e galben și devine roșu `[!]` dacă alarma pornește;
- pașii care cer mai multe lucruri arată un contor (de exemplu *Găsește jurnale de date (3/10)*);
- în ascunzătoare, dacă următorul pas e un nivel, apare și unde mergi: *Mergi la terminalul de călătorie [E] și alege
  „Acoperișuri și parc”*;
- contractele secundare active apar dedesubt, câte un rând cu pasul următor.

Lista se actualizează imediat ce termini un pas și urmează limba aleasă.

### Ascunzătoarea (Hub)

Bază între misiuni, cu un briefing la intrare și cinci console:

- **Panoul de contracte** (darknet): misiuni secundare, „Curier de date” și „Fantoma de pe acoperiș”.
- **Magazinul**: grenadă EMP (60 credite), cheie USB (90), exploit zero-day (250).
- **Terminalul de abilități**: singurul loc unde se cheltuie XP.
- **Consola de călătorie**: tab-ul *Călătorie* listează nivelurile 1–6. Cele blocate apar gri; ieșirea dintr-un nivel îl
  deblochează pe următorul.
- **Teleportul spre Prezentarea baremului.**

| ![Ascunzătoarea](screenshots/03-hub.png) | ![Călătorie](screenshots/22-terminal-calatorie.png) |
|---|---|

### Terminalul personal (Tab)

Oprește timpul și are tab-urile **Inventar**, **Abilități**, **Misiuni**, **Jurnale**, plus **Magazin**, **Contracte**
sau **Călătorie** când e deschis de la o consolă din Hub.

| ![Inventar](screenshots/04-terminal-inventar.png) | ![Abilități](screenshots/05-terminal-abilitati.png) |
|---|---|
| ![Magazin](screenshots/06-terminal-magazin.png) | ![Misiuni](screenshots/08-terminal-misiuni.png) |

### Jurnale de date

Fiecare nivel ascunde **3 jurnale de date** (18 în total), în locuri la care ajungi doar dacă ieși de pe drumul
principal: în vârful zidului din hornul de wall-jump, pe capătul pasarelei de deasupra gardianului, pe stâlpul din arena
dronelor, lângă tureta de pe margine, între ultimele două lasere, pe fundul bazinelor, pe treapta din puțul stavilei sau
la jumătatea unui tub de ventilație, deasupra nacelei, pe un grilaj suspendat. Împreună spun povestea Halden Systems: Proiectul OCHI (camerele din tot orașul),
inginerul L. Varga care a scos primul fragment și contul root lăsat ca ușă din spate.

- Un jurnal găsit dă **25 de credite și 20 XP** și apare în tab-ul **Jurnale**, unde se poate citi. Jurnalele lipsă
  arată doar nivelul în care sunt ascunse.
- Jurnalele rămân găsite în salvare; când revii într-un nivel, apar doar cele pe care nu le-ai luat încă.
- Contractul **Arhivarul** (avizierul din Hub) cere 10 jurnale și plătește 500 de credite și 250 XP. Jurnalele găsite
  înainte să accepți contractul se numără.

![Tab-ul Jurnale](screenshots/40-terminal-jurnale.png)

### Progresie și salvare

- **Misiunea principală** e un lanț: când se termină misiunea unui nivel, pornește automat cea a nivelului următor
  (`QuestDefinition.followUpQuest`). Fiecare misiune are un obiectiv bonus opțional: „nu declanșa alarma”.
- **Recompense:** credite (magazin) și XP (abilități), din misiuni, terminale sparte și pickup-uri.
- **Salvare** automată la checkpoint-uri, la ieșirea din nivel și înainte de călătorie (JSON versionat în
  `%USERPROFILE%\AppData\LocalLow\CerneaBogdanAndrei\Root Access\Saves`). Se salvează: scena, checkpoint-ul, creditele, XP-ul, abilitățile,
  inventarul, misiunile, nivelurile deblocate, terminalele sparte, jurnalele găsite și **cel mai bun timp pe fiecare nivel**.
- **Ecranul „Misiune îndeplinită”** arată timpul petrecut în nivel, recordul, timpul total, creditele, XP-ul și
  nivelul de urmărire.

## 5. Nivelurile

Nivelurile sunt construite din **segmente** reutilizabile (`Editor/Generation/LevelLayout.cs`), puse unul după altul
de la stânga la dreapta. Fiecare segment își face propria podea, așa că ordinea lor se poate schimba ușor.

| Segment | Ce cere de la jucător |
|---|---|
| Acoperișuri | sărituri peste gropi între clădiri; căderea costă o viață și te întoarce pe marginea dinainte |
| Horn de wall-jump | intri sub un zid și urci sărind dintr-un perete în altul |
| Patrulă | gardian cu rută, umbră în care te ascunzi, lăzi, pasarelă pe deasupra |
| Poartă cu cameră | cameră care baleiază și ușă blocată: oprești camera de la terminal, apoi spargi ușa |
| Coridor cu lasere | tunel prea jos ca să sari peste lasere: treci în pauza lor sau oprește-le de la terminal |
| Salt prin noduri / lanț de turnuri | clădiri prea înalte; nodurile de rețea te teleportează pe acoperiș sau din turn în turn |
| Arena dronelor | drone care te urmăresc pe un drum A* în jurul stâlpilor |
| Lift | spargi terminalul liftului, urci la etajul următor |
| Seif de date | terminal de date (Wire Connect) care dă un fragment de date și obiectivul misiunii |
| Sala cu turele | turele care trag; te adăpostești după lăzi sau folosești EMP-ul |
| Bazin / scufundare | înot, lăzi care plutesc, ziduri coborâte în apă sub care treci pe dedesubt |
| Puțul cu stavilă | spargi stavila, apa umple puțul și te ridică până la marginea care altfel e prea sus |
| Tub de ventilație | o trecere înaltă de un singur tile: o traversezi doar ghemuit (Ctrl), fără zgomot |
| Traversare cu nacela | o nacelă merge singură dintr-o parte în alta a golului; urci pe ea și te duce cu ea |
| Curent de aer | ventilatorul din podea te ridică peste un zid prea înalt (unul pornește doar după hack, altul suflă în rafale) |
| Pasarelă cu grilaje | grilajele ruginite cad la jumătate de secundă după ce calci pe ele și revin după 3 s |
| Transmisia | spargi emițătorul și rămâi pe platformă 24 s, cât vin dronele; la 100% se deschide ușa spre ieșire |
| Checkpoint / ieșire | salvare și reapariție / finalul nivelului |

### Nivelul 1: Acoperișuri și parc (tutorial, exterior)

Start cu indicații de control și dialogul Operatorului, parc pe acoperiș (copaci cu oase legănați de vânt, iarbă care
se îndoaie în jurul jucătorului), patru gropi între clădiri, hornul de wall-jump, primul gardian (cu pasarelă pe
deasupra), poarta de securitate cu ușa din misiune, tunelul cu lasere și podea electrică, tubul de ventilație, turnul urcat prin noduri de
rețea (cu fragmentul de date pe acoperiș), arena cu două drone și ultimele gropi până la extracție. Ploaie, skybox de noapte
și parallax.

| ![Parc](screenshots/09-nivel1-parc.png) | ![Acoperișuri](screenshots/21-nivel1-acoperisuri.png) |
|---|---|
| ![Securitate](screenshots/10-nivel1-securitate.png) | ![Drona](screenshots/15-nivel1-drona.png) |

### Nivelul 2: Turnul de birouri (interior, două etaje)

Hol cu camere, gardian cu pasarelă, poartă (ușă de dificultate 2), coridor cu trei lasere, liftul de serviciu blocat,
etajul doi cu un **lunetist** (trage de la distanță), sala cu turele (cu un EMP la intrare), seiful de date, un gardian
greu și o dronă înainte de ieșirea pe acoperiș.

| ![Hol](screenshots/23-nivel2-hol.png) | ![Lift](screenshots/25-nivel2-lift.png) |
|---|---|

### Nivelul 3: Ferma de servere

Hale cu rafturi de servere, arene cu drone, un coridor cu patru lasere, **lanțul de turnuri** traversat nod → nod → nod
peste gol, poartă de dificultate 3, gardian greu, încă o arenă cu trei drone, nucleul de servere (spargere de
dificultate 3) și sala cu turele.

| ![Servere](screenshots/28-nivel3-servere.png) | ![Noduri](screenshots/29-nivel3-noduri.png) |
|---|---|

### Nivelul 4: Canalizarea

Bazine cu lăzi care plutesc, ziduri coborâte în apă (te scufunzi pe sub ele), **puțul cu stavilă** (apa urcă după
spargere și te duce până la marginea de sus), lasere, drone, încă un bazin cu scufundare și o poartă păzită sub
fundația sediului. Apa folosește shaderul de refracție (§8).

| ![Apă](screenshots/30-nivel4-apa.png) | ![Stavila](screenshots/31-nivel4-stavila.png) |
|---|---|

### Nivelul 5: Sediul corporației

Toate mecanicile în secvență: poartă de dificultate 3, gardian greu, patru lasere, liftul executiv, lunetist, trei drone,
turele, lanțul de noduri și mainframe-ul (spargere de dificultate 4). Ieșirea de pe acoperiș deblochează antena.

| ![Sediul](screenshots/32-nivel5-sediu.png) | ![Liftul executiv](screenshots/33-nivel5-lift.png) |
|---|---|

### Nivelul 6: Antena Halden (finalul, exterior, la înălțime)

Antena din vârful sediului, deasupra norilor; orașul se vede departe, dedesubt. Punțile de oțel stau pe o structură cu
zăbrele prin care se vede cerul. Pe drum:

- o **nacelă** de spălat geamuri care traversează singură golul (jurnalul atârnă deasupra ei, pentru o săritură din mers);
- un **ventilator** oprit: îi spargi terminalul și curentul de aer te ridică peste un zid de 9 tile-uri;
- o **pasarelă cu grilaje ruginite** care cad sub tine, **arcuri electrice** ciclice, un tub de ventilație și arena dronelor;
- **două nacele** la rând, un lunetist și un al doilea ventilator care suflă în **rafale**, apoi sala cu turele;
- **transmisia**: spargi emițătorul (Wire Connect, dificultate 3), alarma pornește și rămâi pe platformă 24 de secunde.
  Bara „TRANSMISIE” din HUD urcă doar cât stai lângă emițător; dacă pleci, se oprește (nu se resetează). Trei drone vin
  pe rând; două grenade EMP și o pasarelă te ajută. La 100% dronele cad, ușa se deschide și ieșirea pornește finalul.

| ![Antena](screenshots/42-nivel6-antena.png) | ![Nacela](screenshots/43-nivel6-nacela.png) |
|---|---|
| ![Ventilatorul](screenshots/44-nivel6-ventilator.png) | ![Grilajele](screenshots/45-nivel6-grilaje.png) |
| ![Transmisia](screenshots/46-nivel6-transmisie.png) | ![Finalul pe antenă](screenshots/36-cutscene-final.png) |

## 6. Mecanici

### Mișcare (Rigidbody2D + FSM)

Accelerație și frânare diferite pe sol și în aer, săritură cu înălțime variabilă (gravitație mai mare la eliberarea
tastei și la cădere), **coyote time** 0,1 s, **jump buffer** 0,12 s, **dublu salt**, **dash** cu cooldown, **wall-slide +
wall-jump**, **ghemuire** cu verificarea tavanului, **înot** (ieșire la suprafață cu săritură) și impact la aterizare
(shake, praf, sunet, zgomot). Stările: Grounded, Airborne, WallSlide, Dash, Swim, Hack, Hurt, Dead, Teleport.

### Stealth

- **Conuri de vedere** (raycast) pe gardieni, camere și turele. Cât timp te văd, crește conștientizarea gardianului și
  **nivelul de urmărire**. Pragurile 25 / 60 / 100 schimbă muzica (stealth → alertă), snapshot-ul de sunet și HUD-ul (la
  100: „BLOCARE TOTALĂ”).
- **Umbre** (HideZone) care te fac invizibil; ghemuit ești mai greu de observat.
- **Zgomot:** pașii (rază ~4,5 m, mai mare pe metal și sticlă, mai mică pe iarbă), aterizările dure și exploziile EMP se
  aud. Gardienii aflați în rază vin să verifice; un zid între tine și gardian înjumătățește raza. Mersul ghemuit nu face
  zgomot, iar abilitatea „Pași silențioși” reduce raza la 30%.
- **Alarme:** camerele și senzorii de mișcare declanșează alarma, iar gardienii din apropiere vin la locul ei.

### Hacking (3 minijocuri)

| Terminal | Minijoc | Ce faci | Efect |
|---|---|---|---|
| Ușă (`Terminal_Door`) | Pattern Memory | memorezi și repeți o secvență | deschide ușa |
| Cameră (`Terminal_Camera`) | Port Scan | oprești cursorul în fereastra portului deschis | dezactivează camera 20 s |
| Date (`Terminal_Data`) | Wire Connect | conectezi firele de aceeași culoare | fragment de date + credite |

Dificultatea e între 1 și 5. Un eșec adaugă +15 la urmărire. Terminalele generice opresc laserele, deblochează liftul,
nodurile sau stavila. Un terminal spart rămâne spart (salvat).

| ![Pattern Memory](screenshots/11-hacking-pattern-memory.png) | ![Port Scan](screenshots/12-hacking-port-scan.png) | ![Wire Connect](screenshots/13-hacking-wire-connect.png) |
|---|---|---|

### Abilități (3 ramuri, 8 abilități cu efecte reale)

| Ramură | Abilitate | Cost | Efect |
|---|---|---|---|
| Stealth | Pași silențioși | 100 XP | pașii se aud de trei ori mai încet (raza zgomotului × 0,3) |
| Stealth | Camuflaj optic | 180 XP | urmărirea crește cu 30% mai încet când ești văzut |
| Hacking | Overclock neural | 120 XP | fiecare terminal e cu un nivel mai ușor |
| Hacking | A doua șansă | 160 XP | o încercare suplimentară automată după un eșec |
| Hacking | Acces de la distanță | 240 XP | spargi terminale de la ~4 m |
| Hardware | Servo-picioare | 120 XP | dash-ul se reîncarcă cu 40% mai repede |
| Hardware | Blindaj subdermal | 180 XP | +1 punct de viață maxim |
| Hardware | Condensatori EMP | 220 XP | raza grenadelor EMP +50% |

### Obiecte

Grenadă EMP (se aruncă; dezactivează camere, drone și turele și amețește gardienii), cheie USB, fragment de date, exploit
zero-day. Jocul nou pornește cu 150 de credite și 2 grenade EMP.

### Inamici și AI

- **Gardieni** (FSM): Patrol → Suspicious → Chase → Search → Return, plus **Investigate** (merg la un zgomot). Gardianul
  greu e mai lent, dar lovește de două ori mai tare și aude mai bine; **lunetistul** vede de departe și trage proiectile. Toate cele trei
  variante sunt prefab variants ale lui `Guard`.
- **Camere de securitate**: baleiază, detectează și declanșează alarma; se pot dezactiva prin hacking, EMP sau de către
  Operator.
- **Drone**: zboară după jucător pe un drum calculat cu **A\*** propriu (grilă din layerele de coliziune, heap binar,
  coadă de cereri limitată pe cadru), cu netezirea drumului prin linie de vedere.
- **Turele**: trag proiectile din pool când te văd.

### Mediu

- **Apă**: suprafață din arcuri amortizate (valuri la intrare), `BuoyancyEffector2D` (lăzile plutesc), înot, snapshot
  audio subacvatic și **stavila** care ridică nivelul apei.
- **Gropi**: −1 viață și revenire pe marginea dinainte (`FallZone`).
- **Vânt**: rafale (`WindZone2D`), copaci cu oase care se leagănă și iarbă care se îndoaie în jurul jucătorului.
- **Pericole**: lasere și arcuri electrice care pornesc și se opresc ciclic, podea electrică.
- **Antena (nivelul 6)**: nacele care te poartă (`MovingPlatform`), curenți de aer (`Updraft`), grilaje care cad
  (`CrumblingPlatform`) și emițătorul cu transmisia apărată (`UplinkStation`).
- **Lift**, **uși**, **noduri de rețea** (teleport cu dizolvare și traseu de particule), **checkpoint-uri**.

## 7. Co-op asimetric

Doi jucători, două roluri:

- **Infiltratorul** joacă nivelul exact ca în single-player.
- **Operatorul** vede o **hartă schematică** a nivelului (zidurile, Infiltratorul, ușile, camerele, gardienii) și are
  un buget de **energie** care se reface (6/s, maximum 100). Poate să **comute o ușă** (35), să **bucleze o cameră** timp
  de 8 secunde (25) sau să **distragă un gardian** cu un apel radio fals (20).

Două moduri, cu același cod de Operator:

| Mod | Cum pornește | Detalii |
|---|---|---|
| **Local, ecran împărțit** | Meniu → Co-op → Local | Infiltratorul folosește jumătatea stângă (tastatură + mouse), consola Operatorului e pe jumătatea dreaptă (gamepad sau numpad). HUD-ul, dialogurile și minijocurile de hacking ale Infiltratorului rămân în jumătatea lui (micșorate cât să încapă), deci Operatorul poate lucra și în timpul unei spargeri. Pauza, setările și terminalul personal se deschid întregi, deasupra consolei; cât timp sunt deschise, timpul e oprit și Operatorul nu poate acționa. |
| **LAN** | PC 1: Co-op → Găzduiește în LAN · PC 2: scrie IP-ul gazdei → Alătură-te | Gazda joacă și e autoritară (port 7777). Clientul rulează doar consola Operatorului; harta, pozițiile și comenzile circulă prin Netcode for GameObjects. |

| ![Meniul Co-op](screenshots/37-meniu-coop.png) | ![Ecran împărțit](screenshots/38-coop-ecran-impartit.png) |
|---|---|
| ![Pauza în co-op](screenshots/51-coop-pauza.png) | ![Hacking în co-op](screenshots/52-coop-hacking.png) |

![Consola Operatorului în LAN](screenshots/39-coop-lan-operator.png)

Tehnic: țintele implementează `IOperatorTarget` (Core) și se înscriu în `OperatorRegistry`. Împărțirea ecranului:
`SplitViewport` pune camera de joc pe jumătatea stângă, `SplitScreenRegion` (UI) mută HUD-ul, caseta de dialog și
minijocul de hacking în aceeași jumătate, iar în `UIRoot` consola e desenată imediat peste HUD și sub toate meniurile. `CoopSession` trimite
~10 snapshot-uri pe secundă prin `IOperatorLink` (`LocalOperatorLink` în același proces, `NetworkOperatorLink` prin
mesaje numite Netcode, cu payload binar `OperatorWire`) și aplică comenzile în bugetul `OperatorModel`.

## 8. Grafică, animație, sunet

- **URP 2D**: lumini Global, Point, Spot și Freeform, umbre (`ShadowCaster2D`), 45 de normal maps generate, neon pâlpâitor,
  Bloom + Color Adjustments + Vignette cu câte un profil per nivel, skybox real randat în spatele scenei 2D.
- **Shader Graph** (5 grafuri generate din noduri reale):
  - `SG_Hologram`: scanline-uri și pâlpâire;
  - `SG_SpriteDissolve`: dizolvare cu margine HDR, folosită la teleport și la terminale;
  - `SG_NeonPulse`: neon emisiv care pulsează;
  - `SG_GrassWind`: vânt și îndoire în jurul jucătorului, în stadiul de vertex;
  - `SG_WaterDistortion`: refracție, citește `_CameraSortingLayerTexture` prin UV-uri deformate de zgomot.
- **Animație**:
  - Animator Controllers cu blend trees pentru jucător, gardieni, drone, camere, uși și lifturi;
  - Animation Events pentru pași și cadrele de lovire;
  - **copaci cu oase 2D Animation** (`SpriteSkin`, 4 oase și un mesh cu greutăți, generate prin provider-ii Sprite Editor);
  - tranziții UI animate.
- **Particule**: scântei, explozie EMP, ploaie, abur, flux de date, praf la aterizare, stropi, moarte, teleportare.
  VFX-urile și proiectilele vin dintr-un object pool.
- **Cutscene-uri Timeline**: intro și final, cu track-uri Animation (păpușa hackerului), Cinemachine (cadre cu blend),
  Activation (titluri, subtitrări) și Signal (shake, alarmă, VFX). Se pot sări cu Enter sau Esc.
- **Sunet**: AudioMixer cu grupurile Master / Music / SFX / UI / Ambience, snapshot-urile Normal / Underwater / Alarm,
  muzică adaptivă (stealth ↔ alertă), pași diferiți pe fiecare suprafață și sunete de interfață. Volumele se reglează
  din setări.

Grafica e pixel art pictat din cod (`Editor/Generation/Art`): personajele sunt desenate dintr-un schelet cu IK, fiecare
nivel are biomul lui (tile-uri, decor, lămpi, lumină ambientală), iar fiecare sprite are hartă de normale pentru luminile
2D. Sunetele sunt sintetizate (`ProceduralAudio`). Pachetele externe opționale și licențele lor sunt în
[ASSETS.md](../ASSETS.md).

## 9. Arhitectura tehnică

- **13 assembly definitions** fără cicluri: Core (EventBus, ServiceLocator, FSM, salvare, contracte, modelele de co-op),
  Input, Systems (inventar, urmărire, portofel, abilități, misiuni, sesiune), Audio, VFX, Player, AI, Gameplay, Hacking,
  UI, Cinematics, Net, Editor. Detalii în [ARCHITECTURE.md](../ARCHITECTURE.md).
- **Stare de gameplay în clase C# simple** (`Inventory`, `TraceMeter`, `QuestLog`, `SkillTree`, `Wallet`,
  `OperatorModel`, modelele de hacking), cu vederi MonoBehaviour, așa că se pot testa unitar și se pot sincroniza în rețea.
- **Comunicare prin `EventBus<T>`** (evenimente `readonly struct`) și `ServiceLocator`; codul de gameplay nu folosește `Find*`.
- **Conținut generat din cod**: toate scenele, prefab-urile, materialele, Shader Graph-urile, animatorii, mixerul,
  timeline-urile și grafica pixel art sunt create de scripturi de Editor (`SceneBuilder.BuildAll`), rulate în batchmode.
  Proiectul se reconstruiește identic pe orice PC, iar nimic nu e editat de mână în YAML-ul Unity.
- **Nivelurile** sunt compuse din segmentele `LevelLayout`. `Finish()` dimensionează limitele camerei și grila A* după ce
  s-a construit nivelul. Fiecare segment declară și o estimare de timp (§11).

## 10. Maparea pe barem

Raportul automat `RubricValidator` (meniul **Root Access → Validate Rubric** sau scriptul din §13) verifică dovezile
pentru fiecare punct. **Toate cele 12 puncte trec, la fel și ambele bonusuri.** Detaliile complete (scripturi, prefab-uri,
demonstrații de 30 de secunde) sunt în [RUBRIC.md](../RUBRIC.md).

| # | Punct | Unde se vede | Pe scurt |
|---|---|---|---|
| 1 | Mișcare / săritură | Nivelul 1, `l1_movement` | controller complet: coyote, buffer, dublu salt, dash, wall-jump, înot |
| 2 | Materiale / texturi | showcase camera 2 | materiale pe suprafețe, normal maps, 5 Shader Graph-uri |
| 3 | Mediu: copaci / iarbă | Nivelul 1, parcul | copaci cu oase (SpriteSkin), iarbă cu shader, vânt, parallax |
| 4 | Apă / skybox | Nivelul 4, showcase camera 4 | apă cu arcuri, plutire, înot, refracție, stavilă; skybox de noapte |
| 5 | Lumini / cameră | Hub, toate nivelurile | lumini 2D de toate tipurile, umbre, Cinemachine (confiner, shake, zoom) |
| 6 | Prefab-uri | showcase camera 6 | 60 de prefab-uri, variante (Guard → Heavy/Sniper, Terminal → Door/Camera/Data), pool |
| 7 | Particule / teleportare | Nivelul 1, `l1_nodes` | 11 sisteme de particule, teleportare prin noduri cu dizolvare |
| 8 | Meniu | meniul principal | meniu, limbă română/engleză, setări cu rebind, pauză, game over, nivel complet, loading, co-op |
| 9 | Sunet | showcase camera 9 | mixer, snapshot-uri, muzică adaptivă, pași pe suprafețe |
| 10 | Animații / Animator | showcase camera 10 | Animator Controllers, blend trees, Animation Events |
| 11 | Coliziuni / triggere | Nivelul 1, `l1_security` | matrice de coliziuni, triggere (gropi, ascunzători, alarme, apă…), raycast-uri |
| 12 | Scripturi | Nivelul 1, `l1_drone` | arhitectură pe asmdef, EventBus, A* propriu, AI cu auz, 152 de teste |
| B1 | Cinematice | Joc nou (intro), finalul | 2 cutscene-uri Timeline + Cinemachine, se pot sări |
| B2 | Multiplayer | Meniu → Co-op | co-op asimetric local (ecran împărțit) și LAN (Netcode) |

În joc, tasta **F1** deschide panoul de barem: butonul **Mergi** duce direct la locul unde se vede fiecare punct. Scena
**Prezentare barem** are câte o cameră pentru fiecare punct (capturile `barem-camera-01..14`).

![Panoul de barem](screenshots/17-panou-barem-f1.png)

## 11. Durata de joc

Estimarea pentru o primă trecere se calculează automat la fiecare build de conținut (`Logs/PlaytimeEstimate.md`): se
însumează timpii pe segment (mers, așteptarea patrulelor și a laserelor, câte o încercare pe minijoc) și se înmulțește
cu ×1,25 pentru morți și reîncercări.

| Parte | Estimare (min) |
|---|---|
| Nivelul 1: Acoperișuri și parc | 8,1 |
| Nivelul 2: Turnul de birouri | 9,9 |
| Nivelul 3: Ferma de servere | 9,8 |
| Nivelul 4: Canalizarea | 9,3 |
| Nivelul 5: Sediul corporației | 11,6 |
| Nivelul 6: Antena Halden | 11,4 |
| Ascunzătoarea (6 vizite) | 4,0 |
| Cutscene-uri și dialoguri | 2,1 |
| **Total** | **≈ 66** |

Căutarea celor 18 jurnale de date nu intră în estimare: e timp în plus pentru cine explorează.

Ținta din cerințe e de cel puțin 30 de minute. Timpul real al fiecărui nivel apare pe ecranul „Misiune îndeplinită” și
rămâne în salvare, așa că o trecere cronometrată confirmă estimarea.

## 12. Testare și calitate

- **136 de teste EditMode**:
  - A*, inventar, urmărire, portofel, magazin, abilități;
  - misiuni (inclusiv lanțul principal), salvare/încărcare cu migrări și timpii pe nivel;
  - minijocurile de hacking, regula de auz, modelul și codec-ul Operatorului, EventBus, ServiceLocator, FSM;
  - arhiva de jurnale (găsire o singură dată, salvare, salvări vechi fără jurnale, contractul care numără retroactiv);
  - transmisia de pe antenă (progres doar lângă emițător, pauză fără resetare, valurile de drone);
  - limba: alegerea textului după limbă, salvarea ei în setări și faptul că fiecare din cele peste 400 de texte are o
    variantă engleză reală (fără diacritice românești, cu aceleași `{0}`);
  - lista de obiective din HUD (pasul curent, pașii bifați, contorul, bonusul ratat la alarmă).
- **57 de teste PlayMode**:
  - fiecare scenă pornește fără erori, cu jucătorul pe podea;
  - fluxul complet de acceptare: meniu → intro → Hub → Nivelul 1 → hack → ușă → teleport → dronă → pauză → volum → meniu → showcase;
  - toate cele trei minijocuri prin overlay-ul real, terminalul personal și magazinul;
  - ieșirile nivelurilor 1–6 cu deblocare, tab-ul Călătorie;
  - gardianul care aude, patrulează și răspunde la alarmă;
  - stavila care inundă puțul;
  - nivelul 6: nacela care te duce, ventilatorul spart care te ridică peste zid, grilajul care cade și revine,
    transmisia care cheamă dronele și deschide ușa;
  - câte 3 jurnale distincte în fiecare nivel; un jurnal atins se înregistrează, apare în tab și nu mai apare la revenire;
  - cutscene-urile (track-uri și skip), copacii cu oase (deformarea mesh-ului);
  - co-op-ul local (ușă, cameră, gardian, ecran împărțit) și gazda LAN;
  - limba: butonul din meniu și lista din Setări schimbă pe loc toate textele; un nivel pornit în engleză are indiciile,
    misiunea și itemele în engleză;
  - ecranul împărțit: dialogul și hacking-ul rămân în jumătatea Infiltratorului, meniurile se desenează deasupra consolei;
    HUD-ul listează toate obiectivele, bifează pasul terminat și arată drumul spre terminalul de călătorie;
  - interacțiunea „ca în joc”: stând lângă un terminal sau un nod, jucătorul îl selectează și vede promptul „[E] …”;
    grenada EMP dezactivează o cameră de securitate;
  - input real de la tastatură (o tastatură virtuală în Input System): Ctrl + D trece ghemuit prin tubul de
    ventilație, iar o ladă nu poate fi împinsă.

  Framework-ul de test pică orice test care produce o eroare în log.
- **Scripturi de verificare**:
  - `smoke-player.ps1` (exe-ul pe fiecare scenă, cu capturi și scanarea log-ului);
  - `capture.ps1` (toate capturile din această documentație);
  - `coop-lan-smoke.ps1` (două exe-uri, gazdă + client pe 127.0.0.1, verifică ușa deschisă de la distanță);
  - `RubricValidator` (dovezile pentru barem, inclusiv ultima rulare de teste și durata estimată).

## 13. Build și livrare

Comenzi PowerShell din rădăcina repo-ului (proiectul trebuie să fie închis în Unity Editor):

```powershell
./scripts/build.ps1 -RebuildContent      # regenerează conținutul și face RootAccess.exe
./scripts/test.ps1                       # EditMode + PlayMode (XML în RootAccess/Logs/TestResults)
./scripts/unity-batch.ps1 -Step rubric -ExecuteMethod RootAccess.EditorTools.RubricValidator.RunBatch
./scripts/capture.ps1                    # capturile din Documentatie/screenshots
./scripts/coop-lan-smoke.ps1             # test LAN cu două instanțe
./scripts/package-for-drive.ps1 -Build   # dist/RootAccess_Project.zip + dist/RootAccess_Windows.zip
```

Pentru Google Drive se urcă cele două arhive din `dist/`:

- `RootAccess_Project.zip`: tot proiectul, fără folderele pe care Unity le regenerează (`Library`, `Temp`, `Logs`,
  `Builds`). Se deschide direct în Unity 6000.3.29f1.
- `RootAccess_Windows.zip`: jocul gata de rulat (dezarhivezi și pornești `RootAccess.exe`, fără instalare), cu
  `CITESTE-MA.txt` (cerințe, controale, unde stă salvarea).

## 14. Limitări și pași rămași

- **Grafica e generată din cod.** Pachetele de artă externe rămân opționale: se importă în `Assets/ThirdParty` și se
  leagă în generatoare (vezi ASSETS.md).
- **Durata de joc e o estimare** (~66 de minute). O trecere completă cronometrată o confirmă; timpii se văd în joc.
- **Co-op-ul LAN** e testat automat pe același PC (127.0.0.1). Pe două PC-uri, firewall-ul Windows trebuie să permită
  `RootAccess.exe` (portul 7777) la prima pornire a gazdei. Nu există join prin internet (Relay).
- **Echilibrarea** (dificultatea terminalelor, costurile Operatorului, numărul de gardieni) poate fi ajustată după
  playtest; valorile stau în generatoare și în asset-urile de configurare (`GuardConfig`, `PlayerMovementConfig`).
  Cele mai grele locuri la o parcurgere completă: în nivelul 6, dronele din arenă te urmăresc până la nacele (EMP-ul
  ajută); sălile cu turele din nivelurile 3 și 6 cer acoperire după lăzi sau un EMP.

## 15. Anexă: capturi de ecran

Toate capturile sunt în `Documentatie/screenshots` (1920×1080) și se regenerează cu `./scripts/capture.ps1`;
`39-coop-lan-operator.png` vine din `./scripts/coop-lan-smoke.ps1` (1280×720). Capturile sunt făcute cu versiunea 1.5.

### Meniuri și ecrane de sistem

| ![Meniul principal](screenshots/01-meniu-principal.png)<br>Meniul principal | ![Setările (volum, grafică, limbă, rebind)](screenshots/02-setari.png)<br>Setările (volum, grafică, limbă, rebind) |
|---|---|
| ![Pauza](screenshots/16-pauza.png)<br>Pauza | ![Game over](screenshots/18-game-over.png)<br>Game over |
| ![Panoul de barem (F1)](screenshots/17-panou-barem-f1.png)<br>Panoul de barem (F1) | ![Creditele](screenshots/19-credite.png)<br>Creditele |

### Ascunzătoarea și terminalul personal

| ![Ascunzătoarea (Hub)](screenshots/03-hub.png)<br>Ascunzătoarea (Hub) | ![Terminal: inventar](screenshots/04-terminal-inventar.png)<br>Terminal: inventar |
|---|---|
| ![Terminal: abilități](screenshots/05-terminal-abilitati.png)<br>Terminal: abilități | ![Terminal: magazin](screenshots/06-terminal-magazin.png)<br>Terminal: magazin |
| ![Terminal: contracte](screenshots/07-terminal-contracte.png)<br>Terminal: contracte | ![Terminal: misiuni](screenshots/08-terminal-misiuni.png)<br>Terminal: misiuni |
| ![Terminal: călătorie](screenshots/22-terminal-calatorie.png)<br>Terminal: călătorie | ![Terminal: jurnale de date](screenshots/40-terminal-jurnale.png)<br>Terminal: jurnale de date |

### Hacking

| ![Pattern Memory (uși)](screenshots/11-hacking-pattern-memory.png)<br>Pattern Memory (uși) | ![Port Scan (camere)](screenshots/12-hacking-port-scan.png)<br>Port Scan (camere) |
|---|---|
| ![Wire Connect (terminale de date)](screenshots/13-hacking-wire-connect.png)<br>Wire Connect (terminale de date) |   |

### Nivelul 1: Acoperișuri și parc

| ![Startul](screenshots/20-nivel1-start.png)<br>Startul | ![Acoperișurile cu gropi](screenshots/21-nivel1-acoperisuri.png)<br>Acoperișurile cu gropi |
|---|---|
| ![Parcul](screenshots/09-nivel1-parc.png)<br>Parcul | ![Blocul de securitate](screenshots/10-nivel1-securitate.png)<br>Blocul de securitate |
| ![Tubul de ventilație](screenshots/41-nivel1-ventilatie.png)<br>Tubul de ventilație | ![Nodurile de rețea](screenshots/14-nivel1-noduri.png)<br>Nodurile de rețea |
| ![Arena cu drone](screenshots/15-nivel1-drona.png)<br>Arena cu drone |   |

### Nivelul 2: Turnul de birouri

| ![Holul](screenshots/23-nivel2-hol.png)<br>Holul | ![Poarta cu cameră](screenshots/24-nivel2-securitate.png)<br>Poarta cu cameră |
|---|---|
| ![Liftul de serviciu](screenshots/25-nivel2-lift.png)<br>Liftul de serviciu | ![Etajul 2](screenshots/26-nivel2-etaj.png)<br>Etajul 2 |
| ![Seiful de date](screenshots/27-nivel2-seif.png)<br>Seiful de date |   |

### Nivelurile 3–5

| ![Nivelul 3: ferma de servere](screenshots/28-nivel3-servere.png)<br>Nivelul 3: ferma de servere | ![Nivelul 3: turnurile cu noduri](screenshots/29-nivel3-noduri.png)<br>Nivelul 3: turnurile cu noduri |
|---|---|
| ![Nivelul 4: bazinul cu apă](screenshots/30-nivel4-apa.png)<br>Nivelul 4: bazinul cu apă | ![Nivelul 4: puțul cu stavilă](screenshots/31-nivel4-stavila.png)<br>Nivelul 4: puțul cu stavilă |
| ![Nivelul 5: sediul corporației](screenshots/32-nivel5-sediu.png)<br>Nivelul 5: sediul corporației | ![Nivelul 5: liftul](screenshots/33-nivel5-lift.png)<br>Nivelul 5: liftul |

### Nivelul 6: Antena Halden

| ![Antena](screenshots/42-nivel6-antena.png)<br>Antena | ![Nacela](screenshots/43-nivel6-nacela.png)<br>Nacela |
|---|---|
| ![Ventilatorul (curent de aer)](screenshots/44-nivel6-ventilator.png)<br>Ventilatorul (curent de aer) | ![Grilajele care cad](screenshots/45-nivel6-grilaje.png)<br>Grilajele care cad |
| ![Transmisia de la emițător](screenshots/46-nivel6-transmisie.png)<br>Transmisia de la emițător |   |

### Cutscene-uri

| ![Intro: titlul](screenshots/34-cutscene-intro-titlu.png)<br>Intro: titlul | ![Intro](screenshots/35-cutscene-intro.png)<br>Intro |
|---|---|
| ![Finalul](screenshots/36-cutscene-final.png)<br>Finalul |   |

### Co-op asimetric

| ![Meniul co-op](screenshots/37-meniu-coop.png)<br>Meniul co-op | ![Ecran împărțit: Infiltrator și Operator](screenshots/38-coop-ecran-impartit.png)<br>Ecran împărțit: Infiltrator și Operator |
|---|---|
| ![LAN: consola Operatorului](screenshots/39-coop-lan-operator.png)<br>LAN: consola Operatorului | ![Ecran împărțit: pauza](screenshots/51-coop-pauza.png)<br>Ecran împărțit: pauza |
| ![Ecran împărțit: hacking](screenshots/52-coop-hacking.png)<br>Ecran împărțit: hacking |   |

### Versiunea în engleză

| ![Main menu](screenshots/47-en-meniu-principal.png)<br>Main menu | ![Settings](screenshots/48-en-setari.png)<br>Settings |
|---|---|
| ![Level 1](screenshots/49-en-nivel1.png)<br>Level 1 | ![Terminal: missions](screenshots/50-en-terminal-misiuni.png)<br>Terminal: missions |

### Prezentare barem (scena RubricShowcase, câte o cameră pe punct)

| ![1. Mișcare și săritură](screenshots/barem-camera-01.png)<br>1. Mișcare și săritură | ![2. Materiale și texturi](screenshots/barem-camera-02.png)<br>2. Materiale și texturi |
|---|---|
| ![3. Copaci și iarbă](screenshots/barem-camera-03.png)<br>3. Copaci și iarbă | ![4. Apă și skybox](screenshots/barem-camera-04.png)<br>4. Apă și skybox |
| ![5. Lumini și cameră](screenshots/barem-camera-05.png)<br>5. Lumini și cameră | ![6. Prefab-uri](screenshots/barem-camera-06.png)<br>6. Prefab-uri |
| ![7. Particule și teleportare](screenshots/barem-camera-07.png)<br>7. Particule și teleportare | ![8. Meniu](screenshots/barem-camera-08.png)<br>8. Meniu |
| ![9. Sunet](screenshots/barem-camera-09.png)<br>9. Sunet | ![10. Animații și Animator](screenshots/barem-camera-10.png)<br>10. Animații și Animator |
| ![11. Coliziuni și triggere](screenshots/barem-camera-11.png)<br>11. Coliziuni și triggere | ![12. Scripturi](screenshots/barem-camera-12.png)<br>12. Scripturi |
| ![Bonus: cinematice](screenshots/barem-camera-13.png)<br>Bonus: cinematice | ![Bonus: multiplayer co-op](screenshots/barem-camera-14.png)<br>Bonus: multiplayer co-op |
