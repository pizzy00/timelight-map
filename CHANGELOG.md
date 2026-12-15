# Changelog

All notable changes to TimeLight Map. The player's manual is [README.txt](README.txt).

## 1.12.0

- Map updates highlight one event at a time. Auto gives priority to downed squad members, fights and stealth alerts. Cycle includes everyday reports even during a fight. Use Settings > Mods > TimeLight Map or "topcam context auto|cycle|next|off".
- A ring or an edge pointer connects the report to its location. Bearings use world north and distances use the squad center. Your camera and selection stay put.
- Added official stable MeitouClient 0.30.x support alongside 0.28.x and 0.29.x.

- The overlay groups markers into screen tiles so each pixel can skip distant markers. Crowded tiles use the full list to preserve drawing order.
- Squad and place labels use the current HUD font and scale before layout. Hidden or rejected labels no longer leave a dark background.
- Camera follow respects the moving redraw limit. Returning from an embedded map refreshes the minimap immediately.
- The big map docks the squad bars above the picture and centers the scale to keep them clear of the lower HUD. Unchanged squad bars reuse their controls.
- The sample configuration and settings fallback use Medium. The console reports the actual assembly version.

## 1.11.3 (2026-12-14)

Verified binary compatibility with official stable MeitouClient 0.29.0 (`>=0.28.0 <0.30.0`, preserving 0.28.x and 0.29.x compatibility with `Meitou.Tests.dll` unchanged).

## 1.11.2 (2026-12-14)

Built against official stable MeitouClient 0.28.2; accepts 0.28.x (`>=0.28.0 <0.29.0`).

### Compatibility

- **MeitouClient 0.28.2 `ClientSession` / `LocalWorld` update (`Marks.cs`, `TopCam.cs`).** Switched character, squad, and world reads from `ClientSession.World` to `GameHost.LocalWorld` to match MeitouClient 0.28.2's refactored session API.
- **Native Meitou HUD label fix (`Marks.cs`).** Switched `Marks.AddLabels` from `PlayerInterface.UiPainter` (null when Native Meitou HUD / `HudComposer` is active in 0.28.2) to `PlayerInterface.CanMeasureUiText`, `PlayerInterface.UiMode`, and `PlayerInterface.WrapUiCaption(...)` so squad names, `"N"`, scale text, and place labels render crisply inside their dark pills again while keeping classic HUD compatibility.

## 1.11.1 (2026-12-10)

Built against MeitouClient 0.27.0; accepts 0.24.x through 0.27.x (`>=0.24.0 <0.28.0`).

### Performance

- **Leaner default minimap quality (`medium` default: 15 fps, 0.75x scale, `toc` layers).** Previously, the default `high` preset left `movefps = 0`, causing the 3D minimap (~438 draw calls including foliage) to re-render every single frame while the squad moved. Switching the default preset to `medium` (`fps = 15`, `movefps = 15`, `scale = 0.75`, `layers = toc`) cuts minimap GPU cost by over 50% with crisp corner visuals.
- **Capped `high` preset moving redraw rate (`movefps = 30`).** Even on `high` quality, moving redraws are now capped at 30 fps instead of re-rendering every frame at 60-150+ fps (manual `topcam movefps 0` still works if you want uncapped redraws).

## 1.11.0 (2026-12-08)

Built against MeitouClient 0.27.0; accepts 0.24.x through 0.27.x (`>=0.24.0 <0.28.0`, verified against 0.24.0, 0.25.0, 0.26.2, and 0.27.0).

### Compatibility

- **MeitouClient 0.27.x support (while keeping 0.24.x through 0.26.x compatibility in one build).** Automatically
  hooks `WorldFrameRunner.DrawFrame` on MeitouClient 0.27+ (falling back to `GameHost.DrawFrame` on 0.24 through 0.26)
  and binds `CharacterFeed.DrawnPosition` on 0.27+ (`GameHost.DrawnPosition` on 0.24 through 0.26) via a cached
  zero-overhead delegate, so one release runs cleanly on all current MeitouClient versions.

## 1.10.0 (2026-12-07)

Built against MeitouClient 0.26.2; accepts 0.24.x through 0.26.x (`>=0.24.0 <0.27.0`, verified against 0.24.0, 0.25.0, and 0.26.2).

### Improved

- **Control Barrier Function (CBF) framing filter (`ViewTarget`).** While auto-zoom or combat close-up zoom is zooming
  in, an analytical 1D CBF-QP velocity filter smoothly brakes inward zoom whenever the map centre is still panning far
  behind a sprinting squad or shifting fight, preventing the minimap from zooming tightly onto empty terrain before
  catching up, then releases smoothly once the squad is centred. Reported in `topcam status` under
  `target.barrierActive`.
- **Dual-trajectory committed-vs-free zoom drift feedback (`ViewTarget`).** Replaces raw single-frame zoom step jumps
  across auto-zoom, combat zoom, and external zoom commands with smooth exponential drift feedback between the
  committed zoom trajectory and the fresh free target, eliminating zoom chatter and boundary jerks while keeping
  intentional manual zooms and Big Map (`Shift+N`) snappy.
- **C1 monotone cubic Hermite angle glides (`AngleEase`).** Timed `topcam yaw --over` and `topcam pitch --over` glides
  and timed-to-spring handoffs now use Fritsch-Carlson monotone cubic Hermite interpolation, preserving live angular
  velocity across same-direction mid-glide retargets with zero stop-and-go hitch while remaining identical to
  smoothstep from rest and strictly monotonic on reversals.

## 1.9.0 (2026-12-02)

Built against MeitouClient 0.25.0; accepts 0.24.x and 0.25.x (`>=0.24.0 <0.26.0`, verified against 0.24.0 and 0.25.0).

### New

- **Stealth FOV cones and facing pointers (`fov`, default `stealth`; `fovstyle`, default `cone`).** Whenever any
  member of your squad enters stealth, the 3D minimap renders crisp translucent field-of-view cones showing which way
  nearby enemies (crimson red), town guards and neutral bystanders (warm amber), actively spotting watchers (bright
  orange with an alert ring), and your own squad or allied NPCs (sky cyan) are looking. Sleeping and unconscious units
  are skipped automatically. Choose `fov = stealth` (default, automatic while sneaking), `on` (always shown), or `off`,
  and switch visual style between `fovstyle = cone` (translucent sight wedge), `arrow` (directional facing pointer), or
  `both` (wedge plus facing pointer). Toggle on **Settings > Mods > TimeLight Map** (`Stealth FOV` / `FOV style`), in
  `timelight-map.cfg`, or in the console (`topcam fov stealth | on | off`, `topcam fovstyle cone | arrow | both`).
- **Running direction arrows for enemies and nearby NPCs (`runarrows`, on by default).** Moving hostiles and nearby
  running allies (plus patrolling guards during stealth) now show crisp directional arrows in the direction they are
  running, making flanking, pursuits, and retreats easy to read at a glance. Toggle on **Settings > Mods > TimeLight
  Map** (`Running arrows`), in `timelight-map.cfg` (`runarrows = on | off`), or in the console (`topcam runarrows on | off`).
- **Cleaner wildlife enemy labels.** Added generic wildlife faction buckets (`Wolves`, `Herbivore`, `Herbivores`,
  `Swamp Creatures`, `No Faction`) so animals like Bonedogs, Wild Bulls, and Swamp Turtles always display their own
  species name cleanly in `foelabels`.

## 1.8.0 (2026-11-29)

Built against MeitouClient 0.24.0; accepts 0.24.x (verified against 0.24.0 and 0.24.1).

### New

- **Combat close-up zoom (`combatzoom`, on by default).** During a close grouped fight, the minimap smoothly eases in
  to tightly frame your fighting squad and nearby attackers (down to `combatminzoom`, default `45` m across, while
  automatically staying wider if fighters are spread out and never zooming past your normal `zoom` or overriding the
  big map). Holds for 3 seconds across pauses between swings so it never yo-yos, then smoothly glides back out to your
  travel zoom once combat ends. Works even when general `autozoom` is off. Toggle on **Settings > Mods > TimeLight
  Map** (`Combat zoom` / `Combat close zoom`), in `timelight-map.cfg` (`combatzoom = on | off`, `combatminzoom = 45`),
  or in the console (`topcam combatzoom on | off`, `topcam combatminzoom <metres>`).

## 1.7.0 (2026-11-28)

Built against MeitouClient 0.24.0; accepts 0.24.x (verified against 0.24.0 and 0.24.1).

### New

- **Combat rim glow (`combatglow`, on by default).** When your squad enters combat or hostiles actively attack your
  people, a soft light-red glow smoothly fades in and gently breathes around the rim of the minimap (working on both
  round and square maps) with a 2-second hold so brief pauses between swings never flicker, then fades out cleanly once
  the fight ends. Toggle on **Settings > Mods > TimeLight Map** (`Combat glow`), in `timelight-map.cfg`
  (`combatglow = on | off`, aliases `glow`, `actionglow`), or in the console (`topcam combatglow on | off`).

## 1.6.0 (2026-11-28)

Built against MeitouClient 0.24.0; accepts 0.24.x (verified against 0.24.0 and 0.24.1).

### New

- **Smart hostile faction & enemy-type labels (`foelabels`).** Enemies actively attacking or fighting your squad now
  appear in red with crisp clustered faction/type labels (for example `Dust Bandits x6`, `Hungry Bandits x9`,
  `Beak Thing x3`, or `Dust Boss (Dust Bandits)`). Choose `auto` (default: smart mode that labels enemies actively
  attacking your squad while keeping passive enemies as clean red dots), `on` (labels all visible hostile groups), or
  `off` (red dots only). Toggle on **Settings > Mods > TimeLight Map** (`Hostile labels`), in `timelight-map.cfg`
  (`foelabels = auto | on | off`), or in the console (`topcam foelabels auto | on | off`).
- **Optional docked Squad HP & Squad Fed bars (`squadbars`, default `off`).** Adds a sleek dark card docked directly
  below the minimap (automatically flipping above the map if placed in a bottom corner) showing your active squad's
  average `SQUAD HP` and organic `SQUAD FED` gradient meters (excluding robots/skeletons) plus a red `N DOWN` alert
  strip whenever squad members are unconscious or in a coma. Toggle on **Settings > Mods > TimeLight Map**
  (`Squad HP & Fed bars`), in `timelight-map.cfg` (`squadbars = on | off`), or in the console (`topcam squadbars on | off`).
- **Optional Day & Clock (`clock`), Cats (`cats`), and Game Speed (`speed`) widgets (all default `off`).** Display
  in-game day and time (`DAY 580  TIME 5:45 PM`), your current money (`CATS 2,642`), and current simulation speed or
  `PAUSED` (`SPEED 2x`) cleanly inside the bottom of the minimap around the scale bar, with automatic layout avoidance
  so squad and place labels never overlap them. Each widget is individually toggleable on **Settings > Mods >
  TimeLight Map**, in `timelight-map.cfg`, or in the console (`topcam clock|cats|speed on | off`).

- **World-map embedding API (`TimeLightMap.Embedding`, PR #1 by Dimsky).** Exposes TimeLight Map's live top-down 3D
  terrain render as a double-buffered display-ready UI texture (`ApiVersion = 1`: `TrySetEmbeddedMode`,
  `TryRequestFrame`, `TryGetFrame`, `ClearRequest`) so companion UI mods such as NUE can render live 3D terrain inside
  the native world-map tab while restoring TimeLight's normal corner minimap when no consumer is active.

## 1.5.0 (2026-11-28)

Built against MeitouClient 0.24.0; accepts 0.24.x (verified against 0.24.0 and 0.24.1).

### New

- **Moving traders (`traders` layer).** Roaming trade caravans (Hive caravans, Traders Guild caravans, nomad animal
  traders, and modded faction caravans) now appear on the map as bright emerald-green ringed diamonds with their names
  in matching green pills and a heading arrow while walking. Stationary town shopkeepers (town-owned squads, building
  shops, and assigned homes) and hostile faction caravans are excluded so towns stay clean and enemies never show as
  friendly traders. Distant roaming trade caravans also appear when zoomed out. Toggle on **Settings > Mods >
  TimeLight Map** (`Moving traders`), in `timelight-map.cfg` (`traders = on | off`, aliases `caravans`, `merchants`),
  or in the console (`topcam traders on | off`, `topcam layer traders on | off`).
- **Custom waypoint routes (`topcam waypoints`).** Draw a multi-point dotted route with waypoint dots, destination ring,
  and optional escaped label via `topcam waypoints <x> <z> [<x> <z> ...] [--name <text>]` (clear with `topcam waypoints
  clear`), controlled by the `route` layer, with off-screen segment culling so long routes stay within the shape budget.

### Improved

- **Circular-chord wing tucking on round maps.** For large squads (10 to 16+ members) on a round map, top and bottom
  wing rows gently tuck inward along the circle's chord so wide names near the curved rim stay inside the map without
  getting clipped or overlapping squad dots.
- **Round-map GPU shader early-out.** The marks fragment shader now discards pixels outside the circle before running
  the shape loop, skipping ~21.5% of fragment work on round maps (including the big round map).
- **Active-fighter hostile priority.** Hostiles actively fighting your squad are now placed before distant ambient
  hostiles (and hostile cap raised from 40 to 48) with non-finite coordinate guards, so enemies in your fight are never
  crowded out by distant bandits.
- **Complete `topcam reset` & summary range.** `topcam reset` now clears transient layer errors and heading trackers;
  auto-zoom status summary clamps its displayed range when `minzoom` exceeds `zoom`.

## 1.4.0 (2026-11-24)

Built against MeitouClient 0.22.0; accepts 0.22.x (verified against 0.22.0 and 0.22.1).

### New

- **Group auto-zoom.** When following your squad or selected people, the map automatically eases in closer when your
  group is huddled together and zooms smoothly back out as they spread out, between `minzoom` (default `50` m) and
  `zoom` (default `150` m). Toggle on the Settings > Mods page (`Auto zoom` and `Close zoom`), in the config file
  (`autozoom = on | off`, `minzoom = 50`), or in the console (`topcam autozoom on | off`, `topcam minzoom <metres>`,
  `topcam zoom auto`). Using `topcam zoom <metres>` or the `=` / `-` hotkeys switches to manual zoom; `topcam zoom auto`
  turns auto-zoom back on.

### Improved

- **Cleaner, non-overlapping squad and town labels.** Crowded squad names now split into balanced left and right wings
  around the group instead of stacking into one tall column on one side, keeping names inside the map (including round
  maps) and clear of the north arrow and scale bar.
- **Leader-line avoidance for town names.** Place and town labels check against both squad label boxes and their leader
  lines so callout lines no longer slash across nearby town names.
- **Better text readability.** Darker backing pills behind names and place labels, new subtle backing pills behind the
  scale bar and north arrow, softer thinner leader lines, and centered label text alignment.

### Fixed

- **Window clip and round-map aspect.** The map rectangle is now clipped to the output target before computing render
  size and aspect, preventing squashed renders or stale hit rects when the map is hidden, minimized, or off-screen.
- **Stale shown-frame stamp on early returns.** Returning early (map off, loading/menu frames, open render pass, zero
  window size) now clears the shown stamp so HUD clipping and overlays do not stick on a hidden map.
- **`topcam reset` completeness.** Now restores `big`, `ease`, `flip`, `shadows`, `fog`, `haze`, `wide`, `exposure`,
  `clip`, and mark defaults (including cone reach/fill) in addition to the startup config keys.
- **Settings page corner & custom-key handling.** Switching from `corner = free` to a corner now applies the page's size
  and config margin cleanly; custom hotkeys read from the config file rather than overwritten runtime values; `topcam save
  file` only claims a `.bak` was written when an existing config file was actually backed up.
- **Sky eye position restore.** Restores `Sky.EyePosition` alongside the haze/fog fields after the top-down pass so the
  main view's atmosphere never sees the map camera's eye.
- **Non-finite camera guard and status JSON.** Guards against non-finite camera target coordinates and formats `cx`, `cz`,
  and `span` through `MapMath.Num` so `topcam status` never emits invalid JSON.
- **Marks re-enable & alpha parser cleanup.** Re-enabling marks via any accepted truthy word (`true`, `yes`, `1`) clears
  prior shader error flags; removed duplicate `alpha` parse.

## 1.3.2 (2026-11-19)

Built against MeitouClient 0.22.0; accepts 0.22.x. The map itself is unchanged: every game method it hooks is
there in 0.22.0 with the same signature. On MeitouClient 0.21.x keep using 1.3.1, on 0.20.x 1.3.0.

## 1.3.1 (2026-11-17)

Built against MeitouClient 0.21.0; accepts 0.21.x. The map itself is unchanged: every game method it hooks is
there in 0.21.0 with the same signature. On MeitouClient 0.20.x keep using 1.3.0.

## 1.3.0 (2026-11-16)

Built against MeitouClient 0.20.0; accepts 0.20.x (also loads on the Windows build of 0.20.1).

### New

- **Settings page.** Settings > Mods > TimeLight Map: map on/off, corner, size, shape, frame, follow, zoom, tilt,
  strength, quality, each kind of mark, text size, hide with the interface and the four hotkeys. Changes show at once;
  the game keeps them and they win over the config file. Reset on the page goes back to the config file's value.
- **Hotkeys.** N shows / hides the map, Shift+N the big map, `=` zooms in, `-` zooms out. Rebind them on the settings
  page, in the config file (`key_toggle`, `key_big`, `key_zoomin`, `key_zoomout`, `keys`) or with `topcam bind`.
  They fire only in the game world (not while typing, not on the title screen), need the exact Shift/Ctrl/Alt, and a
  key bound in the game's own controls wins (logged once).
- **Big map.** `topcam big`: the map in the middle of the window, larger and three times wider; again to go back.
- **Round map** (`shape = round`) with a soft edge; names and labels stay inside the circle, the scale bar and the
  north arrow move to fit it. In a corner it keeps the same margin from both edges; in a free `rect` that is not
  square it takes the shorter side and keeps to the side nearer the window's edge.
- **Frame** (`frame = on`): a thin two-tone frame round the map, square or round.
- **Routes.** A dotted line along the path of each selected person to a ring at its end; the part the game has not
  worked out yet is fainter. Layer `route`, key `routes`.
- **Hurt rings.** An orange ring on anyone below 60 % (the worse of blood and the most hurt body part), red below 30 %.
  Layer `hurt`, key `hurt`.
- **Other squads.** People in your other squads are drawn as smaller grey-blue dots without names.
- **Follow selected** (`follow = selected`): the map stays on the people you select, on the squad while nobody is.
- **Quality presets** (`quality = low | medium | high`) and `topcam movefps` (how often a moving map is redrawn).
- **Zoom steps:** `topcam zoom in` / `zoom out` (1.5 times a step).
- **`topcam toggle`**, **`topcam save`** (the game keeps the options, as on the settings page), **`topcam save file`**
  (writes `timelight-map.cfg` from what you see, the old one kept as `.bak`), **`topcam reset`** (back to the options
  the game started with).
- **`corner = free`** with a **`rect`** key: an exact rectangle from the config file; `topcam corner free` keeps the
  map where it is.
- New config keys: `rect`, `shape`, `frame`, `yaw`, `quality`, `names`, `hostiles`, `arrows`, `routes`, `hurt`,
  `scale`, `north`, `textscale`, `keys`, `key_toggle`, `key_big`, `key_zoomin`, `key_zoomout`. Every 1.2.0 key still
  works. The sample file lists all of them.
- `topcam status` now also reports the options in config-file words, the shape, frame, big map, follow mode, the
  people count, the rectangle shown, the quality, the hotkeys and the presses.

### Fixed

- **B1 Follow squad could follow the wrong squad.** The map took every player character and anchored on the first one
  in the list. It now follows the active squad (leader first); your other squads are still drawn, not followed.
- **B2 Loose on/off words.** `shadows`, `fog`, `haze`, `wide`, `clip` and `hostiles` read any word other than `on` as
  off, `layers` took any letters and `flip` took anything. Only on/off (or true/false, yes/no, 1/0), the letters
  t o f c and none/x/y/xy are taken now; anything else answers with the usage and changes nothing.
- **B3 Two switches for one mark.** `hostiles` and `places` had their own flags beside the `foes` and `towns` layers,
  so one could be on while the other said off. They are now the same switch (as `cone` already was).
- **B4 Build not reproducible from a git clone.** SourceLink and the source-control queries wrote the commit into the
  DLL, and Windows line endings changed the bytes. Both are off now (and `.gitattributes` keeps LF), so a build from a
  clone and one from the source zip give the same DLL.
- **B5 Status JSON.** The error text was escaped by hand, and `yawTarget` / `pitchTarget` appeared twice. Texts go
  through the JSON escaper now and each key appears once (under `view`).
- **B6 Allocations while drawing.** The place-label layout made two arrays on every call and a new comparer each
  frame; both are made once now.
- **B7 A free map could not be placed from the config file.** `corner = off` had no rectangle key. Now `corner = free`
  (the old `off` still works) takes the new `rect` key; a rect must be at least 16 x 16 pixels.
- **B8 The checks were not in the repository.** The console checks of the pure code (1199 of them: corners, sizes,
  the config file, the layers, the label and place layouts, routes, the round map, the hotkey words) are in
  `checks/` now; run `dotnet run -c Release` in that folder (exit code 0 = every check passed; no game needed).
- **B9 Small things.** A stale comment (KnownPlaces pointed at a member that no longer exists); `alpha` was parsed
  twice.

## 1.2.0 (2026-11-14)

Built for MeitouClient 0.20.0 (accepts 0.20.x). The map hides when you hide the game's interface (F7 / `hud hide`)
and comes back with it; `topcam hidewithui off` (or `hidewithui = off`) keeps it on screen.

## 1.1.0 (2026-11-14)

Built for MeitouClient 0.19.0 (accepts 0.19.x). The map itself is unchanged.

## 1.0.0 (2026-11-13)

First version, built for MeitouClient 0.17.4 (accepts 0.17.4 and later 0.17.x).
