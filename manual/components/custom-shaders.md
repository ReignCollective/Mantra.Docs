# Custom shaders

A custom shader is a short piece of GLSL that says what a surface looks like at each pixel: rust that grows in
patches, moss on the tops of rocks, lines that scroll up a hologram, metal that burns away, jelly that wobbles. Mantra
does the rest. It lights the surface with every light, shadow, baked light, reflection and fog the scene has, exactly
as it lights a standard material, or the shader [lights it itself](custom-lighting.md) for toon bands, painted ramps
or hatching.

A shader is a `.shader` file in the project. A [material](materials.md) uses it by picking it in its **Shader**
field. The material then shows the shader's own fields, so many materials can share one shader with different
values.

> Custom shaders draw opaque, Masked (cut-out) and Transparent materials on Mesh Renderers, with shadows that follow
> the shader; ray-traced reflections and light bakes show them too, and game builds ship them compiled. To make a
> shader from nodes instead of code, see [Shader graphs](shader-graphs.md).

## Making a shader

1. In the Assets panel, right-click a folder and pick **Create > Shader**. The new file is a working starter shader.
2. Select it. Properties shows whether it compiles, the fields it gives its materials, and **Edit Code**, which
   opens it in your code editor (Settings > Script Editor picks which one).
3. Click **Create Material** to make a material next to the shader that uses it. Drag the material onto an object.

Every time you save the file, the shader compiles again in the background and every object using it changes within
a fraction of a second, in every view, also while playing. If the new code has an error, the objects keep their last
working look, and the error goes to the Console with the file and line: double-click it to open the code editor
there. The shader's Properties view lists the errors too, with **Go to Error**.

A shader that has never compiled (it had an error from the start) has no last working look, so its objects draw in
flat **magenta**, which is hard to miss. That happens in the editor and in Development builds; a Release build draws
them with their material's standard look. A shader file that is missing altogether draws the standard look too, as a
missing texture reads white.

The editor keeps each shader's last compiled build in the project's `Library/ShaderCache`, so the next time you open
the project, shaders draw at once instead of compiling again (and the ray-traced passes too).

## What a shader looks like

```glsl
// Properties: values each material sets, shown as fields in the material's Properties.
[Color] [ToolTip("The bare metal's color")]
vec3 MetalColor = vec3(0.56, 0.57, 0.58);

[Range(0, 1)] [ToolTip("How much of the surface has rusted")]
float Rust = 0.45;

[Label("Rust Mask")]
texture2D RustMask;

void Surface(SurfaceInput i, inout SurfaceOutput o)
{
    float n = HasTexture(RustMask) ? Sample(RustMask, i.uv).r : FractalNoise(i.worldPosition * 3.0, 5);
    float mask = smoothstep(0.5 - 0.04, 0.5 + 0.04, n + Rust - 0.5);

    o.baseColor = mix(MetalColor, vec3(0.3, 0.11, 0.04), mask);
    o.metallic = 1.0 - mask;
    o.roughness = mix(0.3, 0.9, mask);
}
```

A shader has two parts:

- **Properties** at the top level: the values each material sets.
- **`void Surface(SurfaceInput i, inout SurfaceOutput o)`**: runs for every pixel of the surface. `i` says where the
  pixel is; fill in `o` with what the surface is made of there. Fields you leave alone keep their defaults.

A shader can also have a **`vec3 VertexOffset(VertexInput v)`** that moves the mesh's vertices: see
[Moving vertices](#moving-vertices). And it can light its surface itself, with a **`vec3 Light(LightInput light,
LightSurface s)`** that Mantra runs for each light, and an optional **`vec3 Indirect(IndirectInput ind,
LightSurface s)`** for ambient light and reflections: see [Custom lighting](custom-lighting.md).

A shader can also paint the Images of a UI, with a **`void Image(ImageInput i, inout vec4 color)`** beside `Surface` or in
place of it: see [Painting UI Images with a shader](ui-image-shaders.md).

You can add your own functions, constants and `#include` files, like any GLSL: see [Shared code](#shared-code).

### SurfaceInput

| Field | Type | What it is |
| --- | --- | --- |
| `uv` | `vec2` | The mesh's texture coordinates, with the material's **Tiling** and **Offset**. |
| `meshUv` | `vec2` | The mesh's texture coordinates as they are. |
| `screenUv` | `vec2` | Where the pixel is on screen: (0, 0) top-left, (1, 1) bottom-right. |
| `worldPosition` | `vec3` | The pixel's position in the world, in meters. |
| `worldNormal` | `vec3` | The mesh's smooth normal, turned toward the camera. |
| `worldTangent` | `vec4` | xyz: the mesh's tangent (0 if it has none), w: the bitangent's sign. |
| `viewDirection` | `vec3` | From the surface toward the camera, normalized. |
| `vertexColor` | `vec3` | The mesh's vertex colors, linear (white if it has none). |
| `vertexAlpha` | `float` | The vertex colors' alpha, 0 to 1 (1 if the mesh has none): a fourth number to paint, next to the color's three. |
| `time` | `float` | Seconds: the game's time while playing. In the editor it keeps running, so moving shaders move. |
| `isFrontFace` | `bool` | True when the camera sees the side the mesh's normals point to. |
| `cameraPosition` | `vec3` | Where the camera is, in the world. |
| `viewPosition` | `vec3` | Where the surface is seen from: the camera, or, while drawing shadows, the light (the sun far along its direction). Use it for things that turn to face the viewer, so their shadows turn to face the light. |
| `objectOrigin` | `vec3` | Where the object is: its Transform's position in the world. The same for every pixel of it. |
| `objectToWorld` | `mat3` | The object's rotation and scale: its X, Y and Z axes in the world. `objectToWorld * d` turns a direction in the object's own space into the world's; the length of a column is the object's scale along that axis. |

Reading `objectOrigin` or `objectToWorld` gives the shader its own vertex shader, which hands them to the pixels (a
little more work per vertex).

### SurfaceOutput

| Field | Type | Default | What it is |
| --- | --- | --- | --- |
| `baseColor` | `vec3` | white | Linear color, 0 to 1. Multiplied by the object's Mesh Renderer `Tint`. |
| `alpha` | `float` | `1` | With the material's **Alpha Mode** set to Masked, pixels below its **Alpha Cutoff** are cut out. With Transparent, how solid the surface is: 0 clear, 1 solid. The material's own Alpha is not applied on top. |
| `metallic` | `float` | `0` | 0 for plastic, stone, wood and paint; 1 for bare metal. |
| `roughness` | `float` | `0.6` | 0 is a mirror, 1 is matte. |
| `normal` | `vec3` | `(0, 0, 1)` | Tangent space, like a normal map's: `(0, 0, 1)` is the mesh's own normal. Use `UnpackNormal` on a normal map's color. |
| `occlusion` | `float` | `1` | Ambient occlusion: 1 none, 0 no ambient light reaches it. |
| `emission` | `vec3` | `0` | Light the surface gives off: color times nits, like a material's emission. |
| `custom` | `vec4` | `0` | Anything for the shader's own [Light and Indirect functions](custom-lighting.md#handing-data-to-light). Mantra doesn't read it. |

## See-through and cut-out shaders

The material's **Alpha Mode** decides what `o.alpha` does, as with a standard material:

- **Opaque:** alpha is ignored.
- **Masked:** pixels whose alpha is below the material's **Alpha Cutoff** are cut out, in the view and in the shadow
  (the Dissolving Metal sample burns holes into its shadow too).
- **Transparent:** the surface is see-through by its alpha, with the material's **Blend** (Normal, Additive or
  Multiply), **Refraction**, **Two Sided** and sort settings, exactly like a standard see-through material. A Normal
  one casts a dithered shadow as solid as its alpha; Additive and Multiply ones cast none.

With **Fade Edges Into Ground** on (Opaque or Masked), the mesh's own corner fades cut it away too, as with a
standard material (see [Soft edges](spline-mesh.md#soft-edges)). The material's **Translucency**, **Translucency Color**
and **Crown Depth** work too (see [Light through cloth and leaves](materials.md#light-through-cloth-and-leaves)), except
that a shader with its own [Light function](custom-lighting.md) decides itself how light behind the surface shows.

`Surface` runs the same way in every case, so one shader can make an opaque material and a see-through one.

## Moving vertices

Add a `VertexOffset` function to move each vertex of the mesh before it is drawn: flags that wave, grass that sways,
jelly that wobbles. It returns how far to move the vertex, in meters, in world space:

```glsl
[Range(0, 0.3)] float Wobble = 0.06;

vec3 VertexOffset(VertexInput v)
{
    float wave = sin(v.objectPosition.y * 5.0 + v.time * 2.0);
    return normalize(v.worldNormal) * wave * Wobble;   // in and out along the surface
}
```

The moved surface is used everywhere: in the view, in its shadow, in the depth the screen effects read, and in the
motion vectors, so motion blur and TAA follow the movement.

### VertexInput

| Field | Type | What it is |
| --- | --- | --- |
| `worldPosition` | `vec3` | The vertex's position in the world before the offset, in meters. |
| `worldNormal` | `vec3` | The mesh's normal in the world (not normalized when the object is scaled unevenly). |
| `objectPosition` | `vec3` | The vertex in the mesh's own space: the same wherever the object is, so patterns stick to it. |
| `uv` | `vec2` | The mesh's texture coordinates as they are. |
| `vertexColor` | `vec3` | The mesh's vertex colors, linear (white if it has none): good for painting where a mesh may move. |
| `vertexAlpha` | `float` | The vertex colors' alpha, 0 to 1 (1 if the mesh has none). |
| `time` | `float` | Seconds, the same clock as `SurfaceInput.time`. |
| `cameraPosition` | `vec3` | Where the camera is, in the world. |
| `viewPosition` | `vec3` | Where the vertex is seen from: the camera, or the light while drawing shadows (as `SurfaceInput.viewPosition`). |
| `objectOrigin` | `vec3` | Where the object is: its Transform's position. |
| `objectToWorld` | `mat3` | The object's rotation and scale, as `SurfaceInput.objectToWorld`. |

Keep in mind:

- The normals are not changed, so lighting is still the unmoved mesh's. Small movements look right; for large
  ones, compute a normal in `Surface` and set `o.normal`.
- Objects are culled and picked with their unmoved bounds. Keep offsets small (under about half a meter), or the
  object can vanish at the edge of the view or of a shadow. The selection outline and clicking in the Scene view use
  the unmoved mesh.
- A mesh moves at its vertices only: a cube's eight corners cannot bend into a wave. Use a mesh with enough vertices.
- `VertexOffset` can't read textures yet: `Sample` and `SampleLevel` read white there. Use properties, noise and the
  mesh's vertex colors to vary the movement.
- In a shader with a `VertexOffset`, the GPU also compiles `Surface` for the vertex stage. It still works there, but
  screen-space derivatives (`dFdx`, `dFdy`, `fwidth`) read 0, and `discard` must be in `Surface` itself, not in a
  function it calls.

## Properties

Declare a property at the top level of the file, with an optional default after `=`. Up to 32 per shader.

| Type | Field in the material | Read it as |
| --- | --- | --- |
| `float` | A number | `Rust` |
| `int` | A whole number | `Count` |
| `bool` | A checkbox | `Animate` |
| `vec2`, `vec3`, `vec4` | 2, 3 or 4 numbers | `Offset.x` |
| `vec3` or `vec4` with `[Color]` | A color picker (vec4 adds alpha) | `Color.rgb` |
| `texture2D` | A texture slot | `Sample(RustMask, i.uv)` |

A texture property's default is a texture's path in quotes, from the project's Assets folder:
`texture2D Grain = "Textures/Grain.png";`. Materials that set no texture for it use that one.

Attributes go before a property, any number of them:

| Attribute | What it does |
| --- | --- |
| `[Range(min, max)]` | Limits a number field (values outside are clamped). |
| `[Color]` | Shows a `vec3` or `vec4` as a color. |
| `[Label("Rust Mask")]` | The field's name in the inspector (otherwise `RustMask` shows as "Rust Mask"). |
| `[ToolTip("...")]` | Shown when the pointer rests on the field. |
| `[Header("Edge")]` | A small heading above the field, to group the ones after it. |
| `[FormerName("Rust_Amount")]` | A name the property had before. Materials that saved a value under it still use it, so renaming a property keeps what materials set. Use it more than once for several old names. |
| `[Hidden]` | No field in the material: the property always has its default. For a texture the shader needs (a noise, a pattern) without letting materials change it. |

A texture property with no texture set (and no default) reads white; `HasTexture(Name)` tells whether one is set. A material keeps
values for properties the shader no longer has (renamed or removed): they show dimmed with **Remove**, so nothing is
lost if the property comes back.

In the material inspector, the shader's fields come right below **Shader**. The standard fields below them (Base
Color, Metallic, Roughness and so on) are the material's **fallback**: what it looks like where the shader can't run.
**Shading**, **Tiling**, **Offset**, **Alpha Mode** with **Alpha Cutoff**, and the see-through settings (**Blend**,
**Refraction**, **Two Sided**) still apply to the shader.

## Helpers

Every shader can use these functions (they are in `Mantra/Surface.glsl`, in the `Shaders` folder next to the editor):

| Function | What it does |
| --- | --- |
| `Sample(texture, uv)` | A texture property's color at a uv (white when none is set). |
| `SampleLevel(texture, uv, level)` | The same at a chosen mip level, for reads in loops and branches. |
| `HasTexture(texture)` | True when the material set a texture for the property. |
| `UnpackNormal(color, strength)` | A normal map's color as a tangent-space normal for `o.normal`. |
| `SampleTriplanar(texture, position, normal, scale)` | A texture projected along the world's three axes, for meshes with no good uvs; `scale` is repeats per meter. |
| `Remap(value, fromMin, fromMax, toMin, toMax)` | Maps a value from one range to another. |
| `SrgbToLinear(color)` | A color as color pickers show it, to the linear values lighting uses. |
| `Hash(p)` | A random value, 0 to 1, for a 2D or 3D point (the same point always gives the same value). |
| `ValueNoise(p)` | Smooth noise, 0 to 1, for a 2D or 3D point, with features about 1 unit apart. |
| `FractalNoise(p, octaves)` | Several layers of noise, each twice as fine: clouds, rust, stone. |
| `GradientNoise(p)` | Smooth gradient noise, 0 to 1, for a 2D or 3D point: softer and less blocky than `ValueNoise`. |
| `CellNoise(p)` | Cellular noise for a 2D or 3D point: the distance to the nearest of randomly placed points (cracks, scales, cells). |
| `DitherThreshold(screenUv)` | A threshold, 0 to 1, that changes from pixel to pixel in a fine, even pattern. Set `o.alpha` to `fade > DitherThreshold(i.screenUv) ? 1.0 : 0.0` with Alpha Mode Masked for a screen-door fade. |
| `TemporalDither(screenUv)` | The same, but with Temporal AA the threshold is another one every frame and the anti-aliasing smooths it, so what is cut out by it looks partly see-through instead of showing the pattern: thin hair, fur, leaves, fades. Without Temporal AA it is `DitherThreshold`. For cutting out only: in a color it can flicker. |
| `SunShadowAt(position)` | How much of the main sun reaches a place in the world: see [The light at another place](custom-lighting.md#the-light-at-another-place). |
| `DepthBehind(i.worldPosition)` | For see-through materials: how far behind the pixel the solid surface seen through it is, in meters (0 where they meet). Divide by a distance and clamp for a soft edge in `o.alpha`. Elsewhere (solid materials, shadows, reflections, bakes) it is 1000000. |
| `RainStopsAt(i.worldPosition)` | The height rain falls down to at a place while the scene is [wet](../scripting/wet-surfaces.md#rain-that-stops-at-roofs): the top of the highest thing there, or -1000000 where nothing is in its way. |
| `InShadowPass()` | True while the shader draws into a shadow map, so a `VertexOffset` can place a shadow differently from the surface. |
| `WorldToView(p, w)`, `ViewToWorld(p, w)` | A point (`w` 1) or direction (`w` 0) between the world and the camera's own space: X right, Y up, +Z ahead of the camera. |

## Shared code

Code that several shaders use goes in a plain `.glsl` file anywhere in Assets, and each shader includes it:

```glsl
// Assets/Shaders/Common/Patterns.glsl
#pragma once

// 1 on the light squares of a checkerboard with squares `size` apart, 0 on the dark ones.
float Checker(vec2 p, float size)
{
    vec2 cell = floor(p / size);
    return mod(cell.x + cell.y, 2.0);
}
```

```glsl
// Assets/Props/Floor/Tiles.shader
#include "Shaders/Common/Patterns.glsl"

[Color] vec3 Light = vec3(0.9, 0.9, 0.85);
[Color] vec3 Dark = vec3(0.1, 0.1, 0.12);

void Surface(SurfaceInput i, inout SurfaceOutput o)
{
    o.baseColor = mix(Dark, Light, Checker(i.worldPosition.xz, 0.5));
    o.roughness = 0.35;
}
```

An `#include` is looked for next to the shader first, then among Mantra's own files (`Mantra/Surface.glsl`, or
`Mantra/Card.glsl` with the math of [cards](level-of-detail.md#cards) for shaders that draw their own), then by
its path from the Assets folder, as above. `#pragma once` keeps a file from going in twice when two includes both
pull it in. Saving an included file compiles every shader that includes it again. Includes go into the shaders when
a game is built, so `.glsl` files aren't shipped.

## Setting values from scripts

A script sets a material's shader values by the property's name, as the material inspector does. Change an
object's own copy of its material (`OwnMaterial`) to change only that object, or a shared material (`Materials.Load`)
to change every object that uses it; see [Changing materials from scripts](materials.md#changing-materials-from-scripts).

<!-- fragment -->
```csharp
Material mine = GameObject.GetComponent<MeshRenderer>()!.OwnMaterial();
mine.SetFloat("Rust", 0.8f);
mine.SetColor("MetalColor", new Vector3(0.9f, 0.7f, 0.3f));
mine.SetBool("Animate", true);
mine.SetInt("Bands", 6);
mine.SetTexture("RustMask", Textures.Load("Textures/RustMask.png"));
```

| Method | What it does |
| --- | --- |
| `SetFloat`, `SetInt`, `SetBool` | Sets a `float`, `int` or `bool` property. |
| `SetColor` | Sets a `[Color]` property (linear color). |
| `SetVector` | Sets a `vec2`, `vec3` or `vec4` property (the parts it doesn't have are ignored). |
| `SetTexture` | Sets a `texture2D` property to a texture (`Textures.Load`), or `""` for none. |
| `GetFloat`, `GetInt`, `GetBool`, `GetColor`, `GetVector`, `GetTexture` | The value the material sets, or a fallback (the shader's default applies) when it sets none. |
| `GetVector(property)`, `GetTexture(property)` | The same for a `ShaderProperty` (from `Shader.Load(path).Properties`), also finding a value saved under one of its `[FormerName]`s. |
| `ClearShaderValue` | Forgets the material's value, so the shader's default applies again. |
| `Shader` | The shader's path (`"Shaders/Rust.shader"`), to give a material made in code a custom shader. |

A changed value shows on the next frame. Names are the names in the shader file; a name the shader doesn't have is
kept but does nothing. To animate something every frame, `i.time` in the shader is cheaper than setting a value from
a script each frame.

## Code completion in your code editor

Mantra writes a copy of its shader header (`Mantra/Surface.glsl`, with `SurfaceInput`, `SurfaceOutput` and the
[helpers](#helpers)) into the project's `Library/ShaderIncludes` folder when the project opens. Point your code
editor's GLSL extension at that folder as an include path, and it completes `i.`, `o.` and the helpers in any shader
that has this line, which new shaders start with:

```glsl
#include "Mantra/Surface.glsl"
```

Mantra includes it for every shader anyway, so the line changes nothing when the shader compiles. The
[custom lighting](custom-lighting.md) header, `Mantra/Lighting.glsl`, is in the same folder: add
`#include "Mantra/Lighting.glsl"` too in a shader with a `Light` function. GLSL tools don't
know the property attributes (`[Range(0, 1)]` and the like), so they may underline those lines: only Mantra's own
errors (in the Console and the shader's Properties) count.

## Ray-traced reflections and light bakes

With **Hybrid** or **Ray Traced** reflections on the camera, a mirror, glass or water shows a custom surface as its
shader draws it: the rust, the moss and the glowing scanlines are all in the reflection. To do that, Mantra compiles
the ray-traced passes again with every shader the scene has loaded, in the background. After you save a shader, the
objects change at once and the reflections follow a moment later (a few seconds the first time). Until then they
show the last version, or the material's fallback values.

What a reflection ray sees is simpler than what the camera sees, as for every material:

- textures are read at a coarse level, so fine detail blurs;
- `o.normal` (normal maps) and `o.occlusion` are left out;
- `i.screenUv` is the middle of the screen, `i.isFrontFace` is always true, and `dFdx`, `dFdy` and `fwidth` give 0;
- where `discard` runs, or the shader's alpha is low, the reflection shows the probes and sky there instead, as it
  does for every see-through hit;
- a `VertexOffset` doesn't move what rays hit, and rays look through cut-outs where the material's own **Base Color**
  alpha (not the shader's) is low; ray-traced shadows do the same.

A shader whose code can't run at a ray hit (for example one that reads `gl_FragCoord`) is left out with a warning in
the Console, and reflections show its materials' fallback values; the other shaders still work. To leave a shader out
on purpose, for instance a costly one whose reflection nobody sees, put `[NoRayTracing]` on a line of its own in the
file.

A see-through custom surface itself (a Transparent material) reflects as it does without ray tracing, from probes
and the screen. Light bakes (probe volumes and reflection probes) capture custom surfaces with `i.time` at 0, so an
animated shader bakes the same every time.

## Shaders in a built game

A [game build](../editor/building.md) compiles every shader the game uses, with the full optimizer, and ships the
result instead of the `.shader` code: a built game has no shader compiler, and players never see your code. The
ray-traced reflection passes are compiled with all of the game's shaders at the same time. A shader that doesn't
compile stops the build with an error that names its file and line, so a game never ships a shader that can't draw.
A shader that can't run at a ray hit is a warning, as in the editor, and reflections show its materials' fallback
values.

The game draws each shader as soon as its scene loads, with no wait for a compile. Builds keep what they compiled in
the project's `Library`, so the next build only compiles the shaders that changed.

## Built-in shaders

Seven sample shaders ship with the engine, in the Assets panel's **Built-in > Shaders** folder, each with a built-in
material that uses it in **Built-in > Materials**:

| Shader | Material | What it shows |
| --- | --- | --- |
| Rust Shader | Rusty Metal | Patches of rust grown from noise in world space, or from a mask texture. |
| Rock Shader | Mossy Rock | Layered stone colored in world space (no uvs needed), with moss on the faces that point up and an optional rock texture projected from three sides. |
| Scanlines Shader | Scanline Hologram | A solid glowing hologram: lines scrolling up with `i.time` and a glowing rim. |
| Dissolve Shader | Dissolving Metal | Metal that burns away and back in a noise pattern with a glowing edge (a Masked material; its shadow has the same holes). |
| Jelly Shader | Green Jelly | A see-through blob that wobbles: a `VertexOffset`, and a Transparent material whose edges look thicker. |
| Toon Shader | Toon Paint | Lit by its own `Light`: flat bands with a tinted shade, a sharp highlight and a rim, or a painted ramp. See [Custom lighting](custom-lighting.md#built-in-samples). |
| Comic Shader | Comic Print | Lit by its own `Light` and `Indirect`: flat light and shade with pen hatching (or halftone dots) in the shade. |

The **Card Shader** draws [card](level-of-detail.md#cards) levels of detail: a square that turns toward the camera
showing baked pictures of an object. **Bake Card Level** on a LOD Group makes its material.

To build on one, select it and click **Make an Editable Copy**: the copy goes to `Assets/Shaders`. The test scene
`shaders` (Debug > New Shaders Test) shows them all side by side, next to plain plaster. The Assets panel's
**Built-in > Shader Graphs** folder has [sample shader graphs](shader-graphs.md#built-in-sample-graphs) too, among them
the Rust Shader made as a graph.

## How costly is a shader?

Select the shader: under its status, Properties shows its **cost per pixel**, with a `VertexOffset` its **cost
per vertex**, with [custom lighting](custom-lighting.md#how-costly-is-it) the cost of `Light` and `Indirect`, and with an
[`Image` function](ui-image-shaders.md) its cost per pixel of an Image:
about how many operations each function does, counting the helpers it calls, and how many texture reads. It also lists the **passes** Mantra makes from it (lit, depth, see-through, shadows and so on). The count is
taken before the GPU's own compiler tidies the code, so use it to compare shaders, or two versions of one shader,
not as a time. A loop's body counts once, however many times it runs. For a real measure, use the Profiler panel
(**Window > Profiler**).

**Generated Code** opens the GLSL Mantra compiles for the lit pass, to read: your shader with Mantra's code around it.
The engine files it includes are in the `Shaders` folder next to the editor.

## Tips

- Keep work per pixel small: a shader runs for every pixel of every object that uses it. `FractalNoise` with many
  octaves on a large surface costs more than a texture read.
- A see-through surface runs its shader for every layer the camera looks through, and draws over what is behind it,
  so it costs more than an opaque one of the same size.
- Noise in world space (`i.worldPosition`) never stretches, whatever the mesh's uvs, but it slides across a moving
  object. Use `i.uv` or `i.meshUv` for patterns that should stick to the object.
- Each shader is drawn in its own batch, so a scene with many different shaders makes more draw calls than one that
  shares a few shaders among many materials.

## Examples

### A force field that flashes where it is hit

A see-through shell around an object (a Transparent material, Blend Additive) that glows at its rim, with a pulse
that a script starts when something hits it.

```glsl
// Assets/Shaders/ForceField.shader
[Color] vec3 Glow = vec3(0.2, 0.6, 1.0);
[Range(0, 50)] float Brightness = 8.0;
[ToolTip("Set by the script: 1 right after a hit, fading to 0")]
[Range(0, 1)] float Hit = 0.0;

void Surface(SurfaceInput i, inout SurfaceOutput o)
{
    float rim = pow(1.0 - abs(dot(normalize(i.worldNormal), i.viewDirection)), 3.0);
    float ripples = 0.5 + 0.5 * sin(i.worldPosition.y * 20.0 - i.time * 6.0);
    float glow = rim + Hit * ripples;

    o.baseColor = vec3(0.0);
    o.emission = Glow * Brightness * glow;
    o.alpha = clamp(glow, 0.0, 1.0);
}
```

```csharp
using Mantra.Engine;

// Call Flash() when something hits the shield.
public class ForceField : Component
{
    private Material? _material;
    private float _hit;

    protected override void Start() => _material = GameObject.GetComponent<MeshRenderer>()?.OwnMaterial();

    public void Flash() => _hit = 1f;

    protected override void Update()
    {
        if (_material is null || _hit <= 0f)
            return;
        _hit = MathF.Max(0f, _hit - Time.DeltaTime * 2f);
        _material.SetFloat("Hit", _hit);
    }
}
```

### Tiles that wear where people walk

A floor of tiles from the shared `Checker` function above, scuffed by noise and more worn near a path the material
sets.

```glsl
// Assets/Props/Floor/WornTiles.shader
#include "Shaders/Common/Patterns.glsl"

[Color] vec3 Light = vec3(0.85, 0.83, 0.78);
[Color] vec3 Dark = vec3(0.12, 0.12, 0.14);
[Range(0.1, 2)] float TileSize = 0.5;
[Header("Wear")] [ToolTip("Where the path runs along X (world space)")]
float PathZ = 0.0;
[Range(0, 5)] float PathWidth = 1.5;

void Surface(SurfaceInput i, inout SurfaceOutput o)
{
    vec2 p = i.worldPosition.xz;
    vec3 tile = mix(Dark, Light, Checker(p, TileSize));

    float onPath = 1.0 - smoothstep(0.0, PathWidth, abs(p.y - PathZ));
    float wear = onPath * FractalNoise(p * 4.0, 4);

    o.baseColor = tile * (1.0 - 0.35 * wear);
    o.roughness = mix(0.2, 0.75, wear);   // polished tiles, dull where worn
}
```

