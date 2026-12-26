# Custom lighting

A [custom shader](custom-shaders.md) can light its surface itself. Add a `Light` function next to `Surface`, and
Mantra calls it for each light that reaches a pixel, with the light's direction, color and shadow already worked out,
and adds up what it returns. That is how one material gets its own toon bands, its own shade colors, a painted color
ramp, pen hatching or halftone dots, while the rest of the scene keeps its look.

> For one toon look across a whole scene with no code, use the scene's [Toon shading](toon-shading.md) style instead.
> Custom lighting is for looks that style can't make, or for materials that should differ from it. A
> [shader graph](shader-graphs.md#lighting-the-surface-yourself) can light itself too, with a Light Output node.

## A first Light function

```glsl
[Color] vec3 Color = vec3(0.8, 0.35, 0.2);
[Color] vec3 ShadeColor = vec3(0.4, 0.45, 0.75);

void Surface(SurfaceInput i, inout SurfaceOutput o)
{
    o.baseColor = Color;
}

// Runs once for each light that reaches the pixel: the sun or moon, and every lamp in range.
vec3 Light(LightInput light, LightSurface s)
{
    // Two flat bands: lit, or in shade (the side turned away, and the light's shadows).
    float level = Bands(max(light.nDotL, 0.0) * light.shadow, 1.0, 0.02);

    // The sun and moon leave a tinted share of their light in the shade; a lamp lights nothing on its far side.
    vec3 shade = light.type == LIGHT_TYPE_SUN ? ShadeColor * 0.3 : vec3(0.0);
    return s.baseColor * light.color * mix(shade, vec3(1.0), level);
}
```

`light.color` is scaled so that `s.baseColor * light.color * light.nDotL` is a plain matte surface, so a Light
function only has to say how much of the light the surface takes, and in what color.

## How it works

- **`Light`** runs once for each light that reaches the pixel: every Directional Light (the sun and the moon), and
  every point and spot light in range, on the side facing it and on the side turned away (where its `shadow` is 0).
  Mantra adds up what it returns.
- **`Indirect`**, if the shader has one, runs once after every `Light`, for the light that doesn't come from a light:
  the scene's ambient light, baked light from probe volumes, and reflections. Without one, Mantra adds its own
  (`StandardIndirect` below), so a shader that only has `Light` still gets its ambient light and reflections.
- **Mantra keeps the rest:** which lights reach the pixel, every shadow method (cascades, soft, ray-traced and contact
  shadows; on a [Toon](toon-shading.md) surface the sun's is the steady one Toon cuts), light under water, emission (`o.emission` and the Mesh Renderer's), exposure, [Ink
  outlines](ink-outlines.md), fog and the Scene view's lighting modes.
- **Light is never made up.** With no lights and no ambient light, every input is 0, so the surface stays black, as
  everything in Mantra does, unless the shader adds a constant of its own on purpose. A negative result counts as 0.
- **Its own style.** A shader with a `Light` function ignores the scene's Shading Style and its material's Lighting
  Style: its own function decides. A shader with only an `Indirect` function follows them for the lights.
- **Bakes stay Mantra's.** Light bakes and reflection probe captures light the surface with Mantra's own lighting, so
  changing a `Light` function never needs a rebake, and baked light holds no bands.
- **Every lit pass.** Opaque, Masked and Transparent materials call them, and so do
  [ray-traced reflections](#ray-traced-reflections).

The two functions, their inputs and the helpers below are in `Mantra/Lighting.glsl`, in the `Shaders` folder next to
the editor. Mantra includes it for every shader, as it does `Mantra/Surface.glsl`; add
`#include "Mantra/Lighting.glsl"` too for your code editor's [code completion](custom-shaders.md#code-completion-in-your-code-editor).

## LightInput

One light, at the pixel being lit.

| Field | Type | What it is |
| --- | --- | --- |
| `direction` | `vec3` | From the surface toward the light, normalized. |
| `color` | `vec3` | The light arriving: its color times its brightness, after its distance and cone falloff, scaled so that `baseColor * color * nDotL` is a plain matte surface. Shadows are not in it. |
| `falloff` | `float` | The distance and cone falloff on its own, 1 near a lamp to 0 at its range (always 1 for the sun and moon): for lamps that fade in steps. |
| `shadow` | `float` | 1 lit to 0 in shadow: every shadow method combined. 0 on the side turned away from the light. |
| `nDotL` | `float` | How much the surface faces the light: 1 facing it, 0 edge on, below 0 turned away (not clamped, so light can wrap around). |
| `type` | `int` | `LIGHT_TYPE_SUN` (a Directional Light), `LIGHT_TYPE_POINT` or `LIGHT_TYPE_SPOT`. |
| `isMainSun` | `bool` | The scene's main sun or moon: the first Directional Light with shadows (else the first one). |

## LightSurface

The surface being lit: what `Surface` wrote, ready for lighting. Both functions get it.

| Field | Type | What it is |
| --- | --- | --- |
| `baseColor` | `vec3` | As `Surface` wrote it, times the Mesh Renderer's `Tint`. |
| `metallic`, `roughness` | `float` | As `Surface` wrote them. |
| `occlusion` | `float` | `Surface`'s occlusion (`IndirectInput.occlusion` also has the screen's ambient occlusion). |
| `normal` | `vec3` | In world space, with `Surface`'s normal applied, facing the camera. |
| `viewDirection` | `vec3` | From the surface toward the camera, normalized. |
| `worldPosition` | `vec3` | Where the pixel is in the world. |
| `screenUv` | `vec2` | Where the pixel is on screen: (0, 0) top left, (1, 1) bottom right. |
| `custom` | `vec4` | Whatever `Surface` wrote in `o.custom`: see [Handing data to Light](#handing-data-to-light). |

## Indirect and IndirectInput

```glsl
vec3 Indirect(IndirectInput ind, LightSurface s)
{
    // The ambient and baked light the same from every direction: flat, like a printed shade.
    return s.baseColor * (ind.ambientFlat + ind.bakedFlat) * ind.occlusion + ind.reflection;
}
```

Every color is scaled like `LightInput.color`: `baseColor` times it is what a plain matte surface shows.

| Field | Type | What it is |
| --- | --- | --- |
| `ambient` | `vec3` | The scene's ambient light (sky, gradient or color) arriving at this normal; 0 with none. |
| `ambientFlat` | `vec3` | The same, averaged over every direction: no shading from it at all. |
| `baked` | `vec3` | Light baked into probe volumes (light that bounced around the scene) arriving at this normal; 0 with none. |
| `bakedFlat` | `vec3` | The same, averaged over every direction. |
| `reflection` | `vec3` | What the surface reflects (reflection probes, the sky, screen-space and ray-traced reflections), already weighted by its metallic, its roughness and the angle it is seen at. |
| `occlusion` | `float` | Ambient occlusion: `Surface`'s times the screen's. 1 none, 0 no ambient light. |
| `sunNDotL` | `float` | The main sun's (or moon's) `nDotL` here, to shade or hatch the ambient light to match it; -1 with no sun or moon. |
| `sunShadow` | `float` | The main sun's (or moon's) `shadow` here: 1 lit, 0 in its shadow or turned away. |

Reading `ambientFlat` or `bakedFlat` makes Mantra look the ambient and baked light up a second time, so it costs a
little more than `ambient` and `baked`; a shader that doesn't read them doesn't pay for it.

## Handing data to Light

`Surface` can hand anything to `Light` and `Indirect` in `o.custom`, a `vec4` (0 unless `Surface` sets it). Here a
painted mask pushes parts of the surface into the shade, whatever the light does:

```glsl
[ToolTip("White where the surface is always in shade")]
texture2D ShadeMask;

void Surface(SurfaceInput i, inout SurfaceOutput o)
{
    o.baseColor = vec3(0.8);
    o.custom.x = HasTexture(ShadeMask) ? Sample(ShadeMask, i.uv).r : 0.0;
}

vec3 Light(LightInput light, LightSurface s)
{
    float level = Bands(max(light.nDotL, 0.0) * light.shadow, 2.0, 0.02) * (1.0 - s.custom.x);
    return s.baseColor * light.color * mix(0.15, 1.0, level);
}
```

## Helpers

| Function | What it does |
| --- | --- |
| `Bands(x, steps, softness)` | Turns `x` (0 none of the light, 1 all of it) into `steps` flat bands: 0 where `x` is 0 or less, then equal steps up to 1. `softness` (0 to 0.5) blurs each band's edge; small values look inked. |
| `Ramp(texture, x)` | A gradient texture's color at `x`: left for no light, right for full light. Paint the bands and their colors in the texture. White when the property has no texture. |
| `HalfLambert(nDotL)` | Light wrapped around the far side: 1 facing the light, 0.25 edge on, 0 straight away from it. |
| `ToonSpecular(light, s, size, softness)` | A flat, sharp-edged highlight, 0 to 1: bigger on rougher surfaces, none above roughness 0.85. `size` 1 is about a satin surface's. |
| `Rim(s, width, softness)` | A band along the outline as the camera sees it, 0 to 1, `width` (0 to 1) of the way in from the edge. |
| `StandardLight(light, s)` | What Mantra's own lighting gives for the light: a smooth falloff and a highlight from roughness and metallic, in its shadow. Mix toward it to keep some realism. |
| `ShadowAt(light, position)` | How much of the light reaches another place, 1 lit to 0 in shadow. For use in `Light`: see [The light at another place](#the-light-at-another-place). |
| `SunShadowAt(position)` | The same for the main sun or moon, in `Surface`, `Light` and `Indirect`. |
| `StandardIndirect(ind, s)` | What Mantra adds for the indirect light when a shader has no `Indirect`. |
| `ScreenPixels(screenUv)` | The pixel's place on screen in pixels, as if the screen were 1080 pixels high, so screen patterns keep their size at any resolution. |
| `Hatching(screenUv, darkness, spacing)` | Pen hatching drawn on screen: how much ink covers the pixel, 0 to 1. `darkness` 0 to 1: lines that thicken, then a second set across them past 0.5. `spacing`: pixels between lines (at 1080p). |
| `Halftone(screenUv, darkness, size)` | A printed comic's dots: how much ink covers the pixel, 0 to 1. `darkness` 0 to 1 grows the dots until they merge. `size`: pixels between dots (at 1080p). |

Give properties names of their own: a texture property called `Ramp` hides the `Ramp` helper (the samples call theirs
`RampMap`).

## The light at another place

`light.shadow` is the shadow at the pixel itself. Two helpers ask about a place beside it:

- **`ShadowAt(light, position)`**, in `Light`: how much of that light reaches `position`. On the side turned away from a
  light, `light.shadow` is always 0; ask a little way toward the light instead to learn whether the light gets through
  there. That is how an ear, hair or a leaf glows with the sun behind it: see
  [Light from behind](#light-from-behind).
- **`SunShadowAt(position)`**, in `Surface`, `Light` and `Indirect`: how much of the main sun or moon reaches
  `position`. For light a surface should know about without being in it: whether there is sunlight around a face
  whose eyes are in the shade of its brow, for one. It is 1 when no sun casts shadows.

Both read the shadow maps, so they need no colliders and see everything that casts a shadow. Good to know:

- They are as exact as the shadow maps are. Near the camera, one of the sun's shadow pixels covers about a centimeter,
  farther off more, so very thin parts can come out patchy. Painting the thin places in the mesh's vertex
  colors, and multiplying with that, keeps the glow where it belongs.
- Contact shadows (the [camera](camera.md)'s) are left out, and an object with **Receive Shadows** off always gets 1.
- Each call costs about as much as looking up the light's own shadow. Ask only where the answer matters, as the
  example below does with `light.nDotL < 0.0`.
- `Surface` also runs where nothing is lit (the depth pass and the shadow maps). `SunShadowAt` is 1 there, so use it for
  color, not for what `o.alpha` cuts out.

## Built-in samples

Two built-in shaders light themselves, each with a light gray built-in material, in the Assets panel's **Built-in**
folders. A Mesh Renderer's **Tint** colors the material for that object, so one material can dress a whole character;
for other values, select the shader and click **Make an Editable Copy**, then make materials for it.

**Toon Shader** (material **Toon Paint**): flat bands of light with a tinted shade, a sharp highlight and a rim.

| Field | What it does |
| --- | --- |
| **Color**, **Color Map**, **Roughness** | The surface. Roughness sets the highlight's size (none above 0.85). |
| **Bands** | How many lit bands a light steps into, 1 to 6 (1: lit or shade). |
| **Band Softness** | How soft the edges between bands are (0: razor sharp). |
| **Shade Color**, **Shade Amount** | The tint of the sun's and moon's shade and shadows, and how much of their light still reaches it. |
| **Ramp** | Optional: a gradient texture that replaces Bands, Shade Color and Shade Amount with your own painted bands. |
| **Highlight**, **Highlight Size** | How bright and how big the flat highlight is (0: none). |
| **Rim Width**, **Rim Strength** | A band of light along the outline, on the lit side (0: none). |
| **Flat Ambient** | How much the ambient and baked light is the same from every direction (1: flat). |

**Comic Shader** (material **Comic Print**): flat light and shade with pen hatching drawn over the shade, or
halftone dots, denser where the surface turns away from the sun or moon, so a ball reads as round. The ambient light
is hatched too, so the lines stay dark however bright the sky is. Pair it with the camera's [Ink
outlines](ink-outlines.md).

| Field | What it does |
| --- | --- |
| **Color**, **Color Map**, **Roughness** | The surface. |
| **Shade Color**, **Shade Amount** | As the Toon Shader's. |
| **Edge Softness** | How soft the edge between light and shade is. |
| **Highlight** | How bright the flat highlight is (0: none). |
| **Ink Color**, **Ink Strength** | The lines' or dots' color, and how strong they are (0: none). |
| **Ink Density** | How much of the shade they cover; where the surface turns away from the light the lines cross. |
| **Ink Spacing** | Pixels between lines or dots, as if the screen were 1080 pixels high. |
| **Dots** | Halftone dots in place of hatching lines. |
| **Flat Ambient** | As the Toon Shader's. |

The sample shader graphs **Toon Graph** and **Comic Graph** make the same two looks from nodes, with the same fields
(the Toon Graph's Band Count and Ramp Texture are the Toon Shader's Bands and Ramp); see
[Shader graphs](shader-graphs.md#lighting-the-surface-yourself).

The test scene **toon** dresses the [Mannequin](mannequin.md), the crate and the log in either sample, tinted to
their own colors, with its `shader` setting (standard, toon or comic, or toongraph or comicgraph for the graphs):

<!-- fragment -->
```
mrender toon --set shader=comic --out comic.png
```

## Ray-traced reflections

With Hybrid or Ray Traced reflections, a mirror or water shows the surface lit by its own `Light` and `Indirect`, with
the same limits as every reflection ray (see [Custom shaders](custom-shaders.md#ray-traced-reflections-and-light-bakes)):
shadows from the sun at Medium ray quality and up, lamps only at High, and `screenUv` is the middle of the screen. A
reflection has no place on screen to draw lines at, so there `Hatching` and `Halftone` give the share of ink the lines
or dots would cover: an even tone of the same darkness.

## How costly is it?

Select the shader: Properties shows its **cost per light at each pixel** for `Light` and its **cost per pixel** for
`Indirect`, beside the cost of `Surface`. `Light` runs once for every light that reaches a pixel, so a pixel lit by the
sun and three lamps runs it four times: keep it short. Mantra's own lighting costs about the same as `StandardLight`.

## Examples

### Half toon, half realistic

Blends the bands toward Mantra's own lighting, so a prop keeps a little of its real highlight and falloff.

```glsl
[Color] vec3 Color = vec3(0.6, 0.6, 0.65);

[Range(0, 1)] [ToolTip("0: toon bands, 1: Mantra's own lighting")]
float Realism = 0.3;

void Surface(SurfaceInput i, inout SurfaceOutput o)
{
    o.baseColor = Color;
    o.roughness = 0.35;
    o.metallic = 0.8;
}

vec3 Light(LightInput light, LightSurface s)
{
    float level = Bands(max(light.nDotL, 0.0) * light.shadow, 3.0, 0.02);
    vec3 toon = s.baseColor * light.color * level + vec3(ToonSpecular(light, s, 1.0, 0.02)) * light.color * level;
    return mix(toon, StandardLight(light, s), Realism);
}
```

### Soft light that wraps around

For soft materials, cloth or skin, light wraps around the far side so nothing turned away goes fully dark. The shadow
is 0 on the side turned away, so it only counts where the surface faces the light.

```glsl
[Color] vec3 Color = vec3(0.85, 0.65, 0.55);
[Color] vec3 WrapTint = vec3(1.0, 0.45, 0.35);

void Surface(SurfaceInput i, inout SurfaceOutput o)
{
    o.baseColor = Color;
}

vec3 Light(LightInput light, LightSurface s)
{
    float shadow = light.nDotL > 0.0 ? light.shadow : 1.0;
    float wrapped = HalfLambert(light.nDotL) * shadow;
    float direct = max(light.nDotL, 0.0) * shadow;
    vec3 tint = mix(WrapTint, vec3(1.0), direct);   // warmer where the light only wraps
    return s.baseColor * light.color * wrapped * tint * 1.6;
}
```

### Light from behind

Ears, hair, leaves and paper glow when the light is behind them. `ShadowAt` looks from `Thickness` meters toward the light: what
is thinner than that has its lit side there, so the light comes through; what is thicker is still in its own shadow, and stays dark.

```glsl
[Color] vec3 Color = vec3(0.8, 0.6, 0.5);
[Color] [ToolTip("The light's color once it came through")]
vec3 ThroughColor = vec3(1.0, 0.25, 0.1);

[Range(0.002, 0.1)] [ToolTip("The thickest part the light comes through, in meters")]
float Thickness = 0.015;

void Surface(SurfaceInput i, inout SurfaceOutput o)
{
    o.baseColor = Color;
}

vec3 Light(LightInput light, LightSurface s)
{
    vec3 result = StandardLight(light, s);
    if (light.nDotL < 0.0)
    {
        float through = ShadowAt(light, s.worldPosition + light.direction * Thickness);
        result += s.baseColor * ThroughColor * light.color * -light.nDotL * through * 0.5;
    }
    return result;
}
```

### Lamplight with hard-edged rings

`light.falloff` holds a lamp's fade toward its range on its own, so a shader can step it: the pool of lamplight gets
hard edges in rings, while the light still dims with distance as Mantra's does.

```glsl
[Range(1, 8)] int Rings = 3;

void Surface(SurfaceInput i, inout SurfaceOutput o)
{
    o.baseColor = vec3(0.75);
}

vec3 Light(LightInput light, LightSurface s)
{
    float level = Bands(max(light.nDotL, 0.0) * light.shadow, 2.0, 0.02);
    vec3 color = light.color;
    if (light.type != LIGHT_TYPE_SUN && light.falloff > 0.0)
        color *= Bands(light.falloff, float(Rings), 0.01) / light.falloff;
    return s.baseColor * color * level;
}
```
