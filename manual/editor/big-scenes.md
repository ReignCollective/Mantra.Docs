# Big scenes and performance

Mantra keeps what it draws from one frame to the next. Each view (the Game view, the Scene view, a camera drawing
into a render texture) holds a list of the meshes it draws, with their boxes and their places on the GPU, and each
frame it only updates the ones that moved or changed. So what a frame costs depends mostly on what changes in it,
not on how many objects the scene holds: a city of 50,000 objects standing still costs little more than a room.

This page says what that means when you build a big scene, what **Static** does, and how to read the profiler's
numbers for it.

## What costs what

| What happens | What it costs |
| --- | --- |
| An object stands still | Almost nothing. While the camera moves, its box is tested against the camera's view each frame, several boxes at a time on several cores; while the camera stands still, not even that. Shadows and lights skip static objects out of their reach in whole blocks (see [Static](#static)). |
| An object moves | Its box and its place in the GPU's list of draws are updated. If it casts shadows, the sun's shadow cascade it is in is drawn again that frame, and so is the shadow of any lamp whose range it is in. |
| A mesh renderer's mesh or material changes | Only that one draw is updated. |
| The camera moves | Every box is tested against the new view again (spread over several cores in a big scene). The sun's shadow cascades follow the camera, and each is drawn again when its area has moved. Nothing else is redone: the GPU's list of draws holds positions in the world, not on screen. A terrain that casts shadows is kept in the cascades too: its detail in each cascade is chosen from where the camera stood when that cascade's area last moved. |
| A mesh made in code changes shape | Only the draws of that mesh are updated, and the shadows they cast. |
| An object with a mesh is created, destroyed, or switched on or off | Its draws join or leave the view's list; the others stay as they are. A group of furniture can come and go as the player walks without the rest of a big scene costing anything. |
| An object's **Static** changes, or a scene is opened | The view builds its list again: one pass over every mesh renderer in the scene, that frame. Fine now and then; don't do it every frame. It also happens once in a while on its own, after thousands of objects have left. |
| A [level of detail](../components/level-of-detail.md) that is not drawn | Next to nothing: its box is tested with the others while the camera moves, and its object's size on screen decides when it switches. |

Shadows are cached: a lamp's shadow is only drawn again when something within its range moved or changed, and each
of the sun's cascades only when something in it moved, its area moved, or the sun turned.

Many detailed meshes far from the camera cost triangles they don't need: give them [levels of detail](../components/level-of-detail.md).
A switch of level updates only that object's draws, and a shadow cascade the object is in is drawn again.

## Static

The **Static** checkbox at the top of the Properties panel (`IsStatic` in scripts) says an object never moves. Tick
it on everything that stays put: buildings, walls, floors, furniture, props nobody pushes. Leave it off for anything
that moves: doors, characters, objects with a Rigidbody, anything a script or a Motion Path moves.

A static object:

- **is seen by light bakes.** Probe volumes and reflection probes only see static objects (see
  [Probe Volume and Reflection Probe](../components/probes.md)).
- **is kept in a tree by place.** Each view keeps its static meshes in a tree of boxes inside boxes, so the questions
  that only take in part of a scene skip whole blocks of it with one test: what is in each of the sun's shadow
  cascades, which objects a lamp's light reaches, which objects the ray tracer needs, and what a click in the Scene
  view hits. (The camera's own view takes in so much of a scene that testing every box, many at a time, is just as
  fast, so it does that.)
- **costs a little to move.** Moving it still works, and it is drawn in the right place, but every move makes the
  tree fit its boxes again. While editing that is fine. While playing (in the editor or in a built game), the Console
  warns once for each static object that moves:

      "Crate" is Static but moved while playing. It still draws in the right place, but every move costs extra
      work: turn Static off for objects that move.

  Turn Static off for that object.

Changing Static itself rebuilds every view's list (see the table above), so set it once, in the editor, rather than
from a script every frame.

## Reading the profiler

The Profiler panel and command-line profiling runs show these markers and counters for the work above. Counters are
summed over the views that show the scene to someone (the Game view and the Scene view), not over render textures
or reflections.

| Name | Kind | What it is |
| --- | --- | --- |
| `Render.Draws` | counter | Mesh draws the view keeps: every active mesh renderer in the scene, in view or not. |
| `Render.StaticDraws` | counter | Of those, the static objects' draws (the ones in the tree). |
| `Render.Moved` | counter | Of those, the ones that moved or changed this frame. On a frame where the list was built again, all of them; when objects joined or left the list, only those. |
| `Render.Culled` | counter | Of those, the ones outside the camera's view this frame. |
| `Render.Drawn` | counter | Of those, the ones the camera's view drew this frame (`Render.Draws` less `Render.Culled`). |
| `Render.PlanarReflectionDrawn` | counter | The objects the [water's planar reflections](../components/water.md#reflections) drew this frame, added up over the water heights in view. |
| `Render.SceneColorCopies` | counter | Extra copies of the lit scene taken this frame for [refractive glass in front of refractive glass or water](../components/transparency.md#refraction-and-frosted-glass), at most 4. |
| `Render.PlanarReflectionsSkipped` | counter | Waters inside the view whose planar reflection was not drawn this frame, because walls hid them. |
| `Render.Batches` | marker | Choosing and sorting what the camera and the shadows draw this frame, `Render.Cull` included. |
| `Render.Cull` | marker | Testing boxes against the sides of the camera's view and of the sun's cascades. |
| `Render.RayScene` | marker | Choosing what ray tracing sees: objects near the camera, and big ones further away. |
| `Lighting.Shadows.Plan` | marker | Keeping track of which objects cast shadows and which moved. |
| `Lighting.Shadows.Cascades` | marker | Placing the sun's cascades around the camera. |
| `Lighting.SunCascadesRedrawn` | counter | The sun's cascades drawn in full this frame (the others were kept from earlier frames). |
| `Lighting.SunCascadesWaiting` | counter | Far cascades that want a new place but kept the one they have this frame, waiting for their turn to be drawn again (one a frame, so a quick camera move does not draw all four in one frame). |
| `Lighting.LocalLights` | marker | Choosing the lamps in view, and which of their shadows to draw again. |
| `GPU.Shadows` | GPU pass | Drawing the shadows that changed: the GPU's side of all the above. |

What to look for:

- **`Render.Moved` is high every frame** while little seems to move: something keeps changing a lot of objects, often
  a script that sets a position or a material each frame even when it is the same as before, or objects switched on
  and off each frame (then `Render.Moved` equals `Render.Draws`).
- **`Render.StaticDraws` is much lower than `Render.Draws`** in a scene that mostly stands still: tick Static on what
  never moves.
- **`GPU.Shadows` is high every frame** with a still camera: things that cast shadows are moving inside the sun's
  cascades or near shadowed lamps. Small moving things that do not need a shadow can have **Cast Shadows** turned off
  on their Mesh Renderer.

To see how your machine copes with many objects, the built-in **Object Stress Test** (**Debug > New Object Stress
Test**, or `--profile-scene objects` in a profiling run) builds a city of any size, with some objects moving. See
[Built-in test scenes](../tools/test-scenes.md).

    Mantra.Editor --profile-run 300 --profile-scene objects --profile-set objects=50000
    Mantra.Editor --profile-run 300 --profile-scene objects --profile-set moving=5000 --profile-play
    Mantra.Editor --profile-scene objects --benchmark "Benchmark Path"
