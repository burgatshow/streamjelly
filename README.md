<p align="center"><img src="assets/icon-512.png" width="180" alt="StreamJelly"></p>

<h1 align="center">StreamJelly for Jellyfin</h1>

**[English](#english) · [Magyar](#magyar)**

![Active playback cards](docs/cards.png)

---

## English

StreamJelly is a Jellyfin server plugin that shows, for every active playback, **what the server actually sends to the client**: which source streams are used, whether each one is played directly, copied (remuxed), transcoded or burned in, and the parameters of the running ffmpeg process.

The page lives in the Jellyfin dashboard (left menu → *StreamJelly*), is visible to administrators only, and refreshes itself every few seconds. The interface follows the Jellyfin display language: Hungarian for Hungarian, English for everything else.

### Features

- **Live page** – one landscape card per playback with the backdrop of what is playing: title, user, client, playback mode and progress. Click a card to open its detail page.
- **Server load** – CPU (with a small chart) and memory of the server machine in the page header, next to the number of playbacks, transcodes and the outgoing transcoded bandwidth.
- **Detail page** – a large header with the backdrop, poster, user and client, the playback mode and the approximate preview (optional).
- **Streams** – a one-sentence summary of what happens (e.g. *only the container changes: MKV → MP4*) with the transcode reasons, then one tile per stream (video, audio, subtitle): source format, the server's decision and what the client receives.
- **Performance** – charts of the last minutes of a transcode: bandwidth to the client, encoding speed (with the 1× line), transcoded ahead, CPU and memory of the ffmpeg process. Values that indicate trouble turn red.
- **Tips** – advice for every transcode reason and for slow or CPU-only transcoding, e.g. how to avoid burning in PGS subtitles.
- **History** – every finished playback, grouped by day: who, what, on which client, how (direct play / remux / transcode, what changed, hardware acceleration, reasons), when, how long and how much data. Filter by period, user, client and mode, search by title.
- **Statistics** – playbacks, watched time, transcode share and data sent for 7 / 30 / 90 days or everything; playback modes, playbacks per day, why playback is not direct (with a tip for the most common reason), clients, users, time of day.
- **Client report** – the audio and subtitle track the client last reported, and when.
- **Details** (tabs: source file, output, ffmpeg, all streams, ffmpeg command) – source file info, every stream of the file grouped by type, ffmpeg encoder settings and the full ffmpeg command line with a copy button.
- **Settings page** – auto refresh and its interval, file paths, ffmpeg command, approximate preview, history recording, how long the history is kept (days; 0 keeps everything), deleting the history.

Server load and the ffmpeg CPU / memory are read from Linux `/proc`, so they show on Linux servers (including Docker); elsewhere they are left out. The history is stored in Jellyfin's data folder as `streamjelly/history.jsonl` (one line per playback).

![Expanded card](docs/expanded.png)

### Playback states

| Mode | Meaning |
|---|---|
| **Direct play** (green) | The client receives the original file untouched. |
| **Remux** (blue) | Streams are repackaged into a new container, nothing is re-encoded. |
| **Transcode** (orange) | At least one stream is re-encoded by the server. |

| Per-stream decision | Meaning |
|---|---|
| **original** | Direct play, the stream is sent as it is in the file. |
| **copy** | Same codec, only the container changes (ffmpeg `copy`). |
| **transcode** | The stream is re-encoded (e.g. HEVC → H.264, E-AC-3 → AAC). |
| **burn-in** | The subtitle is drawn into the picture; this forces a video transcode. |
| **separate** | The subtitle is delivered as its own stream or file and rendered by the client. |

### Requirements

- Jellyfin **12.4** (built against `Jellyfin.Controller` 12.4.0, .NET 10). For another 12.x version change `JellyfinVersion` in the `.csproj` and `targetAbi` in `meta.json`.
- To build: Docker, **or** the .NET 10 SDK. The output DLL is platform independent – building on an Apple Silicon Mac for an x86 NAS is fine.

### Build

With Docker (no SDK needed):

```sh
sh build.sh
```

With the .NET SDK:

```sh
dotnet publish -c Release -o bin/publish
```

`build.sh` puts the result into `dist/StreamJelly_<version>/` (`Jellyfin.Plugin.StreamJelly.dll`, `meta.json`, `thumb.png`). When building by hand, copy only `Jellyfin.Plugin.StreamJelly.dll`, `meta.json` and `assets/thumb.png` – never the other Jellyfin / Microsoft DLLs from `bin/publish`.

### Install

#### From the plugin repository (recommended)

1. Dashboard → Plugins → *Repositories* → **+**
   - Name: `StreamJelly`
   - URL: `https://raw.githubusercontent.com/burgatshow/streamjelly/main/manifest.json`
2. *Catalog* → **StreamJelly** → *Install*.
3. Restart Jellyfin. Updates then show up in the Dashboard like for any other plugin.

#### Manual

Download `streamjelly_<version>.zip` from [Releases](https://github.com/burgatshow/streamjelly/releases), or build it yourself, then:

1. Copy the `StreamJelly_<version>` folder (or the unzipped release) into the Jellyfin plugins directory:
   - official `jellyfin/jellyfin` image: `<config>/plugins/`
   - `linuxserver/jellyfin` image: `<config>/data/plugins/`
2. Remove the folder of the previous version, if any.
3. Restart the Jellyfin container.
4. Dashboard → Plugins: *StreamJelly* should be *Active*. The page appears in the left menu.

### Settings

Under *Beállítások* (Settings) on the page: auto refresh and its interval, whether file system paths, the ffmpeg command and the approximate preview are shown.

### API

```
GET /StreamJelly/Sessions
```

Administrator only. Returns JSON (camelCase) with every session that is playing something: client info, the reported audio / subtitle index, source media streams, output parameters, per-stream decisions and the running transcoding jobs.

### How it works and limitations

- Session data comes from Jellyfin's `ISessionManager`, source streams from `IMediaSourceManager`, output parameters from the session's `TranscodingInfo`.
- **Active audio / subtitle track** – the server only knows what the client reports in `/Sessions/Playing/Progress` (`AudioStreamIndex`, `SubtitleStreamIndex`). If a client does not send these, the plugin cannot show the active track. A subtitle that the client downloads or reads from the file itself creates no server-side stream.
- **ffmpeg jobs** – Jellyfin has no public API to list transcoding jobs, so the plugin reads `TranscodeManager`'s private job list via reflection. If a future version changes it, the plugin keeps working without the ffmpeg panel (the header says so).
- **Burn-in, tone mapping** – detected from the ffmpeg filter arguments (heuristic).
- **"An error occurred while getting the plugin details from the repository"** – shown on the plugin's page when StreamJelly was installed by hand and its repository is not added. Harmless; add the repository (see Install) to get rid of it.
- **Plugin card image not updated** – Jellyfin reads `thumb.png` from the plugin folder on every request, no restart needed; the browser caches it, so reload with Cmd+Shift+R or use a private window.
- **Client IP shows localhost** – Jellyfin is behind a reverse proxy. Add the proxy address (usually `127.0.0.1, ::1`) to Dashboard → Networking → *Known proxies*, make sure the proxy sends `X-Forwarded-For`, then restart Jellyfin.

### Releasing

1. Bump the version in `Jellyfin.Plugin.StreamJelly.csproj` (`AssemblyVersion`, `FileVersion`), `meta.json` and `build.sh`, and add the version to `CHANGELOG.md`.
2. Run `sh release.sh`. It builds the plugin (with the .NET SDK if installed, otherwise in Docker), creates `dist/streamjelly_<version>.zip` and `dist/release-notes.md`, and adds the version (download link, MD5 checksum) to `manifest.json`.
3. On GitHub create a release with the tag `v<version>` (e.g. `v1.6.0`), use the release notes and attach the zip.
4. Commit and push `manifest.json` (with the version bump). Jellyfin servers that use the repository then see the update.

### Project layout

```
Plugin.cs                         plugin entry, dashboard page registration
Configuration/PluginConfiguration.cs
Api/StreamJellyController.cs  REST endpoint, session / stream / ffmpeg analysis
Api/Dtos.cs                       response models
Api/SystemStats.cs                server load from /proc
History/                          playback history: recorder, store, record
PluginServiceRegistrator.cs       registers the history services
Web/streamjelly.html          dashboard page (HTML, CSS, JS – embedded resource)
meta.json                         plugin manifest
assets/                           logo (SVG), icons, plugin card image (thumb.png)
build.sh                          Docker build
manifest.json                     Jellyfin plugin repository (updated by release.sh)
release.sh                        release build: zip, release notes, manifest update
scripts/release.py                helpers used by release.sh
```

---

## Magyar

A StreamJelly egy Jellyfin szerver plugin, ami minden aktív lejátszásnál megmutatja, **mit küld ténylegesen a szerver a kliensnek**: mely forrás stream-ek mennek, közvetlenül, másolva (remux), átkódolva vagy beégetve, és milyen paraméterekkel fut az ffmpeg.

Az oldal a Jellyfin Vezérlőpultjában van (bal oldali menü → *StreamJelly*), csak rendszergazda látja, és pár másodpercenként magától frissül. A felület a Jellyfin megjelenítési nyelvét követi: magyar nyelvnél magyarul, minden más nyelvnél angolul jelenik meg.

### Funkciók

- **Élő oldal** – lejátszásonként egy fekvő kártya a lejátszott tartalom háttérképével: cím, felhasználó, kliens, lejátszási mód és haladás. Kattintásra megnyílik a lejátszás saját lapja.
- **Szerverterhelés** – a szerver CPU-ja (kis grafikonnal) és memóriája a fejlécben, a lejátszások, az átkódolások és a kimenő átkódolt sávszélesség mellett.
- **Részletes lap** – nagy fejléc háttérképpel, poszterrel, felhasználóval és klienssel, a lejátszási móddal és a megközelítő előnézettel (bekapcsolható).
- **Stream-ek** – egy mondatos összefoglaló arról, mi történik (pl. *csak a konténer változik: MKV → MP4*) az átkódolás okaival, alatta stream-enként egy csempe (videó, hang, felirat): a forrás formátuma, a szerver döntése és amit a kliens kap.
- **Teljesítmény** – grafikonok egy átkódolás elmúlt perceiről: sávszélesség a kliens felé, kódolási sebesség (az 1× vonallal), előre átkódolt rész, az ffmpeg folyamat CPU- és memóriahasználata. A problémát jelző értékek pirosak.
- **Tippek** – tanács minden átkódolási okra és a lassú vagy processzoron futó átkódolásra, pl. hogyan kerülhető el a PGS felirat beégetése.
- **Előzmények** – minden befejezett lejátszás, napok szerint: ki, mit, melyik kliensen, hogyan (közvetlen / remux / átkódolás, mi változott, hardveres gyorsítás, okok), mikor, mennyi ideig és mennyi adattal. Szűrés időszakra, felhasználóra, kliensre és módra, keresés címre.
- **Statisztika** – lejátszások, nézett idő, átkódolási arány és kiküldött adat 7 / 30 / 90 napra vagy mindenre; lejátszási módok, lejátszások naponta, miért nem közvetlen a lejátszás (a leggyakoribb okra tippel), kliensek, felhasználók, napszakok.
- **Kliens jelentése** – melyik hang- és feliratsávot jelentette utoljára a kliens, és mikor.
- **Részletek** (füleken: forrásfájl, kimenet, ffmpeg, összes stream, ffmpeg parancs) – forrásfájl adatai, a fájl összes stream-je típus szerint csoportosítva, ffmpeg encoder beállítások és a teljes ffmpeg parancs, másolás gombbal.
- **Beállítások oldal** – automatikus frissítés és gyakorisága, fájlútvonalak, ffmpeg parancs, megközelítő előnézet, előzmények rögzítése, megőrzési idő (napokban; 0 = mindent megtart), előzmények törlése.

A szerverterhelést és az ffmpeg CPU- és memóriahasználatát a Linux `/proc` fájlrendszeréből olvassa, ezért Linux szervereken (Dockerben is) jelenik meg; máshol kimarad. Az előzmények a Jellyfin adatmappájában vannak: `streamjelly/history.jsonl` (lejátszásonként egy sor).

### Állapotok

| Mód | Jelentés |
|---|---|
| **Közvetlen lejátszás** (zöld) | A kliens az eredeti fájlt kapja, változtatás nélkül. |
| **Remux** (kék) | Új konténerbe csomagolás, újrakódolás nélkül. |
| **Átkódolás** (narancs) | Legalább egy sávot a szerver újrakódol. |

| Sávonkénti döntés | Jelentés |
|---|---|
| **eredeti** | Közvetlen lejátszás, a sáv úgy megy, ahogy a fájlban van. |
| **másolás** | Ugyanaz a kodek, csak a konténer változik (ffmpeg `copy`). |
| **átkódolás** | A sávot a szerver újrakódolja (pl. HEVC → H.264, E-AC-3 → AAC). |
| **beégetés** | A felirat a képbe kerül; ez a videó átkódolását is kikényszeríti. |
| **külön** | A felirat külön stream-ként vagy fájlként megy, a kliens rajzolja ki. |

### Követelmények

- Jellyfin **12.4** (`Jellyfin.Controller` 12.4.0, .NET 10). Más 12.x verzióhoz a `.csproj`-ban a `JellyfinVersion`, a `meta.json`-ban a `targetAbi` értékét kell átírni.
- Fordításhoz Docker **vagy** .NET 10 SDK. A DLL platformfüggetlen: Apple Silicon Macen fordítva is fut x86-os NAS-on.

### Fordítás

Dockerrel (SDK nélkül):

```sh
sh build.sh
```

.NET SDK-val:

```sh
dotnet publish -c Release -o bin/publish
```

A `build.sh` az eredményt a `dist/StreamJelly_<verzió>/` mappába teszi (`Jellyfin.Plugin.StreamJelly.dll`, `meta.json`, `thumb.png`). Kézi fordításnál csak a `Jellyfin.Plugin.StreamJelly.dll`, a `meta.json` és az `assets/thumb.png` kell – a `bin/publish`-ben lévő többi Jellyfin / Microsoft DLL-t ne másold át.

### Telepítés

#### A plugin-adattárból (ajánlott)

1. Vezérlőpult → Bővítmények → *Adattárak* → **+**
   - Név: `StreamJelly`
   - URL: `https://raw.githubusercontent.com/burgatshow/streamjelly/main/manifest.json`
2. *Katalógus* → **StreamJelly** → *Telepítés*.
3. Indítsd újra a Jellyfint. A frissítések ezután a többi pluginhoz hasonlóan a Vezérlőpulton jelennek meg.

#### Kézzel

Töltsd le a `streamjelly_<verzió>.zip`-et a [Releases](https://github.com/burgatshow/streamjelly/releases) oldalról, vagy fordítsd le magad, majd:

1. Másold a `StreamJelly_<verzió>` mappát a Jellyfin plugins könyvtárába:
   - hivatalos `jellyfin/jellyfin` image: `<config>/plugins/`
   - `linuxserver/jellyfin` image: `<config>/data/plugins/`
2. Ha van, töröld az előző verzió mappáját.
3. Indítsd újra a Jellyfin konténert.
4. Vezérlőpult → Bővítmények: a *StreamJelly* legyen *Active*. Az oldal a bal menüben jelenik meg.

### Beállítások

Az oldalon a *Beállítások* gomb alatt: automatikus frissítés és gyakorisága, fájlútvonalak, az ffmpeg parancs és a megközelítő előnézet megjelenítése.

### API

```
GET /StreamJelly/Sessions
```

Csak rendszergazdának. JSON-t ad vissza (camelCase) minden lejátszó munkamenetről: kliens adatai, jelentett hang- / feliratsáv, forrás stream-ek, kimeneti paraméterek, sávonkénti döntések és a futó átkódolási folyamatok.

### Működés és korlátok

- A munkamenet adatai a Jellyfin `ISessionManager`-éből, a forrás stream-ek az `IMediaSourceManager`-ből, a kimeneti paraméterek a munkamenet `TranscodingInfo`-jából jönnek.
- **Aktív hang- / feliratsáv** – a szerver csak azt tudja, amit a kliens a `/Sessions/Playing/Progress` hívásban jelent (`AudioStreamIndex`, `SubtitleStreamIndex`). Ha egy kliens ezt nem küldi, a plugin sem tudja megmutatni. A kliens által letöltött vagy a fájlból olvasott felirat a szerver oldalon nem jár külön stream-mel.
- **ffmpeg folyamatok** – a Jellyfin nem ad publikus API-t az átkódolások listázására, ezért a plugin a `TranscodeManager` belső listáját reflexióval olvassa. Ha egy későbbi verzióban ez megváltozik, a plugin tovább működik, csak az ffmpeg rész tűnik el (a fejléc jelzi).
- **Beégetés, tone mapping** – az ffmpeg szűrőiből felismerve (heurisztika).
- **„Egy hiba történt a plugin adatainak lekérdezésekor az adattárból”** – a plugin adatlapján jelenik meg, ha a StreamJelly kézzel van telepítve, és az adattára nincs hozzáadva. Ártalmatlan; az adattár hozzáadásával (lásd Telepítés) eltűnik.
- **Nem frissül a plugin képe** – a Jellyfin minden kérésnél a plugin mappájából olvassa a `thumb.png`-t, újraindítás nem kell; a böngésző viszont gyorsítótárazza, ezért Cmd+Shift+R vagy privát ablak.
- **A kliens IP-je localhost** – a Jellyfin fordított proxy mögött van. Vezérlőpult → Hálózat → *Ismert proxyk* mezőbe írd be a proxy címét (általában `127.0.0.1, ::1`), a proxy küldje az `X-Forwarded-For` fejlécet, majd indítsd újra a Jellyfint.

### Kiadás

1. Emeld a verziót a `Jellyfin.Plugin.StreamJelly.csproj`-ban (`AssemblyVersion`, `FileVersion`), a `meta.json`-ban és a `build.sh`-ban, és írd be a `CHANGELOG.md`-be.
2. Futtasd: `sh release.sh`. Lefordítja a plugint (.NET SDK-val, ha telepítve van, különben Dockerben), elkészíti a `dist/streamjelly_<verzió>.zip`-et és a `dist/release-notes.md`-t, és felveszi a verziót (letöltési link, MD5 ellenőrzőösszeg) a `manifest.json`-ba.
3. GitHubon készíts release-t `v<verzió>` taggel (pl. `v1.6.0`), a kiadási megjegyzéssel és a zip csatolásával.
4. Commitold és pushold a `manifest.json`-t (a verzióemeléssel együtt). Az adattárat használó Jellyfin szerverek ezután látják a frissítést.

### Felépítés

```
Plugin.cs                         plugin belépési pont, vezérlőpult oldal regisztrálása
Configuration/PluginConfiguration.cs
Api/StreamJellyController.cs  REST végpont, munkamenet / stream / ffmpeg elemzés
Api/Dtos.cs                       válasz modellek
Api/SystemStats.cs                szerverterhelés a /proc-ból
History/                          lejátszási előzmények: rögzítő, tároló, rekord
PluginServiceRegistrator.cs       az előzmények szolgáltatásainak regisztrálása
Web/streamjelly.html          vezérlőpult oldal (HTML, CSS, JS – beágyazott erőforrás)
meta.json                         plugin manifest
assets/                           logó (SVG), ikonok, plugin kártya kép (thumb.png)
build.sh                          Docker fordítás
manifest.json                     Jellyfin plugin-adattár (a release.sh frissíti)
release.sh                        kiadás: zip, kiadási megjegyzés, manifest frissítés
scripts/release.py                a release.sh segédszkriptje
```
