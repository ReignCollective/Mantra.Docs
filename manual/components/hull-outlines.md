# Hull outlines

A **hull outline** is a line a material draws around every mesh that uses it: the mesh is drawn a second time, a little
fatter and in the outline color, and only its far side shows, as a rim around the mesh. It is a material setting, so
it needs no camera effect, and it works with every kind of material: the standard one, [custom
shaders](custom-shaders.md) and [shader graphs](shader-graphs.md). It is off by default.

Hull outlines suit what should stand out from the world: characters, weapons, things to pick up. Where
[Ink outlines](ink-outlines.md) draw lines over everything the camera sees, from its depth and normals, a hull outline
belongs to its object:

- It is even and unbroken all the way around, whatever is behind the object, even the sky or a wall right behind it.
- It sits outside the object's own edge, so the object keeps its whole look inside the line.
- Where one part of an object is in front of another (an arm across the body), the near part is outlined against the
  far one.
- Each object picks its own width and color.

Both can be used together: Ink outlines for the world's creases, hull outlines to set the characters apart.

## Settings

In the [material inspector](materials.md#shading)'s **Shading** section, for opaque materials. Saved in the `.mat`
file.

| Property | Inspector | Default | Description |
| --- | --- | --- | --- |
| `Outline` | **Outline** | `Off` | **Off**: none. **Hull**: the mesh draws a hull outline. |
| `OutlineWidth` | **Outline Width** | `3` | How wide the line is, in pixels on a view 1080 pixels tall, 0 to 64. It scales with the view's height, so it looks the same on any screen, and it stays the same width near and far unless it shrinks (below). |
| `OutlineShrinkStart` | **Outline Shrink Start** | `0` | Meters from the camera: nearer than this the outline is its full width. |
| `OutlineShrinkEnd` | **Outline Shrink End** | `0` | Meters from the camera where the outline has shrunk to nothing: between the start and this, its width goes down evenly, so a character far away doesn't turn into a dark blob. 0 (or any distance not past the start): it never shrinks. |
| `OutlineColor` | **Outline Color** | black | The line's color (linear RGB, 0 to 1), shown as it is: no light shades it and the camera's exposure doesn't change it, so a black line stays black by day and by night. Fog fades it like any surface. |

## How it works

The second drawing of the mesh moves every vertex out on screen along its normal, by the outline's width in pixels.
At hard edges, like a crate's corners, a mesh's faces each have their own normals there, and moved apart they would
leave gaps in the line; so the outline uses normals smoothed across those edges, made once for each mesh the first time
it is drawn with an outline. The side of the hull that faces the camera is left out, triangle by triangle, so only the
rim behind the object shows. The hull is also pushed back from the camera a little, so it doesn't come through the
object's own surface where that surface is thin.

A skinned mesh's outline bends with it: the [Mannequin](mannequin.md) and any character with a skeleton keep their
outline through every pose and blend shape.

Good to know:

- **Closed meshes** outline best. A flat sheet, like a single plane or a leaf card, has no far side to show, so it
  draws no outline.
- **Opaque materials only.** Cut-out and see-through materials draw none, and neither does an object faded with its
  Mesh Renderer's **Alpha**.
- **Mesh only.** The outline follows the mesh as it is, without a custom shader's **Vertex Offset**, so a waving flag's
  outline doesn't wave.
- **Sharp corners** draw the line a little thinner along their edges than around curves, since the smoothed normals
  there point out at an angle.
- It is drawn in the view only: not in shadows, water reflections, ray-traced reflections or light bakes.

**What it costs.** Each outlined object is drawn once more in the depth pass and once more in the lit pass, with a
shader far simpler than a lit surface's. Outlined objects that share a mesh draw their outlines together in one
instanced draw. Making the smoothed copy of a mesh takes a moment the first time; a skinned mesh's outline is bent each
time the mesh is.

## Scripting

The settings are properties of the [material](materials.md). Changes show on the next frame.

```csharp
using System.Numerics;
using Mantra.Engine;

// Outlines the object the player looks at in yellow, and takes the outline away again when they look elsewhere.
public class HighlightOnLook : Component
{
    private Material? _own;

    public bool Highlighted
    {
        set
        {
            if (GameObject.GetComponent<MeshRenderer>() is not { } renderer)
                return;

            _own ??= renderer.OwnMaterial();
            _own.Outline = value ? OutlineMode.Hull : OutlineMode.Off;
            _own.OutlineWidth = 4f;
            _own.OutlineColor = new Vector3(1f, 0.8f, 0.1f);
        }
    }
}
```

## Trying it

The built-in test scene **toon**'s `outline` setting outlines the Mannequin, the crate, the log and the rocks, this
many pixels wide (0, the default, draws none). In the editor, **Debug > New Toon Test** opens the scene without them:
set **Outline** to **Hull** on a material to try it there. With `mrender`:

<!-- fragment -->
```
mrender toon --set outline=4 --out outlines.png
```
