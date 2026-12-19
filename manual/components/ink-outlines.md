# Ink outlines

**Ink Outlines** is a [Camera](camera.md) effect that draws ink lines along the outlines and creases of what the
camera sees: the other half of a comic book or toon look, with [Toon shading](toon-shading.md). It is off by default.
Turn it on in the camera's **Effects** foldout, with **Ink Outlines**.

Lines go where:

- **Outlines**: a surface stands in front of something farther away, or in front of the sky. An arm in front of the
  body is outlined too, when the gap between them is big enough (see **Depth Sensitivity**). A flat floor never gets
  lines inside it, however steeply it is seen.
- **Creases**: a surface turns sharply, like the edges of a crate or the faces of a rock (see **Crease Angle**).

A line is always drawn on the nearer surface, just inside its edge, so lines lie on objects, never on the sky.
Lines are found from the depth and normals that every frame already draws for the opaque surfaces, so their cost does
not grow with the number of objects.

Ink goes on before anything see-through is drawn, so glass, water and smoke cover the lines behind them, and the fog
fades lines with distance as it fades the surfaces. Lines are not drawn in water reflections or in light bakes.

Ink only ever darkens: **Ink Color** multiplies the surface under a line. Black draws black lines, and a dark grey or
brown darkens the surface's own color instead, for softer, painted lines. A scene with no light stays black.

For an even line of its own around a character or an object to pick up, whatever is behind it, give its material a
[hull outline](hull-outlines.md). The two work together.

## Camera settings

In the camera's **Effects** foldout, shown while **Ink Outlines** is on. Saved with the scene.

| Property | Inspector | Default | Description |
| --- | --- | --- | --- |
| `InkOutlines` | **Ink Outlines** | `false` | Draws the lines. |
| `InkWidth` | **Ink Width** | `3` | How wide the lines are, in pixels on a view 1080 pixels tall. It scales with the view's height, so lines look the same on any screen. |
| `InkColor` | **Ink Color** | black | Multiplies the surface under a line (linear RGB, 0 to 1). |
| `InkBoldWidth` | **Bold Width** | `2` | How many times wider the lines of materials with **Ink** set to **Bold** are. |
| `InkCreases` | **Creases** | `1` | How strong the crease lines are, 0 (outlines only) to 1. |
| `InkCreaseAngle` | **Crease Angle** | `45` | The smallest turn of a surface, in degrees, that draws a crease line. Lower draws more of them. |
| `InkDepthSensitivity` | **Depth Sensitivity** | `0.5` | How small a gap in depth draws an outline, 0 to 1. Higher outlines an arm in front of a body; lower outlines only whole objects against what is far behind them. |
| `InkFadeStart` | **Ink Fade Start** | `40` | The distance, in meters, where lines start to thin and fade (or to shrink, with **Ink Shrink**). |
| `InkFadeEnd` | **Ink Fade End** | `150` | The distance, in meters, beyond which no lines are drawn, so a forest far away does not turn into a smudge of ink. |
| `InkShrink` | **Ink Shrink** | `false` | How lines go away with distance. Off: from **Ink Fade Start** they thin to half their width and fade out by **Ink Fade End**. On: they shrink evenly from their full width at the start to nothing at the end, and get lighter only once they are thinner than a pixel, so a far object keeps a fine line rather than a faint thick one. |

The Scene view draws the game camera's effects, so it shows the lines too while the game camera has them on.

## Which lines a surface draws

Each [material](materials.md) picks its lines with **Ink**, in its Shading section (opaque and cut-out materials; a
see-through material is drawn over the lines):

| Ink | Lines |
| --- | --- |
| **Off** | None. The built-in grass and flowers use it: every blade outlined would be noise. |
| **Outline** | Its outline only, against the sky and against other surfaces that draw lines. |
| **Outline and Creases** | Its outline and its creases. The default. |
| **Bold** | Outline and creases, **Bold Width** times as wide. Makes characters stand out from the world. |

A [terrain](terrain.md) has its own **Ink** (default **Outline**): hills against the sky and against what is behind
them, without crease lines. Grass does not outline the ground under it, so a meadow does not speckle the ground with
ink. The built-in trees draw outlines and creases.

## Anti-aliasing

Lines are drawn before anti-aliasing, so **TAA**, **FXAA** and **SMAA** smooth them like every other edge. With MSAA,
their inner edges are softened by the effect itself; with no anti-aliasing they are crisp and stepped.

## Scripting

The settings are properties of the [Camera](camera.md), and a material's lines are a property of the material. Changes
show on the next frame.

```csharp
using System.Numerics;
using Mantra.Engine;

// Thicker, brown ink while the player holds the Interact action (a cutscene look); this object's own material draws
// bold lines.
public class InkForCutscenes : Component
{
    public Camera? Camera { get; set; }

    protected override void Start()
    {
        if (GameObject.GetComponent<MeshRenderer>() is { } renderer)
            renderer.OwnMaterial().Ink = InkLines.Bold;
    }

    protected override void Update()
    {
        if (Camera is null)
            return;

        bool held = Input.Action("Interact").IsPressed;
        Camera.InkOutlines = true;
        Camera.InkWidth = held ? 5f : 3f;
        Camera.InkColor = held ? new Vector3(0.15f, 0.08f, 0.03f) : Vector3.Zero;
    }
}
```

## Trying it

The built-in test scene **toon** has Ink Outlines on. In the editor, **Debug > New Toon Test** opens it; turn the Main
Camera's Ink Outlines off and on to compare. With `mrender`, its `ink` setting turns them off:

<!-- fragment -->
```
mrender toon --set ink=false --out no-ink.png
```
