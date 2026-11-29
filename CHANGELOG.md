# Changelog

**[English](#english) · [Magyar](#magyar)**

Format: [Keep a Changelog](https://keepachangelog.com/). Versions follow the plugin assembly version.

---

## English

### [2.1.1] – 2026-11-29
#### Fixed
- The page header (logo and live tiles) collapsed into a thin strip: the bars on the Statistics page reused its CSS class name.

### [2.1.0] – 2026-11-28
#### Added
- *History* page: every finished playback, grouped by day (today, yesterday, then dates): title, user, client, address, playback mode, what changed (e.g. `4K HEVC → 1080p H.264`, `MKV → MP4`), hardware acceleration, reasons, start–end time, watched time, watched to the end, data sent. Filters: 7 / 30 / 90 days or all, user, client, mode, title search.
- *Statistics* page for 7 / 30 / 90 days or everything: playbacks, watched time, transcode share, data sent; playback modes; playbacks per day (per week for long periods); why playback is not direct, with a tip for the most common reason; clients and users with their mode split; time of day.
- Settings: record playback history (on by default), how long to keep it (days, default 90; 0 keeps everything), delete the history (click twice).
- Server: a background service follows the playback events and writes one line per finished playback to `data/streamjelly/history.jsonl`; very short starts are skipped, playbacks without reports for 10 minutes are closed; old records are dropped by the retention setting.
- API: `GET /StreamJelly/History?days=` and `DELETE /StreamJelly/History` (admin only).

### [2.0.0] – 2026-11-28
#### Added
- Navigation in the SeeJelly style: *Live* and *Settings* pages, pill-shaped tabs.
- Landscape playback cards with the backdrop of what is playing, the playback mode, a pause tag and the progress; a jellyfish greets you when nothing is playing.
- Detail page for a playback (instead of a card that expands in place): large header with backdrop and poster, *Back* button, Esc to return; when the playback ends while it is open, the page says so.
- *Performance* section with charts of the last minutes of a transcode: bandwidth to the client, encoding speed (with the 1× line), transcoded ahead, ffmpeg CPU and memory.
- Server load in the page header: CPU usage with a small chart, memory used / total.
- *Tips* section: advice for each transcode reason (container, video / audio codec, picture-based subtitles, bitrate limit, HDR, profile / level, audio channels) and for slow or CPU-only transcoding.
- Settings as their own page, every option with a short explanation.
- API: `serverLoad` (CPU, memory, load average, cores) in the response, `cpuPercent` and `memoryBytes` per transcoding job; read from Linux `/proc`, null elsewhere.

#### Changed
- New stylesheet written from scratch on the SeeJelly design line.
- The summary on top of *Streams* no longer repeats the live numbers; they are in the *Performance* charts.

### [1.9.0] – 2026-11-21
#### Changed
- *Streams* section reworked:
  - a one-sentence summary on top says what happens, e.g. *Every stream goes through unchanged, only the container changes: MKV → MP4.* or *The server re-encodes the video, audio and subtitle.*, coloured by the playback mode;
  - the live numbers of the ffmpeg job (bandwidth to the client, encoding speed, transcoded ahead, downloaded, hardware acceleration) and the transcode reasons sit in that summary;
  - one tile per stream with a type icon (video, audio, subtitle), the decision as a coloured tag and a coloured edge, the format in large type and the properties as small tags;
  - nothing is repeated: a stream that goes through unchanged is shown once, not as *X → X*; the client side is only listed when it differs.
- Header of the expanded view: only the approximate preview picture (when there is one, its time in the tooltip); the live numbers, the container and bitrate (already in the stream tiles) and the mode description under the badge are gone from the header.

### [1.8.1] – 2026-11-21
#### Fixed
- The 1.8.0 package was built from an outdated dashboard page, so the new look described under 1.8.0 was missing (only the live numbers in the header made it in). 1.8.1 contains the complete 1.8.0 changes.

### [1.8.0] – 2026-11-21
#### Changed
- New look, borrowed from SeeJelly: glass panels with soft blur and rounded corners on a slowly drifting violet / cyan glow, the StreamJelly jellyfish and a gradient wordmark in the page header, totals as glass tiles, pill-shaped buttons and tabs (the selected tab is white), switches instead of checkboxes in the settings, cyan accent, gradient progress bars.
- Collapsed cards lift and get a light sheen when hovered or focused.
- *All streams*: rounded rows, the ones in use framed in cyan with a filled *in use* tag.
- The live numbers and the approximate preview are in the header of the expanded view (this part of 1.7.1 was missing from the released page).
- Motion is off when the system asks for reduced motion.

### [1.7.2] – 2026-11-10
#### Fixed
- Hotfix release: the 1.7.1 release package on GitHub was broken. 1.7.2 contains the same changes as 1.7.1; the 1.7.1 entry was removed from the plugin repository (`manifest.json`).

### [1.7.1] – 2026-11-10
#### Changed
- Tidier detailed view of a playback:
  - header: playback mode and *Collapse* side by side;
  - the live numbers and the approximate preview moved into the header, in a compact box next to the title;
  - sections one under the other instead of columns: *Streams*, then the details;
  - *Streams*: one row per stream, left-aligned: source → what the client receives, the server's decision, then the source and client details on their own lines; the client report and the transcode reasons below;
  - details as tabs at the bottom (source file, output, ffmpeg, all streams, ffmpeg command), all closed by default.
- *All streams*: the streams of the file grouped by type (video, audio, subtitle), one under the other, instead of one table; the ones in use come first, framed and marked *in use*, the others dimmed; language and title next to the format, properties on a second line.

### [1.7.0] – 2026-11-07
#### Added
- Approximate preview of the playback position in the expanded view: the trickplay thumbnail (the picture Jellyfin shows when seeking) closest to the position the client last reported, with its time. Off by default; turn it on with *Show approximate preview* in the settings.
- Needs trickplay images for the video (library setting *Enable trickplay image extraction*); without them the view says there is no preview.
- API: `showPreview` in the response, `preview` per session (trickplay resolution, tile sheet index, column and row).

#### Fixed
- The error text of a session that could not be inspected was partly Hungarian in the API.

### [1.6.0] – 2026-11-05
#### Added
- English user interface. The dashboard page follows the Jellyfin display language: Hungarian for Hungarian, English for every other language. All labels, states, transcode reasons, messages and number formats (decimal separator, time) are translated.

#### Changed
- Plugin description (`meta.json`, plugin list) is now in English.
- API: the descriptive texts of the per-stream decisions (`to`, `note`) are now in English; the API is language independent.
- `build.sh` comments in English.
- `meta.json`: `autoUpdate` is now `true`, so Jellyfin's *Update Plugins* task installs new versions from the repository.

### [1.5.0] – 2026-11-05
#### Changed
- Plugin renamed from *Stream Inspector* to **StreamJelly** (display name, namespace, assembly, project file, dashboard page).
- API route is now `GET /StreamJelly/Sessions`.
- Build output folder: `dist/StreamJelly_<version>`.

#### Added
- Logo and icons (`assets/`); plugin card image in the dashboard's plugin list (`thumb.png`, via `imagePath` in `meta.json`). The card image keeps its content in the centre, so it is not cut off at any card width.

#### Added (distribution)
- Jellyfin plugin repository (`manifest.json`): install and update StreamJelly from the Dashboard's catalog.
- `release.sh`: builds the release zip and release notes and adds the version to `manifest.json`; the GitHub Release is created by hand.

#### Notes
- Plugin GUID unchanged. The settings file name follows the assembly name, so settings reset to defaults after upgrading. Remove the old `StreamInspector_*` folder from the plugins directory.

### [1.4.0] – 2026-11-05
#### Added
- Playback mode badge (Direct play / Remux / Transcode) on the collapsed cards.

### [1.3.0] – 2026-11-05
#### Added
- Client report line in the expanded view: the audio and subtitle track the client last reported, and how long ago. Highlighted when older than 30 seconds.
- API: `lastReportUtc`, `hasProgressReport` per session, `deliveryMethod` per stream.

#### Fixed
- When a session has several ffmpeg jobs (e.g. after a track switch), the newest one is shown.

### [1.2.0] – 2026-11-05
#### Added
- Active playbacks shown as compact cards (cover, title, user, client, progress); click or press Enter to expand to the detailed view, *Összecsukás* to collapse.
- Expanded cards and opened details stay open across refreshes.

### [1.1.0] – 2026-11-05
#### Changed
- Redesigned dashboard page: backdrop header with poster, Source → Server → Client lanes per stream with colour-coded decisions, live numbers row, transcode reasons as tags, collapsible details, ffmpeg command with copy button, settings behind a button, totals in the header, mobile layout.

#### Added
- API: `backdropItemId`, `posterItemId`, `itemId` per session.
- Live bandwidth to the client, encoding speed (×), transcode buffer ahead of playback.

### [1.0.0] – 2026-11-05
#### Added
- First version for Jellyfin 12.4 (.NET 10).
- Admin dashboard page listing every active playback: source media and streams, output parameters, per-stream decisions, transcode reasons, ffmpeg job details and command line.
- `GET /StreamInspector/Sessions` JSON endpoint (admin only).
- ffmpeg jobs read from `TranscodeManager` via reflection, with graceful fallback.
- Settings: refresh interval, show paths, show ffmpeg command.
- Docker build script and plugin manifest.

---

## Magyar

### [2.1.1] – 2026-11-29
#### Javítva
- Az oldal fejléce (logó és élő csempék) vékony csíkká zsugorodott: a Statisztika oldal sávjai ugyanazt a CSS osztálynevet használták.

### [2.1.0] – 2026-11-28
#### Új
- *Előzmények* oldal: minden befejezett lejátszás napok szerint (ma, tegnap, majd dátum): cím, felhasználó, kliens, cím (IP), lejátszási mód, mi változott (pl. `4K HEVC → 1080p H.264`, `MKV → MP4`), hardveres gyorsítás, okok, kezdés–befejezés, nézett idő, végignézve, kiküldött adat. Szűrők: 7 / 30 / 90 nap vagy mind, felhasználó, kliens, mód, keresés címre.
- *Statisztika* oldal 7 / 30 / 90 napra vagy mindenre: lejátszások, nézett idő, átkódolási arány, kiküldött adat; lejátszási módok; lejátszások naponta (hosszú időszaknál hetente); miért nem közvetlen a lejátszás, a leggyakoribb okra tippel; kliensek és felhasználók a módok megoszlásával; napszakok.
- Beállítások: lejátszási előzmények rögzítése (alapból bekapcsolva), megőrzési idő (napokban, alapból 90; 0 = mindent megtart), előzmények törlése (két kattintással).
- Szerver: egy háttérszolgáltatás követi a lejátszási eseményeket, és minden befejezett lejátszásról egy sort ír a `data/streamjelly/history.jsonl` fájlba; a nagyon rövid indításokat kihagyja, a 10 percig jelentés nélküli lejátszásokat lezárja; a régi bejegyzéseket a megőrzési idő szerint törli.
- API: `GET /StreamJelly/History?days=` és `DELETE /StreamJelly/History` (csak rendszergazdának).

### [2.0.0] – 2026-11-28
#### Új
- Navigáció a SeeJelly stílusában: *Élő* és *Beállítások* oldal, kapszula alakú fülek.
- Fekvő lejátszás-kártyák a lejátszott tartalom háttérképével, a lejátszási móddal, szünet címkével és a haladással; ha semmi nem megy, a medúza köszönt.
- Saját lap minden lejátszásnak (a helyben kinyíló kártya helyett): nagy fejléc háttérképpel és poszterrel, *Vissza* gomb, Esc-re visszalép; ha a lejátszás közben véget ér, a lap ezt kiírja.
- *Teljesítmény* szekció grafikonokkal egy átkódolás elmúlt perceiről: sávszélesség a kliens felé, kódolási sebesség (az 1× vonallal), előre átkódolt rész, ffmpeg CPU és memória.
- Szerverterhelés a fejlécben: CPU-használat kis grafikonnal, memória (foglalt / összes).
- *Tippek* szekció: tanács minden átkódolási okra (konténer, videó- / hangkodek, képalapú felirat, bitráta-korlát, HDR, profil / level, hangcsatornák) és a lassú vagy processzoron futó átkódolásra.
- A beállítások saját oldalon, minden opció rövid magyarázattal.
- API: `serverLoad` (CPU, memória, load average, magok) a válaszban, `cpuPercent` és `memoryBytes` átkódolási folyamatonként; a Linux `/proc`-ból, máshol null.

#### Változott
- Az alapoktól újraírt stíluslap a SeeJelly design vonalán.
- A *Stream-ek* tetején lévő összefoglaló már nem ismétli az élő számokat; ezek a *Teljesítmény* grafikonjain vannak.

### [1.9.0] – 2026-11-21
#### Változott
- Átdolgozott *Stream-ek* szekció:
  - felül egy mondatos összefoglaló mondja meg, mi történik, pl. *Minden stream változatlanul megy, csak a konténer változik: MKV → MP4.* vagy *A szerver újrakódolja: videó, hang és felirat.*, a lejátszási mód színével;
  - az összefoglalóban vannak az ffmpeg folyamat élő számai (sávszélesség a kliens felé, kódolási sebesség, előre átkódolt rész, letöltött adat, hardveres gyorsítás) és az átkódolás okai;
  - stream-enként egy csempe típusikonnal (videó, hang, felirat), a döntés színes címkéje és színes széle, a formátum nagy betűvel, a jellemzők kis címkékként;
  - nincs ismétlés: a változatlanul átmenő stream egyszer szerepel, nem *X → X* formában; a kliens oldala csak akkor látszik, ha eltér.
- A kibontott nézet fejlécében csak a megközelítő előnézet képe van (ha van, az időpontja buboréksúgóban); az élő számok, a konténer és a bitráta (ezek a stream-csempéken már szerepelnek), valamint a jelvény alatti módleírás kikerült a fejlécből.

### [1.8.1] – 2026-11-21
#### Javítva
- Az 1.8.0 csomag egy régebbi vezérlőpult-oldalból készült, ezért az 1.8.0-nál leírt új megjelenés hiányzott belőle (csak az élő adatok fejlécbe költözése került bele). Az 1.8.1 a teljes 1.8.0-s változást tartalmazza.

### [1.8.0] – 2026-11-21
#### Változott
- Új megjelenés a SeeJelly mintájára: üvegszerű, enyhén elmosott, lekerekített panelek lassan mozgó lila / cián derengésen, a StreamJelly medúza és színátmenetes felirat a fejlécben, az összesítők üveg csempéken, kapszula alakú gombok és fülek (a kiválasztott fül fehér), kapcsolók jelölőnégyzetek helyett a beállításokban, cián kiemelőszín, színátmenetes haladásjelzők.
- Az összecsukott kártyák rámutatáskor vagy fókuszban kissé megemelkednek és felcsillannak.
- *Összes stream*: lekerekített sorok, a használatban lévők cián kerettel és kitöltött *használatban* címkével.
- Az élő számok és a megközelítő előnézet a kibontott nézet fejlécében vannak (az 1.7.1-ből ez a rész kimaradt a kiadott oldalból).
- Ha a rendszer csökkentett mozgást kér, az animációk kikapcsolnak.

### [1.7.2] – 2026-11-10
#### Javítva
- Hotfix kiadás: az 1.7.1 kiadási csomagja a GitHubon hibás volt. Az 1.7.2 ugyanazokat a változásokat tartalmazza, mint az 1.7.1; az 1.7.1 bejegyzés kikerült a plugin-adattárból (`manifest.json`).

### [1.7.1] – 2026-11-10
#### Változott
- Rendezettebb részletes nézet:
  - fejléc: a lejátszási mód és az *Összecsukás* egymás mellett;
  - az élő számok és a megközelítő előnézet a fejlécbe kerültek, egy kompakt dobozba a cím mellé;
  - oszlopok helyett egymás alatti szekciók: *Stream-ek*, majd a részletek;
  - *Stream-ek*: stream-enként egy sor, balra igazítva: forrás → amit a kliens kap, a szerver döntése, alatta külön sorban a forrás és a kliens részletei; alul a kliens jelentése és az átkódolás okai;
  - a részletek alul füleken (forrásfájl, kimenet, ffmpeg, összes stream, ffmpeg parancs), alapból mind zárva.
- *Összes stream*: a fájl stream-jei típus szerint csoportosítva (videó, hang, felirat), egymás alatt, egyetlen táblázat helyett; a használatban lévők elöl, kerettel és *használatban* jelöléssel, a többi halványítva; a nyelv és a cím a formátum mellett, a jellemzők külön sorban.

### [1.7.0] – 2026-11-07
#### Új
- Megközelítő előnézet a lejátszás helyéről a kibontott nézetben: a kliens által utoljára jelentett pozícióhoz legközelebbi trickplay kép (amit a Jellyfin tekeréskor mutat), az időpontjával. Alapból ki van kapcsolva; a beállításokban a *Megközelítő előnézet mutatása* kapcsolja be.
- A videóhoz trickplay képek kellenek (könyvtárbeállítás: *Trickplay képek kinyerésének engedélyezése*); ezek nélkül a nézet jelzi, hogy nincs előnézet.
- API: `showPreview` a válaszban, munkamenetenként `preview` (trickplay felbontás, tile sheet sorszáma, oszlop és sor).

#### Javítva
- A nem elemezhető munkamenet hibaszövege az API-ban részben magyar volt.

### [1.6.0] – 2026-11-05
#### Új
- Angol nyelvű felület. Az oldal a Jellyfin megjelenítési nyelvét követi: magyar nyelvnél magyarul, minden más nyelvnél angolul jelenik meg. Minden felirat, állapot, átkódolási ok, üzenet és számformátum (tizedesjel, időpont) le van fordítva.

#### Változott
- A plugin leírása (`meta.json`, bővítménylista) angol lett.
- API: a sávonkénti döntések leíró szövegei (`to`, `note`) angolok lettek; az API nyelvfüggetlen.
- A `build.sh` megjegyzései angolul.
- `meta.json`: az `autoUpdate` mostantól `true`, így a Jellyfin *Bővítmények frissítése* ütemezett feladata telepíti az új verziókat az adattárból.

### [1.5.0] – 2026-11-05
#### Változott
- A plugin új neve **StreamJelly** (korábban *Stream Inspector*): megjelenített név, névtér, DLL, projektfájl, vezérlőpult oldal.
- Az API végpont: `GET /StreamJelly/Sessions`.
- Fordítási kimenet: `dist/StreamJelly_<verzió>`.

#### Új
- Logó és ikonok (`assets/`); kép a vezérlőpult bővítménylistájában (`thumb.png`, a `meta.json` `imagePath` mezőjével). A kép tartalma középen van, így semmilyen kártyaszélességnél nem vágódik le.

#### Új (terjesztés)
- Jellyfin plugin-adattár (`manifest.json`): a StreamJelly a Vezérlőpult katalógusából telepíthető és frissíthető.
- `release.sh`: elkészíti a kiadási zip-et és a kiadási megjegyzést, és felveszi a verziót a `manifest.json`-ba; a GitHub Release kézzel készül.

#### Megjegyzés
- A GUID nem változott. A beállításfájl neve a DLL nevét követi, ezért frissítés után a beállítások alapértékre állnak. A régi `StreamInspector_*` mappát töröld a plugins könyvtárból.

### [1.4.0] – 2026-11-05
#### Új
- Lejátszási mód jelvény (Közvetlen lejátszás / Remux / Átkódolás) az összecsukott kártyákon.

### [1.3.0] – 2026-11-05
#### Új
- Kliens jelentés sor a kibontott nézetben: melyik hang- és feliratsávot jelentette utoljára a kliens, és mikor. 30 másodpercnél régebbi jelentésnél kiemelve.
- API: munkamenetenként `lastReportUtc`, `hasProgressReport`, stream-enként `deliveryMethod`.

#### Javítva
- Ha egy munkamenethez több ffmpeg folyamat tartozik (pl. sávváltás után), a legújabb látszik.

### [1.2.0] – 2026-11-05
#### Új
- Az aktív lejátszások kompakt kártyákként jelennek meg (borító, cím, felhasználó, kliens, haladás); kattintásra vagy Enterrel kibonthatók, az *Összecsukás* gombbal bezárhatók.
- A kibontott kártyák és a lenyitott részletek frissítéskor nyitva maradnak.

### [1.1.0] – 2026-11-05
#### Változott
- Újratervezett felület: háttérképes fejléc poszterrel, Forrás → Szerver → Kliens sávok színkódolt döntésekkel, élő számok sora, átkódolási okok címkékként, lenyitható részletek, ffmpeg parancs másolás gombbal, beállítások gomb mögött, összesítő a fejlécben, mobil nézet.

#### Új
- API: munkamenetenként `backdropItemId`, `posterItemId`, `itemId`.
- Élő sávszélesség a kliens felé, kódolási sebesség (×), előre átkódolt rész.

### [1.0.0] – 2026-11-05
#### Új
- Első verzió Jellyfin 12.4-hez (.NET 10).
- Rendszergazdai vezérlőpult oldal minden aktív lejátszással: forrás és stream-ek, kimeneti paraméterek, sávonkénti döntések, átkódolás okai, ffmpeg folyamat adatai és parancssora.
- `GET /StreamInspector/Sessions` JSON végpont (csak rendszergazdának).
- ffmpeg folyamatok olvasása a `TranscodeManager`-ből reflexióval, hiba esetén nélküle is működik.
- Beállítások: frissítési gyakoriság, útvonalak és ffmpeg parancs megjelenítése.
- Docker fordító szkript és plugin manifest.
