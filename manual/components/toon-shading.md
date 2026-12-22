# Toon shading

A scene can be lit in one of two **shading styles**: **Realistic** (the default), where light falls off smoothly over a
surface as it does in the real world, or **Toon**, where light steps into a few flat bands with clean shadow edges, a
tinted shade, flat highlights and an optional rim. Toon is the base of a toon or comic book look; [Ink outlines](ink-outlines.md) add its lines, and [hull outlines](hull-outlines.md) set characters apart with a line of their own.

The style is set in the **Scene Lighting** panel, under **Shading** > **Style**. It reaches every lit surface in the
scene at once: meshes, [custom shaders](custom-shaders.md) and [shader graphs](shader-graphs.md),
[terrain](terrain.md), [grass and trees](foliage.md), [water](water.md), [see-through materials](transparency.md),
particles and what [ray-traced reflections](reflections.md) see. No material or shader needs changing.

Toon follows the same rule as the rest of Mantra's lighting: **it adds no light of its own**. Every band, the shade
included, is a share of a real light, so a scene with no lights is still exactly black.

## How a light is shaded

For each light, Mantra works out how much of it reaches a point (how directly the surface faces it, times its
shadow), then steps that into bands:

- Where the surface faces the light fully, it gets all of the light: the **lit** band.
- With **Bands** above 1, there are steps between lit and shade (with 2, a half-lit band).
- Where the surface turns away from a **directional light** (the sun or moon), or lies in its shadow, it gets the
  **shade**: the light times **Shade Amount**, tinted by **Shade Tint**. That keeps the shaded side colored rather than
  black, as in comic art. Rooms get it too: an [Interior Volume](interior-volume.md) on the building keeps it out.
- **Point and spot lights** band from nothing, without a shade, so a lamp never lights the far side of a wall.

Cast shadows are cut at **Shadow Threshold**, so a soft penumbra becomes a clean edge.

The sun's shadow on Toon surfaces comes straight from its shadow maps with a fixed, light smoothing, whatever
**Soft Shadows** is set to in Settings > Graphics. A soft or ray-traced shadow is grainy, blurred and blended over
frames, and cutting that gives lumpy edges, rounded corners and edges that ripple on moving characters; the steady
shadow keeps corners square and outlines still. So Soft Shadows (and the sun's Source Size) don't change the sun's
shadow on Toon surfaces, and contact shadows are left out there. Point and spot lights keep every shadow method.

> [!TIP]
> How much detail a sun shadow holds depends on the sun's [Shadow Distance](light.md): the shadow maps cover that
> distance, so a shorter one gives finer shadows near the camera (thin limbs, fingers, small steps in a wall). If
> characters' shadows look blobby, try a shorter Shadow Distance.

Ambient light and baked light from [probe volumes](probes.md) are flattened by **Flat Ambient**: at 1, a surface gets
the same ambient light whichever way it faces, so the light's bands alone give it shape.

Light bakes always capture the scene **realistically**, and Toon is applied when the baked light is used. Changing the
style or any Toon setting never needs a rebake.

## Settings

All in the Scene Lighting panel, shown when **Style** is **Toon**. Saved with the scene.

| Setting | Default | Description |
| --- | --- | --- |
| **Style** | Realistic | **Realistic** or **Toon**. |
| **Bands** | 2 | How many lit bands a light steps into, 1 to 4. 1 is lit or shade (two-tone). |
| **Band Softness** | 0.02 | How soft the edges between bands are. 0 is razor sharp. |
| **Shade Amount** | 0.1 | How much of the sun or moon reaches its shade, 0 (black) to 1. |
| **Shade Tint** | blue-grey | The color of the shade. Cool blues and purples read as shadow. |
| **Shadow Threshold** | 0.5 | Where a soft shadow's edge is cut. Lower makes shadows smaller. |
| **Shadow Softness** | 0.05 | How soft that cut edge is. |
| **Highlights** | 0.5 | How bright the flat highlights on smooth surfaces are. 0: none. Rough surfaces (bark, cloth) and the ground never get one; metals get theirs in their own color. |
| **Highlight Size** | 1 | How big the highlights are. They also grow with a material's Roughness. |
| **Rim** | Off | A band of light along the outlines: where a surface ends in front of something farther away or the sky. **Lit Side**: where the sun or moon lights the surface, in its color. **Everywhere**: all around, in the color of the ambient and baked light. The ground never gets one. |
| **Rim Width** | 0.2 | How far in from the outline the rim reaches, as a share of 40 pixels on a 1080-pixel-tall view (0.2: 8 pixels). The same on near and far objects. |
| **Rim Strength** | 0.5 | How bright the rim is. |
| **Flat Ambient** | 0.7 | How flat ambient and baked light is: 0 shades by the way a surface faces (as Realistic does), 1 is one even value. |
| **Falloff Rings** | 0 | Point and spot lights fade with distance in this many flat rings. 0 is smooth. |

The rim follows real outlines, found from the depth the way [Ink outlines](ink-outlines.md) finds them, so a wide
floor seen almost edge-on gets no rim until its far edge. See-through surfaces and water are not in that depth, so on
them the rim goes by the angle the surface is seen at instead.

The ground (terrain and grass) gets the bands and the shade, but no highlights and no rim. The fine detail of a ground
texture would break highlights into flecks, and a rim along every hilltop and ridge would crowd the view.

Toon lighting is brighter on the lit side than Realistic (a lit band is the full light, not a share that falls off
toward the edge), so a scene switched to Toon may want a little less exposure on its [Camera](camera.md).

## One material in another style

A material's **Lighting Style** (in its Shading section, for Lit materials) overrides the scene:

- **Scene** (the default): the scene's style.
- **Realistic**: always realistic, even in a Toon scene. For example, a weapon model kept realistic in a toon world.
- **Toon**: always Toon, with the scene's Toon settings, even in a realistic scene.

For a material with its own number of bands, its own shade color, a painted ramp or hatching, give it a custom shader
that [lights itself](custom-lighting.md), or a shader graph with a [Light Output](shader-graphs.md#lighting-the-surface-yourself):
the built-in **Toon Paint** and **Comic Print** materials do, whatever the scene's style, and the **Toon Graph** and
**Comic Graph** samples make the same looks from nodes.

## Scripting

The style and every Toon setting are properties of the scene's lighting, and a material's style is a property of the
material. Changes show on the next frame.

```csharp
using System.Numerics;
using Mantra.Engine;

// Switches the scene between Realistic and Toon shading with the T key, and keeps this object's own material
// realistic whatever the scene uses.
public class ToonToggle : Component
{
    protected override void Start()
    {
        if (GameObject.GetComponent<MeshRenderer>() is { } renderer)
            renderer.OwnMaterial().LightingStyle = LightingStyle.Realistic;
    }

    protected override void Update()
    {
        if (!Input.WasKeyPressed(KeyCode.T))
            return;

        EnvironmentLighting lighting = Scene.Settings.Lighting;
        lighting.ShadingStyle = lighting.ShadingStyle == ShadingStyle.Toon ? ShadingStyle.Realistic : ShadingStyle.Toon;
        lighting.ToonBands = 2;
        lighting.ToonShadeTint = new Vector3(0.55f, 0.6f, 0.9f);
        lighting.ToonRim = ToonRim.LitSide;
    }
}
```

## Trying it

The built-in test scene **toon** shows the [Mannequin](mannequin.md) standing in a clearing of painted grass, ringed by
forest, with mossy rocks and a campfire. Its settings: `style` (toon or realistic), `night` (a dim moon, the campfire
and a lantern), `ink` (the camera's [Ink outlines](ink-outlines.md), on by default), `shader` (standard, or toon or
comic to dress the Mannequin, the crate and the log in the [custom lighting](custom-lighting.md#built-in-samples)
samples, or toongraph or comicgraph for the same looks made as [shader graphs](shader-graphs.md#lighting-the-surface-yourself)),
`outline` (the width of [hull outlines](hull-outlines.md) around the Mannequin, the crate, the log and the rocks; 0,
the default, draws none), `rim` (off, lit or everywhere), `trees.spacing` and `grass.density`. In the editor, **Debug > New Toon Test** opens it by day; press Play
to see the Mannequin stand in its idle pose. With `mrender`:

<!-- fragment -->
```
mrender toon --set style=toon --set night=true --out night.png
```
