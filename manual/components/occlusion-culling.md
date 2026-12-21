# Occlusion culling

A camera only needs to draw what it can see. Things outside its view are already left out, but a forest on the far
side of a hill is inside the view and still costs every tree, even though the hill hides all of it. **Occlusion
culling** finds what is wholly hidden behind something else and leaves it out before it is drawn.

It is on for every camera, with nothing to set up. Turning it off never changes the picture: only what could not be
seen is left out, so the only difference is how long a frame takes.

## What it covers

Mantra builds occlusion culling in steps. Today:

- **The terrain hides painted foliage.** Trees, bushes, rocks and grass from [foliage layers](foliage.md) that are
  wholly behind a hill, a ridge or a mountain are not drawn. This is where it helps most: a forest behind a mountain
  can be thousands of trees, each with thousands of triangles.
- **The terrain hides objects.** Mesh Renderers (houses, props, rocks you placed), the levels of
  [LOD Groups](level-of-detail.md), [hull outlines](hull-outlines.md) and see-through objects behind the terrain are
  not drawn either. A hull outline counts its width, so one peeking over a hill is kept.

Not yet: things hidden behind something other than the terrain (a building, a wall, a big rock). Those are drawn as
before.

Objects whose material's shader moves its vertices (a [custom shader](custom-shaders.md) or
[shader graph](shader-graphs.md) with a Vertex Offset) are never left out: they can reach outside the box Mantra
checks.

Shadows are not affected. A tree hidden behind a hill can still throw a shadow onto the slope you see, so every shadow
caster is kept.

## How it works

Each frame the camera draws the terrain first, on its own, into the depth buffer (how far away each pixel is). From
that, the GPU builds smaller and smaller copies of the depth, each pixel holding the farthest of the four below it.
Before anything else is drawn, each plant's and each object's box is checked against the copy where the box covers
only a few pixels: when the terrain in all of them is nearer than the nearest point of the box, nothing of it can
show, and it is left out. The rest of the frame (the objects and the foliage that passed) is drawn on top of that
terrain. The checks all run on the GPU, so the CPU does no more work than before, and the number of draw calls stays
the same.

The check is careful on purpose: a plant is kept when any of it might show, so nothing pops in at the crest of a hill.
A plant's box includes how far its top can sway in the wind.

## The camera setting

The Camera's **Occlusion Culling** box turns it on or off for that camera (on by default, also in scenes saved before
it existed). There is little reason to turn it off: its cost is building the depth copies, about the cost of a screen
effect, and in a scene with no terrain it does nothing at all. Turn it off to compare speeds, or if you suspect it of
leaving out something it should not.

Scripts set it like any other camera property; see [the example](#turning-it-off-to-compare) below.

Light and reflection probe bakes always draw everything.

## In the Scene view

The Scene view's toolbar has an **Occlusion** menu:

- **On** (the default): the Scene view leaves out what is hidden, like the game.
- **Off**: everything in view is drawn.
- **Frozen**: keeps what the view saw when you picked it. Fly the view somewhere else, over the hill or around it,
  and what was hidden stays missing, so you can see what occlusion culling left out.

## Seeing what it saves

The Game view's **Stats** show a **Hidden** line while it is on: the objects, plants and grass it left out in the
last frame.

The [profiler](../editor/big-scenes.md#reading-the-profiler) shows it in the counters **Occlusion.Objects** (object
draws left out), **Occlusion.Plants** (painted plants left out) and **Occlusion.Grass** (grass plants left out), and
in the GPU passes **GPU.Occlusion.Pyramid** (building the depth copies) and **GPU.Occlusion.Meshes** (checking the
objects). Compare **Foliage.Instances** and **Foliage.Triangles** with Occlusion Culling on and off.

The built-in `occlusion` [test scene](../tools/test-scenes.md) (**Debug > New Occlusion Test** in the editor) stands
the camera in a meadow before a ridge with a forested valley behind it, with props on both sides. [mrender](../tools/render.md) can render any
scene with `--occlusion off`, or `--occlusion count` to draw everything but still count what would be left out:

    mrender occlusion --occlusion count

## Examples

### Turning it off to compare

```csharp
using Mantra.Engine;

// Press O to switch the camera's occlusion culling off and on, and compare the frame time in the Game view's Stats.
public class OcclusionToggle : Component
{
    private Camera? _camera;

    protected override void Awake() => _camera = GameObject.GetComponent<Camera>();

    protected override void Update()
    {
        if (_camera is not null && Input.WasKeyPressed(KeyCode.O))
        {
            _camera.OcclusionCulling = !_camera.OcclusionCulling;
            Debug.Log($"Occlusion culling {(_camera.OcclusionCulling ? "on" : "off")}");
        }
    }
}
```
