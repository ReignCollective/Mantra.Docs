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

## What each mode costs

**Lit**, **Lit + Headlight** and **Light Count** cost about the same as the game's own rendering. **Unlit** is
cheaper: it skips the lights and the effects that work on light (ambient occlusion, reflections, bloom and auto
exposure).

**Wireframe** draws no surfaces, lights or effects, only lines, so it is usually the cheapest mode, except in scenes
with very many small triangles (dense foliage or distant terrain), where the lines themselves add up. **Lit + Wireframe**
costs the lit view plus every visible triangle drawn a second time as lines, so in a scene with a lot of geometry it can
be noticeably slower than **Lit**. Switch back to **Lit** when you are done looking.

The Profiler panel shows the lines' own time on the GPU as **GPU.Wireframe**.
