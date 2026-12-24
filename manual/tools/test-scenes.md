# Built-in test scenes

Mantra has a few built-in scenes made for measuring: lots of lights, a pile of physics bodies, a large terrain, a
meadow full of grass. They are made in code, so they are the same on every machine and every run, and need no project.
Use them to profile a change before and after, or to render a quick picture of a feature.

In the editor, the **Debug** menu opens any of them as a new, unsaved scene (**Debug > New Light Stress Test**, **New
Object Stress Test**, **New Physics Stress Test**, **New Acoustics Demo** and so on). Open one in a command-line
profiling run with `--profile-scene`, or render it with [`mrender`](render.md):

    Mantra.Editor --profile-run 300 --profile-scene foliage
    mrender foliage --out meadow.png

## Changing their settings

Each scene has settings, such as how many lights or how dense the grass is. Change them with `--profile-set` (in a
profiling run) or `--set` (in `mrender`), as `key=value`, as many times as you need:

    # How does grass cost grow with density? Three runs, then compare them.
    Mantra.Editor --profile-run 300 --profile-scene foliage --profile-set grass.density=3
    Mantra.Editor --profile-run 300 --profile-scene foliage --profile-set grass.density=12
    Mantra.Editor --profile-run 300 --profile-scene foliage --profile-set grass.shadows=true

    # The light stress scene with 2,000 lights
    mrender stress --set lights=2000 --out lights.png

The settings show in the scene's name (`Foliage Test (grass.density=12)`), so the report and the capture say what was
measured. A key the scene doesn't have, or a value that can't be read, is reported and left at its default.
`mrender --help-scenes` prints this list.

## Same size, same settings

A profiling run measures the view the editor shows, so its numbers depend on how big that view is. `--profile-size`
brings the Game view to the front and renders it at a fixed size for the run, whatever the window's size, so runs on
different machines measure the same number of pixels. Every report names the size of each view it measured on its
`conditions` line (`GameView=1920x1080`, `SceneView=...`).

Every profiling run (here, in a built game and in a benchmark) collects the garbage once, after the warm-up and
before it records, so each run starts from a settled heap and runs before and after a change measure the same thing.

`--profile-graphics` changes one of the game-wide [graphics settings](../scripting/graphics.md) for the run only, as
`setting=value`, as many times as you need: `Reflections` (`ProbesAndSky`, `ScreenSpace`, `Hybrid`, `RayTraced`),
`RayTracingQuality` (`Low`, `Medium`, `High`; `Quality` for short), `WaterReflections`, `AntiAliasing`,
`SoftShadows` (`Low`, `Medium`, `High`, `RayTraced`), `CloudQuality` (`Off`, `Flat`, `Volumetric`) and `FramesInFlight` (`1`, `2`). The
project's **Settings > Graphics** page stays as it was.

Every report also lists the graphics settings it measured on its `conditions` line (`Graphics.AntiAliasing=Msaa4x`,
`Graphics.SoftShadows=Medium`, `Graphics.Reflections=...`, `Graphics.WaterReflections=...`,
`Graphics.RayTracingQuality=...`, `Graphics.FramesInFlight=2`), next to `Present` (vsync or not) and the view sizes. When you compare two runs
(`--profile-compare`, `mprof compare` or **File > Compare With**), any of these that differ are called out as
**settings differ**: the runs measured different work, so a change may come from the setting rather than from the
code. That is what you want when comparing two settings on purpose, and a warning when you meant to compare code.

The `conditions` line also says whether the game's scripts ran: `Scripts=loaded`, `Scripts=none` (the project has
no scripts), or why they did not, such as `Scripts=not loaded (still compiling)` or `Scripts=out of date (compile
errors)` (an older build ran). A comparison of a run whose scripts ran with one whose scripts did not is called out
as **settings differ** too. `Scripts.Sources` is a short hash of the scripts and how many there are
(`Scripts.Sources=CAE99B3634FF, 3 files`): when it differs, the comparison lists it as a plain difference, since the
script code is often the very thing you are comparing.

    # Ray-traced reflections at 1080p, Medium against High
    Mantra.Editor --profile-run 300 --profile-scene reflections --profile-size 1920x1080 --profile-out runs/medium
    Mantra.Editor --profile-run 300 --profile-scene reflections --profile-size 1920x1080 --profile-graphics quality=high --profile-out runs/high

| Scene | What it is | Settings (default) |
| --- | --- | --- |
| `default` | The scene a new project starts with. | none |
| `stress` | Hundreds of small point and spot lights over a floor of pillars, no sun. | `lights` (512), `fog` for lit fog the lights shine through (false) |
| `objects` | A city of buildings, roofs, posts, crates and balls in districts of 160 objects each, lit by a sun with shadows and street lamps. The objects that do not move are marked Static; a few spin and bob while playing (`--profile-play`). It measures how the renderer copes with many objects: the camera's culling, the shadow cascades and everything done per object each frame (see [Big scenes and performance](../editor/big-scenes.md)). `--benchmark` flies the camera down a street and up over the roofs. | `objects` (50000), `moving` (500), `static` (true; false leaves every object unmarked), `lights` street lamps (32), `spread` the city's width in meters (0: wide enough to keep the same density for any count) |
| `lod` | A wide field of detailed boulders (16,000 triangles each) under a sun with shadows, each with three [levels of detail](../components/level-of-detail.md). `--benchmark` flies the camera low across the field and high over it. **Debug > New LOD Test** in the editor. | `objects` (3000), `spread` the field's width in meters (600), `lod` (true; false: every boulder always draws its detailed mesh, to compare), `fade` seconds a switch takes (0.2), `kind` how boulders get their levels: `group` (a LOD Group of three objects), `mesh` (levels the mesh carries) or `generated` (levels Mantra made), `changing` while playing, how many boulders are switched off each frame and back on in the next ones (0), `reshaping` while playing, how many small banners made in code change shape every frame (0) |
| `physics` | Boxes and spheres dropped onto ramps. Add `--profile-play` to profile the simulation. | `boxes` (2000), `spheres` (500), `characters` (0) |
| `characters` | The physics scene with character controllers wandering among the bodies. | `boxes` (2000), `spheres` (500), `characters` (200) |
| `terrain` | A generated 4 x 4 km terrain seen from a slope. | `tiles` per side (16), `spacing` between samples in meters (1), `fog` for lit distance haze (false) |
| `foliage` | Meadows of grass, tall grass and flowers with patches of forest, seen from the grass. | `tiles` per side (4), `grass.density` per square meter (6), `grass.distance` in meters (70), `grass.shadows` (false), `trees.spacing` in meters, 0 for none (7), `trees.shadows` (true), `fog` for lit distance haze (false), `style` toon or realistic (realistic), `rim` the Toon rim: off, lit or everywhere (off) |
| `occlusion` | A ridge across a terrain: the camera stands in a grassy meadow before it, and a forested valley lies behind it, hidden. Props (huts, crates, boulders, posts, glass balls) stand on both sides. With [occlusion culling](../components/occlusion-culling.md) the trees and props behind the ridge are left out; `culling=false` draws them, to compare. **Debug > New Occlusion Test** in the editor. | `trees.spacing` in meters, 0 for none (7), `grass.density` per square meter (4), `ridge` its height in meters, 0 for flat ground (70), `culling` (true), `props` (600), `fog` for distance haze (false) |
| `transparency` | Rows of glass spheres (clear, refractive and frosted in turn), Additive holograms, Multiply stained glass panes and cubes faded by their renderer's `Alpha`, with smoke rising between them (soft particles), in front of colored pillars, under a sun and the default sky. See [Transparent materials](../components/transparency.md). Add `--profile-play` (or `mrender --simulate 3`) for the smoke. | `objects` see-through objects (64), `smoke` particle systems (8), `fog` for lit fog everything is seen through (false), `refraction` (true; false makes every sphere clear glass, so nothing needs the Scene Color copy) |
| `glass` | A row of eight labelled bays for the hard cases of see-through surfaces, each in front of a striped backdrop so bending, blurring and tinting show: 1 frosted glass over a refractive glass tank with plants, 2 six panes deep (tinted refractive, clear, frosted), 3 one long glass box reaching far behind its front pane with desks, Multiply contact shadows and smoke behind it, 4 a glass box with a hologram, a faded ball, a glass ball and smoke inside, 5 a pool of water with a glass ball, seen through a refractive window, 6 Additive, Multiply, refractive and frosted panes interleaved, 7 two tinted panes crossing and 8 frosted glass over smoke and a stained pane. Bays 7 and 8 show [known limits](../components/transparency.md#draw-order). **Debug > New Glass Layers Test** in the editor. Add `--profile-play` (or `mrender --simulate 3`) for the smoke. | `bay` the bay the camera looks at, 1 to 8 (0: the whole row from above), `fog` for lit fog everything is seen through (false) |
| `water` | A lake in a valley (a 512 x 512 m terrain with a basin), seen from its beach, with rocks in the shallows, a refractive glass ball half under the surface, a hologram under it and hills to reflect, under a sun and the sky. See [Water](../components/water.md). | `ocean` for endless Ocean water instead of the lake's rectangle (false), `preset` (lake; ocean, pool, swamp, tropical, stylized), `reflections` (planar; rays, screen, probes), `waves` Wave Height (-1: the preset's), `caustics` (-1: the preset's), `fog` for distance haze (false) |
| `water-shapes` | Outline water on a 256 m plain under a sun: a round pond with an island, fitted to its shore; an L-shaped canal with sharp corners and **Edge Foam**, drawn by hand; and three stepped terraces, each fitted at its own height. **Debug > New Water Shapes Test** in the editor. See [Water of any shape](../components/water.md#water-of-any-shape). | `fit` fit the pond and terraces to their shores (true; false: plain square outlines, to compare), `foam` the canal's Edge Foam in meters (0.8) |
| `river` | A river winding about 500 m down a valley (a 512 x 512 m terrain) into a lake (its **Ends** set to Into Water), with a stream joining it on the way, its channel dug with Carve Terrain and rapids where it drops steeply, under a sun and the sky. Playing it, three crates float down the river and its sound is heard all along it from one Audio Source (Along Spline). **Debug > New River Test** in the editor. See [Rivers](../components/water.md#rivers). | `preset` the river's look (river; stream, muddy, canal, lake); `carve` dig its channel with Carve Terrain (true; false shows the ground before) |
| `waterfall` | A 10 m cliff on a 256 x 512 m terrain: a stream runs to the cliff's edge and pours off it (**Ends** set to Waterfall), and a wider river drops over it part way along and runs on into a pool below. Playing it, spray rises where both land and their roar is heard. **Debug > New Waterfall Test** in the editor. See [Waterfalls](../components/water.md#waterfalls). | `fallheight` the rivers' Fall Height (2; 0 shows the drops as rapids) |
| `reflections` | A hall with a polished floor, a mirror, a chrome ball, a brushed metal block, a glass shop window and a pond, lit by three colored lamps. Brightly colored blocks stand behind pillars and behind the camera, where screen-space reflections cannot see them. Try it in the Scene view's [Reflections and Ray Scene](../editor/draw-modes.md#seeing-where-reflections-come-from) draw modes. | `reflections` the camera's reflections: `hybrid` (screen space, then rays), `rays` (rays only), `screen` (screen space, then probes and the sky) or `probes` (hybrid), `water` the pond's reflections (planar; rays, screen, probes), `objects` small boxes all around, for a bigger ray scene (0) |
| `softshadows` | A pole, a box, a table, a crate under a shelf and a ball on a plain floor, under a sun and two lamps (a point light and a spot light), all with `Soft` shadows. Each shadow is sharp at its caster's foot and softer further out; compare the levels of [Soft Shadows](../scripting/graphics.md#soft-shadows) with `--profile-graphics SoftShadows=Low` or `mrender softshadows --soft-shadows low`. | `sun.size` the sun's Source Size in degrees (3), `lamp.size` the lamps' Source Size in meters (0.3), `lamps` (true), `sun` (true) |
| `cookies` | A dim room with crates and pillars in thin fog, lit through [light cookies](../components/light.md#light-cookies): a flashlight, light through a window and a lantern, and a weak sun through leaves if you ask for it. **Debug > New Light Cookies Test** in the editor. | `cookies` (true), `fog` (true), `sun` (false), `shadows` (true), `style` Realistic or Toon (Realistic) |
| `daynight` | A small farm on a plain with far hills, under the [Atmosphere sky](../scripting/sky.md), in fog that takes the sky's color. Add `--profile-play` (or press Play) to watch days pass. **Debug > New Day and Night Test** in the editor. | `hour` 0 to 24 (17.6), `day` how many seconds a day takes in Play (60), `bearing` which way the camera looks in degrees: -90 the sunset, 90 the sunrise, 180 the noon sun (-90), `moon` its size in degrees (1.5), `phase` the moon's: 0 new, 0.5 full (0.5), `haze` (1), `mist` the fog (true), `morning` that fog, from a clear day's haze (0) to [morning mist](../scripting/fog.md#from-haze-to-mist) low between the hills (1) (0), `atmosphere` (true; false uses the Default Sky, to compare), `cover` how much of the sky [clouds](../scripting/clouds.md) cover, 0 to 1 (0), `thickness` how thick they are (0.3), `highclouds` how much of it the thin, high ones cover (0), `drift` how many meters they move in a second (8) |
| `translucency` | A small room with curtains drawn over a sunny window and a lamp in a paper shade, under an [Interior Volume](../components/interior-volume.md), and a leafy tree beside the house: [light through cloth and leaves](../components/materials.md#light-through-cloth-and-leaves). | `amount` the curtains' and the lampshade's Translucency (0.3), `leaves` the leaves' (0.6), `crown` their Crown Depth in meters (4), `shut` how much of the window the curtains cover, 0 to 1 (1), `lamp` (true), `sun` (true), `outside` the camera under the tree (false), `style` realistic or toon (realistic) |
| `interiors` | A house of six rooms and a hall under an [Interior Volume](../components/interior-volume.md): no window, a door to the outside, thin curtains, thick curtains, a blind and a bare window. In Play, **1** to **7** go from room to room, **E** opens or shuts the room's window or door, **F** its door to the hall and **H** the hall's door to the outside. **Debug > New Dark Interiors Test** in the editor. | `room` where the camera stands, 1 to 7 (3), `open` how far the curtains, the blind and the outside doors are open, 0 to 1 (0), `doors` the same for the doors to the hall (0), `thin` and `thick` the curtains' Translucency (0.2, 0.06), `sun` (true), `cycle` in Play, opens and shuts things by itself every this many seconds (0: off), `style` realistic or toon (toon) |
| `rendertextures` | A wall of monitors, each showing its own camera's view of a set of colored blocks far off to the side, an HDR window into a brightly lit garden, and a monitor whose camera films the wall, itself included (a picture in a picture). A UI Image in the bottom-right corner shows an orange box filmed on a stage far below, with a see-through background (a 3D preview). See [Render textures](../components/render-textures.md). | `monitors` how many monitors, each with its own camera (4), `size` each picture's width in pixels (512), `on` false to turn every render texture camera off, to compare (true), `seen` false to turn the main camera away and hide the 3D preview, so Only When Seen skips them all (true; in the Editor, profile it with `--profile-play` and Maximize on Play so the game camera is the one that looks) |
| `shaders` | A row of plinths, one for each built-in sample [custom shader](../components/custom-shaders.md) (rusty metal, mossy rock, a scanline hologram, dissolving metal and wobbling see-through jelly), each with a sphere and a cube, next to plain plaster, under a sun with soft shadows. In front of them, a row of labelled bays with the built-in [shader graphs](../components/shader-graphs.md#built-in-sample-graphs): the Rust Graph (on a sphere and a cube, to compare with the Rust Shader behind it), a waving flag on a pole, a hologram, dissolving metal and a see-through force field over a block. | `mirror` a mirror wall behind the plinths, which shows the objects' backs with Hybrid or Ray Traced reflections (false), `graphs` the row of shader graphs in front (true; false: only the shaders' row, seen from closer) |
| `ui` | A busy game UI over the default scene: a top bar, health bars, a grid of inventory slots with count labels, cooldown wheels with key labels, a paused menu with rich text on four canvases, a Controls panel stacked by a Vertical Layout that grows to fit, with working controls (a toggle that shows the menu, a volume slider driving a progress bar, difficulty radio buttons and a Reset button, all wired with event lists), a scrolling list of saves, a Mesh Text sign over the 3D scene, and name tags with health bars on World canvases standing in the scene, facing the camera. Add `--profile-play` to have some of it change every frame (the slots, the name tags' bars, the list scrolling). | `elements` slots (2000), `changing` per frame (200), `labels` slots with text (300), `rows` in the list, 0 for none (500), `world` name tags, 0 for none (24) |
| `ui-menus` | The [sample menus](../components/ui-menus.md#the-sample-menus) over the default scene, on the main menu. | none |
| `audio` | Looping positioned [Audio Sources](../components/audio.md) (the built-in tone and noise, at different pitches) circling the default scene's camera and its listener. Add `--profile-play` to hear them move; beyond Max Voices (64) the rest play silently. | `sources` (200) |
| `acoustics` | A grid of rooms with walls of different [acoustic materials](../components/acoustics.md), doorways and sliding doors, looping sources spread through them, and the camera (with its listener) walking a circle through the rooms. It turns Acoustics on at Play. Use `--profile-play`. | `sources` (64), `rooms` (5 along each side), `acoustics` (true; false to compare without it) |
| `acoustics-demo` | A small house (brick, a glass window, concrete, a wooden roof) with music playing inside and birds outside, and a sliding wooden door. The camera, with its listener, walks round the house and in through the door with [Acoustics](../components/acoustics.md) on. Play it and listen. | none |
| `loading` | A loading screen (a spinner, a bar and the percentage) that loads a heavy generated place in the background with `World.LoadSceneInBackground`, then shows it and reports the load's time and longest frame (in the Console too); R loads it again. The place (1024 x 1024 textures with normal maps, rock models of about 24,000 triangles, a terrain and an HDR sky) is written once to a folder in the temp directory. See [Loading scenes](../scripting/loading-scenes.md). Use `--profile-play`. | `textures` (24), `models` (12), `objects` rocks (80), `mode` (screen; background for the Background priority, sync for `World.LoadScene` in one frame) |

## On a software GPU

On a software GPU such as Mesa's llvmpipe, pass times say little about real hardware (see
[Counting GPU work](gpu-work.md)). There is one more thing to know there: it draws the triangles of a render pass when
the pass ends, so their time shows on the pass as a whole, not on the smaller passes timed inside it. For example, the
grass drawn into the shadow maps adds to `GPU.Shadows`, while `GPU.Foliage.Shadows` stays small. On a real GPU each
timing holds what it says.
