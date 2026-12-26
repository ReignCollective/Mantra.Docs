# Scene view draw modes

The dropdown at the left of the Scene view's toolbar picks how the Scene view draws the scene. It starts on **Lit**,
which is exactly what the game shows. The other modes are editing aids: they change only the Scene view, never the
Game view, Play mode, your built game or the scene file.

| Mode | What you see |
| --- | --- |
| **Lit** | The scene as the game renders it: its lights, sky, ambient light and camera effects, nothing added. |
| **Unlit** | The colors and textures of every surface with no lighting at all. Useful in a dark scene, or to check a material's colors. |
| **Wireframe** | Only the edges of every triangle, as light lines on a plain dark background. Edges behind other objects show too. |
| **Lit + Wireframe** | The lit view with the edges of the triangles you can see drawn over it in blue. |
| **Lit + Headlight** | The lit view plus a soft light shining from the Scene view's camera, so you can work in a scene that has no lights yet. |
| **Light Count** | A heat map of how many point and spot lights reach each part of the view: blue for none, through green and yellow, to red where a pixel reaches the limit. |
| **Reflections** | A map of where each surface's reflection comes from: one color per method. See [Seeing where reflections come from](#seeing-where-reflections-come-from). |
| **LOD Levels** | Every object in the color of the [level of detail](../components/level-of-detail.md) it draws: green full detail, then yellow, orange, red, magenta, blue and cyan; grey for objects without levels. Painted foliage too. |
| **Normals** | Which way every surface faces, as a color (normal maps included): red along X, green up, blue along Z, for the side the camera sees. Useful to check a model's normals and normal maps. |
| **Ray Scene** | The simplified copy of the scene that ray-traced reflections look into, drawn by tracing rays from the camera. Only on GPUs that can trace rays; see [The ray scene](#the-ray-scene). |

Whenever the dropdown shows anything but **Lit**, it is drawn in the accent color, so a Scene view that does not look
like the game is easy to spot. The mode is saved with your editor layout, not in the scene.

## Seeing how dense your meshes are

The two wireframe modes show every triangle the Scene view draws: meshes, terrain and foliage.

- **Wireframe** is the quickest way to judge triangle density. Each edge is drawn faintly, so where lines pile up the
  picture gets brighter: a mesh that looks like a solid white shape from a normal distance has more triangles than the
  screen can show.
- **Lit + Wireframe** shows the edges on the surfaces themselves, so you can see where a model's triangles go while
  still seeing its shape and materials. Edges hidden behind other objects are left out.

Things to know when reading a wireframe:

- **Terrain** shows the triangles it draws right now. Terrain uses more detail near the camera and less further away,
  so its wireframe changes as you move the view: that is the terrain's level of detail at work, not the terrain data
  itself.
- **Foliage** is drawn plant by plant, as many as the view draws. Grass cards and cut-out leaves show their whole
  rectangle, including the parts their texture makes see-through.
- **Terrain holes** are crossed by the terrain's edges in the wireframe, even though nothing is drawn there in the
  other modes.
- The selection outline and gizmos are drawn as usual on top of every mode.
- The lines are drawn into the image before the camera's effects, so the wireframe modes leave out the effects that
  would pick them up: bloom (it would spread a blue haze from them) and screen-space reflections (they would mirror
  them). When your project uses temporal anti-aliasing (TAA), the wireframe modes use MSAA 4x instead, since thin lines
  would shimmer and leave trails under TAA.

## Seeing where reflections come from

**Reflections** colors every surface by the method that gives it its reflection, so you can see at a glance which
parts of the view are mirrored well and which fall back to something cheaper. A legend in the lower left corner of
the Scene view names the colors:

| Color | Method |
| --- | --- |
| Green | **Screen Space**: traced through the image the view has already drawn. Cheap, but anything off screen or hidden behind something is missing. |
| Blue | **Ray Traced**: rays traced through the [ray scene](#the-ray-scene). |
| Magenta | **Planar (water)**: the scene drawn again, mirrored, for a [Water](../components/water.md) surface. |
| Orange | **Reflection Probe**: a [probe](../components/probes.md) nearby. |
| Cyan | **Sky**: the sky and nothing else. |
| Dark grey | **None**: nothing reflects here. |

Where a surface mixes methods (screen-space reflections fading to the sky near the edge of the screen, for example),
the colors mix in the same amounts. Surfaces too rough for screen-space reflections or rays are drawn at half
brightness: they only ever show probes and the sky. Glass and water show their own colors too, over what is behind
them. Particles are drawn without lighting, as in **Unlit**.

Fog and the camera's exposure, bloom and color effects are off in this mode, so the colors are exactly the legend's.

Blue shows only on cameras that use **Hybrid** or **Ray Traced** [reflections](../components/reflections.md), on a GPU
that can trace rays. With Hybrid, a mirror-smooth surface that screen space covers stays green, and turns blue where
screen space runs out (near the edges of the screen, or where the reflected thing is off screen or hidden). Glossy
surfaces (roughness above about 0.1) are blue: Hybrid gives them to rays. Glass is blue wherever it
traces rays (Hybrid or Ray Traced at Medium or High quality), and water whose **Reflections** is `RayTraced` mixes
green and blue the same way as Hybrid.

## The ray scene

Ray-traced reflections do not look into the scene as the game draws it, but into a lighter copy made for tracing
rays: every Mesh Renderer that is visible, the terrain as a coarse stand-in (about one triangle every 2 m, holes
included), the painted [trees near the camera](../components/foliage.md#trees-in-reflections), and nothing else.
Water, grass, particles, world canvases and 3D text are left out. **Ray Scene** shows
that copy with each surface's color and texture and no lighting, so you can check what reflections will be able to
show:

- The background is dark blue where rays hit nothing.
- Terrain has thin contour lines, so you can tell it apart from meshes. It shows the color and material of its first
  layer only, not the painted layers.
- See-through surfaces are drawn as a grey checkerboard.

To leave an object out of reflections (a small detail that would never be seen in one, or something that should
not show in mirrors), turn off **Visible In Reflections** on its [Mesh Renderer](../components/mesh-renderer.md). It
is still drawn everywhere else. Painted trees have the same switch on their
[foliage layer](../components/foliage.md#trees-in-reflections).

The ray scene is only built while something uses it, so a project that does not use ray tracing pays nothing for
it. A mesh is prepared for ray tracing the first time it is needed, a few at a time over the next frames, so a new
scene can take a moment to fill in.

**Ray Scene** needs a GPU that can trace rays (Vulkan ray queries: most desktop GPUs from the last few years). On
other GPUs it shows the same as **Unlit**, and the editor's start-up log says `Ray tracing: not supported`. To try a
project as it would run on such a GPU, start the editor or the game with the environment variable
`MANTRA_NO_RAY_TRACING=1`.

## What each mode costs

**Lit**, **Lit + Headlight** and **Light Count** cost about the same as the game's own rendering. **Unlit** is
cheaper: it skips the lights and the effects that work on light (ambient occlusion, reflections, bloom and auto
exposure).

**Wireframe** draws no surfaces, lights or effects, only lines, so it is usually the cheapest mode, except in scenes
with very many small triangles (dense foliage or distant terrain), where the lines themselves add up. **Lit + Wireframe**
costs the lit view plus every visible triangle drawn a second time as lines, so in a scene with a lot of geometry it can
be noticeably slower than **Lit**. Switch back to **Lit** when you are done looking.

The Profiler panel shows the lines' own time on the GPU as **GPU.Wireframe**.

**Reflections** costs about the same as **Lit**. **Ray Scene** builds the ray scene every frame and traces one ray
per pixel: the Profiler shows the building as **GPU.RayScene** and the tracing as **GPU.RayTrace**, and the
**Rays.Instances**, **Rays.Plants**, **Rays.Triangles** and **Rays.GeometryMemory** counters show how big the ray scene is.
