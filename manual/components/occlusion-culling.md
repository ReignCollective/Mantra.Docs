# Occlusion culling

A camera only needs to draw what it can see. Things outside its view are already left out, but a forest on the far
side of a hill, or the furniture of the rooms behind a wall, is inside the view and still costs every triangle, even
though nothing of it shows. **Occlusion culling** finds what is wholly hidden behind something else and leaves it out
before it is drawn.

It is on for every camera, with nothing to set up. Turning it off never changes the picture: only what could not be
seen is left out, so the only difference is how long a frame takes.

## What it covers

- **What can hide things:** the terrain, and every opaque or cut-out object: Mesh Renderers, the levels of
  [LOD Groups](level-of-detail.md), buildings, walls, big rocks. A hill hides a forest, a house hides the yard behind
  it, a wall hides the next room.
- **What can be hidden:** painted trees, bushes, rocks and grass from [foliage layers](foliage.md), Mesh Renderers,
  LOD Group levels, [hull outlines](hull-outlines.md) and see-through objects. A hull outline counts its width, so one
  peeking over a hill is kept.
- **Hidden lamps:** a point or spot light whose whole reach is behind something (a lamp in the next room, a street
  lamp on the far side of a block) lights nothing you can see, so the lit pass skips it. While it stays hidden, its
  shadow is not redrawn either, even if something moves near it, and other lamps get shadow map room first.
- **Hidden ground:** the terrain is always drawn into the depth buffer first (it is what hides the most), but the part
  of it behind a ridge is then left out of the lit pass, which shades the picture. The far side of a hill costs almost
  nothing.
- **Trees in a ridge's shadow:** a painted tree or rock that stands wholly in the sun's shadow of the terrain, or of
  objects that stand still, is left out of the sun's shadow maps. Its own shadow could only fall where it is dark
  already, so the shadows look exactly the same. This saves the most at sunrise and sunset in hilly worlds, when long
  shadows cover whole valleys.

Painted foliage never hides anything: leaves are full of small gaps, so a tree rarely covers what is behind it
completely. See-through objects never hide anything either.

Objects whose material's shader moves its vertices (a [custom shader](custom-shaders.md) or
[shader graph](shader-graphs.md) with a Vertex Offset) are never left out: they can reach outside the box Mantra
checks.

Being hidden from the camera never removes a shadow. A tree hidden behind a hill can still throw a shadow onto the slope
you see, so it keeps its shadow. A tree is only left out of a shadow map when it stands in the shadow of something
that never moves, as seen from the sun. That check needs the shadow map to keep its unmoving part from an earlier frame,
so it starts a frame after the camera or the sun stops moving enough to redraw that part. Objects other than painted
plants keep their shadows.

A hidden lamp's light comes back in the very frame it shows. Its shadow is found out a frame or two later, so if
something near it moved while it was hidden, the shadow can lag that long when it comes into view.

## How it works

Each frame starts with what hides the most: the terrain, and the objects that were visible in the frame before. They
are drawn into the depth buffer (how far away each pixel is), and from it the GPU builds smaller and smaller copies of
the depth, each pixel holding the farthest of the four below it. Then every plant and every object in view is checked
against the copy where its box covers only a few pixels: when what was drawn there is nearer than the nearest point
of the box everywhere, nothing of it can show, and it is left out. What passes and was not drawn yet is drawn next,
and the frame goes on as usual. Each object's result is kept for the next frame.

Because every object is checked in the frame itself, nothing pops in: something that comes into view (you turn round
a corner, the camera cuts to another place, a door opens) is drawn in the same frame. The first frame after a cut
only takes a little longer, since nothing from the frame before helps.

The check is careful on purpose: something is kept when any of it might show, so nothing flickers at the edge of a
wall or the crest of a hill. A plant's box includes how far its top can sway in the wind. The checks all run on the
GPU, so the CPU does no more work than before, and the number of draw calls stays about the same.

## The camera setting

The Camera's **Occlusion Culling** box turns it on or off for that camera (on by default, also in scenes saved before
it existed). There is little reason to turn it off: its cost is building the depth copies and checking the boxes,
about the cost of a screen effect. Turn it off to compare speeds, or if you suspect it of leaving out something it
should not.

Scripts set it like any other camera property; see [the example](#turning-it-off-to-compare) below.

Light and reflection probe bakes always draw everything.

## In the Scene view

The Scene view's toolbar has an **Occlusion** menu:

- **On** (the default): the Scene view leaves out what is hidden, like the game.
- **Off**: everything in view is drawn.
- **Frozen**: keeps what the view saw when you picked it. Fly the view somewhere else, over the hill or around it,
  and what was hidden stays missing, so you can see what occlusion culling left out. The objects left out are outlined
  in red.
- **Show Hidden**: culls as usual and outlines in red the box of every object it left out (painted plants and grass
  are only counted, there are too many to outline). The outlines show through whatever hides them.
- **Show Depth**: shows what the objects were checked against instead of the picture: the depth of what was drawn
  first (the terrain and what was visible the frame before), in blocks of 8 by 8 pixels, brighter where it is nearer,
  dark blue where nothing was drawn. An object is left out when the blocks under it are all nearer than it. The objects
  left out are outlined in red too.

## Seeing what it saves

The Game view's **Stats** show a **Hidden** line while it is on: the objects, plants, grass, lights, ground patches and
plant shadows it left out in the last frame.

The [profiler](../editor/big-scenes.md#reading-the-profiler) shows it in the counters **Occlusion.Objects** (object
draws left out), **Occlusion.Plants** (painted plants left out) and **Occlusion.Grass** (grass plants left out) and
**Occlusion.Lights** (point and spot lights left out), **Occlusion.TerrainPatches** (pieces of ground, 32 by 32 squares
each, left out of the lit pass) and **Occlusion.ShadowPlants** (painted plants left out of the sun's shadow maps, once per
plant and shadow map). The GPU passes are **GPU.Occlusion.Pyramid** (building the depth copies),
**GPU.Occlusion.Meshes** (checking the objects), **GPU.Occlusion.Lights** (checking the lights) and
**GPU.Occlusion.Terrain** (checking the ground). Compare **Foliage.Instances**, **Foliage.Triangles**,
**Foliage.ShadowTriangles** and **GPU.Terrain.Forward** with Occlusion Culling on and off.

The built-in `occlusion` [test scene](../tools/test-scenes.md) (**Debug > New Occlusion Test** in the editor) stands
the camera in a meadow before a ridge with a forested valley behind it, with props on both sides, and huts in the
meadow that hide what stands behind them. [mrender](../tools/render.md) can render any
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
