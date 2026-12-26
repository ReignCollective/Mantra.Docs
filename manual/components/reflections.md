# Reflections

Smooth surfaces (metal, polished floors, mirrors, wet stone) show what is around them. How a camera finds that
reflection is its **Reflections** setting, on the [Camera](camera.md). There are four methods, from the cheapest to
the most complete:

| Method | How | Good at | Not so good at |
| --- | --- | --- | --- |
| **Probes And Sky** | Baked [reflection probes](probes.md) and the sky only. | The cheapest. | Nearby objects never show, and nothing moves in them. |
| **Screen Space** | Traced through the image the camera has already drawn, over probes and the sky. | Almost free. Exact for what is on screen. | Anything off screen, behind the camera or hidden behind something is missing; reflections fade near the edges of the screen. |
| **Hybrid** (default) | Screen space first on mirror-smooth surfaces, then rays traced through a simplified copy of the scene wherever screen space finds nothing. Glossy surfaces (roughness above about 0.1) use rays only. | What is behind the camera, off screen or hidden shows too, at a small extra cost. | Needs a GPU that can trace rays (see below). Reflected objects are lit more simply than the real ones. |
| **Ray Traced** | Rays for every smooth surface, no screen-space step. | The same everywhere on screen. | The most rays, so the most expensive. Mostly for comparing and screenshots. |

Where a method finds nothing, the reflection falls back to the reflection probes around the surface and then the sky
(when the scene reflects it: **Scene Lighting > Reflections > Source**). None of them ever adds light: every reflection is
light that is in the scene, so a scene that is absolutely dark stays black.

The Scene view's [Reflections draw mode](../editor/draw-modes.md#seeing-where-reflections-come-from) colors each
surface by the method its reflection came from: green for screen space, blue for rays.

Screen space only ever follows the mirror direction, so on a glossy surface it shows what is on screen as sharply as a
mirror would, while rays scatter by the surface's roughness the way the real surface does. That is why Hybrid gives
glossy surfaces to rays: a ceiling light reflected in a glossy floor looks the same whether the light is on screen or
not, a soft glow rather than a crisp spot that fades as the light leaves the screen. If you want a light's reflection to
read as a clear spot, make the surface smoother (roughness 0.1 to 0.2 for polished stone or lacquered wood).

## Which one to use

- Keep **Hybrid** (the default) in most games. On a GPU that cannot trace rays it is exactly Screen Space, so it is
  safe to leave on.
- Use **Screen Space** where reflections matter little and every fraction of a millisecond counts.
- Use **Probes And Sky** for very rough worlds, or a camera that only draws a minimap or a menu background.
- Use **Ray Traced** to see the most a reflection can show, for example to compare with Hybrid.

## Glass and water

Glass and other see-through materials that keep their reflections (**Keep Reflections**) never use screen space: what
is behind them is already drawn into the image, so the trace would find the wrong thing. With **Hybrid** or **Ray
Traced** at Medium or High quality, a smooth see-through surface traces one ray as it is drawn, at full resolution
and without blending frames, so a window shows the street behind the camera and a glass ball shows the room around it.
Surfaces rougher than the quality's limit, Low quality and the other methods reflect probes and the sky.

Water has its own **Reflections** setting, with planar reflections as the default; its `RayTraced` choice uses screen
space first and rays where that finds nothing. See [Water](water.md#reflections).

In the Reflections draw mode, traced glass and water are blue like any other surface.

The first time a computer runs them, the graphics driver has to compile the shaders that trace rays from glass and water,
which can take many seconds. The game doesn't stop for it: until they are ready, glass is plain see-through glass that
reflects probes and the sky, and Ray Traced water uses screen space only. Their traced reflections appear as soon as they
can. The compiled shaders are kept, so later starts have them much sooner.

## For the whole game

`Graphics.Reflections` is the best method any camera may use: each camera uses its own **Reflections** up to it. It is
set in **Settings > Graphics > Reflections > Best Reflections** (default Ray Traced: no limit), and a game's options
menu can lower it at runtime. **Ray Tracing Quality** on the same page decides how much work rays may do:

| | Low | Medium (default) | High |
| --- | --- | --- | --- |
| Rays | One for every 16 pixels | One for every 4 pixels | One for every 4 pixels; three where a glossy surface just came into view |
| Surfaces traced | Roughness up to 0.3 | Up to 0.5 | Up to 0.6 |
| How far rays go | 60 m | 150 m | 500 m |
| The sun's shadows in reflections | No | Yes | Yes |
| Point and spot lights in reflections | No | No | Yes, with shadows |
| Glass | Probes and the sky | One ray per pixel | One ray per pixel |
| Ray Traced water | Screen space | One ray per 2 x 2 pixels | One ray per pixel |

Rougher surfaces than that use probes and the sky: their reflections are blurry anyway.

<!-- fragment -->
```csharp
if (Graphics.RayTracingSupported)
{
    Graphics.Reflections = ReflectionMethod.Hybrid;            // a "High" option in a settings menu
    Graphics.RayTracingQuality = RayTracingQuality.Medium;
}
else
{
    Graphics.Reflections = ReflectionMethod.ScreenSpace;
}
```

## GPUs that can trace rays

Hybrid and Ray Traced need a GPU with Vulkan ray queries: most desktop GPUs from the last few years. The editor's log
says `Ray tracing: supported (ray query)` at startup when it has one; `Graphics.RayTracingSupported` tells a script.
On any other GPU both methods are Screen Space, with nothing to change in the project. To see a project as it would
run there, start the editor or the game with the environment variable `MANTRA_NO_RAY_TRACING=1`.

## What rays see

Rays look into the [ray scene](../editor/draw-modes.md#the-ray-scene): every visible Mesh Renderer (unless its
**Visible In Reflections** is off), the terrain as a coarse stand-in, and the painted
[trees near the camera](foliage.md#trees-in-reflections), glass included. Water, grass, particles, world canvases and
3D text are not in it, so they show in reflections only through screen space.

What a ray hits is lit simply, which is what keeps rays cheap:

- Its color comes from its material at a low texture detail, without normal maps.
- It is lit by the directional lights (with the sun's shadows from Medium up), the scene's ambient light, baked probe
  volumes and its own glow. On High, point and spot lights light it too: the 32 nearest the camera that reach within
  the rays' range, in view or not, each with a shadow ray.
- A shiny surface seen in a reflection shows probes and the sky, not a second reflection.
- Leaves (cut-out materials with **Translucency** or **Crown Depth**) don't show the sky as a sheen.
- See-through surfaces are seen as their surface, as much as they are opaque; through the rest the reflection shows
  probes and the sky.
- Terrain shows the color and material of its first layer only.

Glossy surfaces trace one ray per traced pixel in a slightly different direction each frame, and the frames are
blended. Each pixel steps through its own evenly spread set of directions, so over the frames its rays cover the whole
reflection without repeating, and neighboring pixels never lean the same way together. Each pixel counts how many frames
its blend holds, up to about two dozen on glossy surfaces while the view moves and over a hundred while it is still, so
reflections settle quickly where something just came into view and stay calm where the surface has been in view a
while; the count starts again at edges and wherever something new is uncovered. On High, a glossy pixel whose blend is
only a frame or two old traces three rays instead of one, so what comes into view starts out calmer.

While the view moves, each frame the blend is kept close to what the rays around it find, so it follows reflections
that change, without jumping each time one ray catches a small bright light (which made chrome and other glossy metal
shimmer). Where the camera and the surface stand still, the blend keeps settling until it no longer changes from frame
to frame, and only lets go of its past when the rays around it clearly disagree with it (a light switched off,
something moved in the reflection): by more than their own noise explains, and judged on the rays' steady part, so a
lamp that only an odd ray catches never counts as a change. Mirror-smooth surfaces trace one exact ray and blend only a
few frames, kept within what the rays around them find, so nothing trails in a mirror.

A ray on a glossy surface sometimes hits something far brighter than what the rays beside it found: a lamp, or a wall
in full sun, which under a real-strength sun can be hundreds of times brighter than an indoor surface. Blended as it
is, such a ray lights its pixel for many frames, and a new one appears somewhere else every frame: brushed steel and
glossy floors fill with bright specks that come and go (a "TV static" look). So a ray may be only as much brighter than
its neighbors as can no longer show on its own once it is averaged: little in a pixel that just came into view, nearly
all of its light where the blend holds many frames. A still view so keeps the soft glow of small lamps in polished
metal without twinkling.

Last, the blend is smoothed across the surface, as much as the real reflection is blurry there. A glossy surface
spreads each point it reflects over a cone that widens with its roughness, so what is close to the surface stays sharp
(a chair leg standing on a polished floor) and what is far from it blurs (the ceiling in that floor). Each traced pixel
knows how far its rays went, and the smoothing reaches as far as about half of that blur, staying on the same surface
(close to its plane, facing the same way, about as rough). It takes away what is left of the rays' noise without
blurring anything the real surface would show sharp. Mirror-smooth surfaces are not smoothed.

## What it costs

The Profiler shows the work on the GPU as **GPU.RayScene** (keeping the ray scene up to date), **GPU.RayTrace** (the
rays) and **GPU.RayDenoise** (blending frames, smoothing and scaling up). Rays from glass and water are traced as they are drawn,
so their cost is part of **GPU.Transparent** and **GPU.Water**, and grows with how much of the screen they cover. The
ray scene's size shows in the counters **Rays.Instances**, **Rays.Plants** (painted trees), **Rays.Triangles** and **Rays.GeometryMemory**.

Measured on an RTX 5060 Ti with a 1920 x 1080 Game view:

| | Medium | High |
| --- | --- | --- |
| Hybrid in the `reflections` test scene (GPU.RayTrace + GPU.RayDenoise) | 0.15 ms | 0.6 ms |
| Ray Traced water in the `water` test scene (GPU.Water) | 2.6 ms | 2.9 ms |
| Glass in the `transparency` test scene (GPU.Transparent) | 1.6 ms | |

For comparison, ambient occlusion took 0.5 to 0.6 ms in each of these scenes. In a smaller Game view, Hybrid cost
about 0.12 ms more than Screen Space, Ray Traced about 0.06 ms more (it skips the screen-space pass), and Ray Traced
water cost about as much as planar reflections, which draw the scene a second time. Sharing one ray per 2 x 2 block
saves less than the rays it skips suggest: on that GPU, Medium water cost only about a tenth less than High, which
traces every pixel and further.

Measure your own scenes at a fixed size and quality with `--profile-size` and `--profile-graphics` (see
[Built-in test scenes](../tools/test-scenes.md#same-size-same-settings)).

The built-in `reflections` test scene (**Debug > New Reflections Test**, or `--profile-scene reflections` with
`--profile-set reflections=hybrid`, `rays`, `screen` or `probes`) has a mirror, chrome, a polished floor and objects
placed where screen space cannot see them. See [Built-in test scenes](../tools/test-scenes.md).
