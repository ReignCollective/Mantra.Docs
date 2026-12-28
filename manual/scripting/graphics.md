# Graphics settings

The **Graphics** page of the Settings panel holds what the game starts with: how edges are smoothed (anti-aliasing),
the size the game is drawn at (render scale), vsync, a frame rate cap, how many frames may be in flight, the best reflections water may use, how soft shadows are drawn and how far foliage is drawn. They are saved with the project in `ProjectSettings/Graphics.json`. The static `Graphics`
class changes them while the game runs, for an options menu.

| Member of `Graphics` | What it is |
| --- | --- |
| `AntiAliasing` | How every camera smooths jagged edges: an `AntiAliasing` value (below). Default `Msaa4x`. |
| `RenderScale` | The size the game is drawn at, as a share of the size it shows at: `0.5` (50%) to `2` (200%). Default `1`. See [Render scale](#render-scale). |
| `VSync` | Present on the monitor's refresh. Default `true`. |
| `TargetFrameRate` | The most frames per second to render, or `0` for unlimited (the default). |
| `WaterReflections` | The best reflections any [water](../components/water.md) may use: `Planar` (the default: each water's own setting), `RayTraced`, `ScreenSpace` or `ProbesAndSky`. |
| `Reflections` | The best reflections any camera may use: a `ReflectionMethod` (`ProbesAndSky`, `ScreenSpace`, `Hybrid` or `RayTraced`, the default: each camera's own setting). See [Reflections](../components/reflections.md). |
| `RayTracingQuality` | How much work ray-traced reflections may do: `Low`, `Medium` (the default) or `High`. |
| `SoftShadows` | How lights with `Soft` shadows draw them: a `SoftShadowQuality`, `Low`, `Medium` (the default), `High` or `RayTraced`. See [Soft shadows](#soft-shadows). |
| `CloudQuality` | How the Atmosphere sky's [clouds](clouds.md) are drawn: `Off`, `Flat` or `Volumetric` (the default). See [Quality](clouds.md#quality). |
| `FramesInFlight` | How many frames the CPU may prepare while the GPU still draws: `2` (the default) or `1`. See [Frames in flight](#frames-in-flight). |
| `LodBias` | Scales how big objects with [levels of detail](../components/level-of-detail.md) count as on screen: above 1 keeps detailed levels further away, below 1 switches sooner. Default `1`. Each camera's `LodBias` multiplies it. |
| `LodSkipLevels` | Draws everything with levels of detail this many levels cheaper than its size asks for (never past its last level). Default `0`; 1 or 2 for low settings. |
| `ShadowLodSkipLevels` | Casts shadows this many levels cheaper than what is drawn, in every sun cascade (0 to 4, never past the last level). Default `0`; 1 for low settings. See [Settings for the whole game](../components/level-of-detail.md#settings-for-the-whole-game). |
| `TreeDistanceScale` | Scales how far away trees, bushes and rocks painted on terrains are drawn (0.01 to 10). Default `1`; 0.5 draws them half as far. See [Distances for the whole game](../components/foliage.md#distances-for-the-whole-game). |
| `GrassDistanceScale` | The same for painted grass and flowers. Default `1`. |
| `RayTracingSupported` | Whether the GPU can trace rays, so that `Hybrid` and `RayTraced` are more than `ScreenSpace`. Read-only. |
| `MaxMsaaSamples` | The most MSAA samples the graphics card can do (1, 2, 4 or 8). Read-only. |
| `Changed` | An event raised when any of these settings changes. |

<!-- fragment -->
```csharp
Graphics.AntiAliasing = AntiAliasing.Smaa;   // takes effect next frame
Graphics.VSync = false;
Graphics.TargetFrameRate = 144;              // 0 = unlimited
```

Changes made from a script are not saved to the project: a game that wants to remember a player's choice saves it
itself. In the editor they last until Stop; while stopped, the Scene and Game views use the project's settings.

Editing the Graphics page while playing also changes that value in the running game, so you can compare quality or
frame rate without stopping. Only the value you edit changes: the others keep whatever a script set. The edit is saved
to the project as usual, so the next Play starts with it too, unless a script sets its own value again at the start of
Play (a component that applies the player's saved settings, for example).

The **VSync** button in the Game view's toolbar is for you, not the game: once you click it, your choice holds through
every Play and Stop, and after a restart of the editor, whatever the game's scripts set. `Graphics.VSync` still reads the
game's own value. Changing **VSync** in **Settings > Graphics** drops the button's choice.

## Anti-aliasing

A 3D image is drawn one pixel at a time, so the edge of an object becomes a staircase that crawls as the camera moves.
Each anti-aliasing mode smooths it a different way:

| `AntiAliasing` | Settings name | How it works | Good at | Not so good at |
| --- | --- | --- | --- | --- |
| `None` | None | Nothing: one sample per pixel. | The sharpest, cheapest image. | Jagged, crawling edges. |
| `Fxaa` | FXAA | One pass over the finished image: finds high-contrast edges and blurs along them. | The cheapest smoothing. Smooths every kind of edge, cut-out leaves and fences too. | Softens fine texture detail a little. |
| `Smaa` | SMAA | Three passes over the finished image: finds the edges, works out each one's shape, blends exactly along it. | Smooth edges with sharp textures, at a small cost. Every kind of edge. | Very thin details can still shimmer in motion. |
| `Msaa2x`, `Msaa4x`, `Msaa8x` | MSAA 2x, 4x, 8x | The geometry is measured at 2, 4 or 8 points per pixel, and each pixel's color is the mix of what those points see. Lighting still runs once per pixel. | Clean, steady edges in motion, with the inside of every surface perfectly sharp. 4x is the default. | Does not smooth cut-out edges (leaves, fences) or shimmering highlights. Costs memory: 4x needs about four times the memory of the scene's main images. |
| `Temporal` | TAA | Each frame is shifted by a fraction of a pixel and blended with the frames before it. | Smooths everything, also highlights, and steadies ambient occlusion. | A softer image, most of all in motion, and sometimes faint trails behind things that move fast. |

Which to pick:

- **MSAA 4x** for most games: crisp and stable. Add nothing else.
- **SMAA** when the scene has many cut-out materials (grass, foliage, fences), or to save the memory MSAA uses.
- **FXAA** on slow graphics cards, or when every fraction of a millisecond counts.
- **TAA** when shimmering highlights or thin details matter more than sharpness.

TAA leaves as little behind as it can. What something nearer hid a moment ago, such as the room behind a door that
swings open, starts afresh from the current frame. Grass and leaves that move across the screen also rely less on earlier
frames, so they stay sharper while the camera runs past, at the price of slightly rougher edges until they slow down.

An MSAA level the graphics card cannot do uses the nearest one it can: the next lower level, or 4x on a card without
2x (every card can do 4x). `Graphics.MaxMsaaSamples` is the most it can do. Every mode keeps
exact black: a part of the image with no light stays exactly black whatever the mode.

## Render scale

The game is normally drawn with as many pixels as the screen has. **Settings > Graphics > Resolution > Render Scale (%)**
changes that, from 50 to 200, and the picture is then brought to the screen's size. The number is about the picture's width
and height, so the pixels go with its square:

| Render Scale | Drawn for a 1920 x 1080 screen | Pixels |
| --- | --- | --- |
| 50 | 960 x 540 | a quarter |
| 67 | 1286 x 724 | less than half |
| 75 | 1440 x 810 | a little over half |
| 100 | 1920 x 1080 | the default |
| 150 | 2880 x 1620 | 2.25 times |
| 200 | 3840 x 2160 | 4 times |

**Below 100** is for speed. Most of the graphics card's work goes with the number of pixels, so when it is what holds the
frame rate back, this is the setting that helps the most. It does nothing for a game held back by the CPU.

- With **TAA**, every frame's fewer pixels fall in slightly different places, and the full-size picture is built up from many
  frames. A still view stays nearly as sharp as at 100; motion looks a little softer. Use TAA below 100.
- With any other anti-aliasing, each frame is simply enlarged, so everything looks softer.

**Above 100** is for quality, when the graphics card has time to spare. Every pixel on the screen is the average of several
drawn ones, so edges, leaves, grass and fine textures are smoother and steadier. It works with every anti-aliasing mode. 200
takes about four times the graphics card's time and memory of 100, and MSAA multiplies that memory again, so try 125 or 150 first.

A script sets it as a share, where `1` is 100%:

<!-- fragment -->
```csharp
Graphics.RenderScale = 0.67f;   // faster: less than half the pixels
Graphics.RenderScale = 1.5f;    // smoother: more than twice the pixels
```

What to know:

- The game's UI is always drawn at the screen's size, so text stays sharp at every scale.
- It applies to the Game view and the game. The Scene view and [render textures](../components/render-textures.md) keep their own size.
- The Game view's **Stats** show **Drawn at**, the size the scene is really drawn at, whenever that differs from the resolution.
- A change starts the blending of frames afresh, and may pause the game for a moment while images of the new size are
  made. Change it from a menu, not every frame.

## An options menu

This component cycles the anti-aliasing with one key and switches vsync with another. A real menu would show buttons
(see [UI controls](../components/ui-controls.md)); the calls are the same.

```csharp
using Mantra.Engine;

public class GraphicsOptions : Component
{
    private static readonly AntiAliasing[] Modes =
    [
        AntiAliasing.None, AntiAliasing.Fxaa, AntiAliasing.Smaa, AntiAliasing.Msaa4x, AntiAliasing.Temporal,
    ];

    protected override void Update()
    {
        if (Input.WasKeyPressed(KeyCode.F1))
        {
            int next = (System.Array.IndexOf(Modes, Graphics.AntiAliasing) + 1) % Modes.Length;
            Graphics.AntiAliasing = Modes[next];
            Debug.Log($"Anti-aliasing: {Graphics.AntiAliasing}");
        }

        if (Input.WasKeyPressed(KeyCode.F2))
            Graphics.VSync = !Graphics.VSync;
    }
}
```

## Water reflections

Planar water reflections draw the scene a second time (see [Water](../components/water.md#reflections)). A game can
offer a cheaper setting by capping them: each water still reflects as its own **Reflections** setting asks, but no
better than `Graphics.WaterReflections`. In the editor, the Settings panel's **Graphics** page sets it under
**Water > Best Reflections**.

<!-- fragment -->
```csharp
Graphics.WaterReflections = WaterReflections.ScreenSpace;   // Low: no water draws the scene twice
Graphics.WaterReflections = WaterReflections.RayTraced;     // Medium: planar waters trace rays instead
Graphics.WaterReflections = WaterReflections.Planar;        // High: each water as it asks
```

## Soft shadows

A light whose `Shadows` is `Soft` gives shadows that are sharp where they touch their caster and softer further away,
by the light's `SourceSize` (see [Light](../components/light.md#notes)). `Graphics.SoftShadows` decides how far that
softening can go. In the editor it is **Settings > Graphics > Shadows > Soft Shadows**.

| `SoftShadowQuality` | What it does | Cost |
| --- | --- | --- |
| `Low` | 8 samples per pixel; the blur stops growing at 16 shadow map texels (a few centimeters near the camera), so the shadows of a big sun or a big lamp look sharper than they should. | The cheapest. |
| `Medium` | 16 samples; wide blurs are read from smaller copies of the shadow maps, so the blur keeps growing with the light's size and the distance from the caster, up to 8 times Low's limit. The default. | About Low's cost where shadows are fairly sharp, a little more where they are very soft. The smaller copies are remade when a shadow map is redrawn, and take about a third of the shadow maps' memory (about 22 MB for a soft sun and 22 MB for soft lamps). |
| `High` | As Medium, with 32 samples for the blur: smoother, less grainy wide shadows. | More than Medium where shadows are very soft. |
| `RayTraced` | The soft shadows of the sun and of up to four point and spot lights are traced: rays from each pixel toward the light find what is in the way. Every shadow is exactly as soft as the light's size and the distance to its caster make it, even where casters overlap, and stays sharp where it touches. Other lights use High. Without a GPU that can trace rays, it is High. | See [Ray-traced shadows](#ray-traced-shadows). |

Very soft shadows at Medium and High show a fine grain; with [TAA](#anti-aliasing) the grain changes every frame and
blends away. Hard shadows (`Shadows = Hard`) are the same at every level, and planar water reflections always draw
their shadows as Low.

### Ray-traced shadows

At `RayTraced`, each frame sends one shadow ray from every pixel the camera sees toward a random point of the sun's
disk, and one toward each traced lamp (a disk as wide as its **Source Size**, facing the pixel). **Ray Tracing Quality** (`Graphics.RayTracingQuality`) sets how many pixels get one: one in 16 at Low, one in 4
at Medium, all of them at High. The rays of the last frames are blended, and then blurred as wide as the penumbra is
at that spot, so the result is smooth.

Only what rays can hit is traced: Mesh Renderers with **Cast Shadows** and **Visible In Reflections** on, near enough
to the camera (within the sun's **Shadow Distance** and 25 m more, or the reach of rays at that Ray Tracing Quality:
60, 150 or 500 m, whichever is farther). Terrains, painted
grass and trees, see-through objects and everything else keep casting through the shadow maps as before, and the two
shadows are combined. So a scene of meshes gets fully traced shadows, and a landscape still gets the shadows of its
hills and plants.

The traced lamps are the four point and spot lights with `Soft` shadows that cover the most of the view (a lamp keeps
its place while it stays among them). The others keep their shadow maps at High. A traced lamp still draws its shadow
maps, for see-through surfaces, particles and fog; when something it lights cannot be hit by rays, that thing is drawn
into a second set of its shadow maps, which the traced shadow is combined with.

What it costs:

- The rays themselves, and blending and blurring them (the Profiler's **GPU.RayShadows** and
  **GPU.RayShadows.Denoise** for the sun, **GPU.RayLampShadows** and **GPU.RayLampShadows.Denoise** for the lamps),
  plus keeping the ray scene up to date (**GPU.RayScene**), which ray-traced reflections
  share.
- A second set of sun shadow maps for what rays cannot hit: about 86 MB more memory, and the terrain and plants are
  drawn into it again when they change. Grass swaying in the wind changes them every frame, so in a meadow this
  second set costs about as much as the first (**GPU.Shadows**). The rays' own images take about 25 MB at 1080p, and
  the lamps' about 40 MB more (at Medium Ray Tracing Quality).
- The lit pass gets a little cheaper, since it reads the rays' result rather than filtering the shadow maps.
- To compare, profile your scene at High and at Ray Traced on the graphics card you are aiming at.
- See-through surfaces, particles, fog and water reflections still read the shadow maps at High.

<!-- fragment -->
```csharp
Graphics.SoftShadows = SoftShadowQuality.Low;   // for slow graphics cards
```

## Frame rate and vsync

With vsync on, the frame rate never goes above the monitor's refresh rate, and a lower target caps it lower. With vsync
off, frames are shown as soon as they are ready (they may tear), and the target, when set, caps the rate.
`Display.RefreshRate` is the monitor's refresh rate (0 when unknown). See [Time](time.md#frame-rate-and-vsync) for an
example.

`Display.VSync` and `Display.TargetFrameRate`, from before the Graphics page, still work but are marked obsolete: use
`Graphics.VSync` and `Graphics.TargetFrameRate`. A project's older `ProjectSettings/Display.json` is read when it has no
`Graphics.json` yet.

## Frames in flight

A frame is made in two halves: the CPU runs the game's scripts, physics and animation and prepares what to draw, then
the graphics card (GPU) draws it. With **Frames in Flight** at **2** (the default) the two overlap: while the GPU draws
one frame, the CPU already runs the next one's update. A frame then takes about as long as the slower of the two halves
instead of both added up, which is faster whenever both have real work. With **1**, every frame is drawn to the end
before the next one starts.

<!-- fragment -->
```csharp
Graphics.FramesInFlight = 1;   // the least input lag
Graphics.FramesInFlight = 2;   // the default: the CPU and the GPU work at the same time
```

What 2 costs:

- **Input lag.** What a key press changes reaches the screen up to one frame later than with 1. At 60 frames a second
  that is up to 17 ms more; few players notice, but a fast competitive game may offer 1 as an option.
- **What the GPU measured arrives later.** Auto exposure, the editor's exposure meter, the light counts and the GPU
  times in the profiler come from a frame or two back. Auto exposure adapts over seconds, so this cannot be seen. The
  [profiler](../editor/profiler-files.md) still files each GPU time under the frame that drew it: it holds every frame
  back until its GPU times are in, so a capture's frame shows its own CPU and GPU times side by side.
- **A little memory.** What the CPU hands the GPU each frame (the lights, where each object is, the UI's vertices) is
  kept twice.

Both values draw exactly the same pictures. The setting changes only when the work happens, never what is drawn. If
something looks wrong only with 2, that is a bug in the engine: please report it.

Rare changes still wait for the GPU to finish everything in flight first: resizing a view, changing anti-aliasing,
loading a texture over one that is shown, a light's shadow map growing. Several of them show in the Profiler as
**Wait.FramesInFlight**. With **1** the end of each frame shows as **Wait.QueueIdle**; with 2 the CPU waits for the frame
before last as **Wait.FrameFence**, which is short when the CPU is the slower half and long when the GPU is.

Headless tools (`mrender`, light bakes, screenshots of a single frame, and the engine's own tests) always wait for each
frame: they read what they drew at once.

