# Custom shaders

A custom shader is a short piece of GLSL that says what a surface looks like at each pixel: rust that grows in
patches, moss on the tops of rocks, lines that scroll up a hologram, metal that burns away. Mantra does the rest. It
lights the surface with every light, shadow, baked light, reflection and fog the scene has, exactly as it lights a
standard material.

A shader is a `.shader` file in the project. A [material](materials.md) uses it by picking it in its **Shader**
field. The material then shows the shader's own fields, so many materials can share one shader with different
values.

> Custom shaders are new and still growing. For now they draw opaque and Masked (cut-out) materials; a Transparent
> material with a custom shader draws with its standard look. A Masked shader's shadow is the whole mesh, and
> ray-traced reflections show a custom surface with its material's standard values. Game builds draw custom shaders
> with their material's standard look until shaders are compiled into the build. All of these are coming next.

## Making a shader

1. In the Assets panel, right-click a folder and pick **Create > Shader**. The new file is a working starter shader.
2. Select it. Properties shows whether it compiles, the fields it gives its materials, and **Edit Code**, which
   opens it in your code editor (Settings > Script Editor picks which one).
3. Click **Create Material** to make a material next to the shader that uses it. Drag the material onto an object.

Every time you save the file, the shader compiles again in the background and every object using it changes within
a fraction of a second, in every view, also while playing. If the new code has an error, the objects keep their last
working look, and the error goes to the Console with the file and line: double-click it to open the code editor
there. The shader's Properties view lists the errors too, with **Go to Error**.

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

You can add your own functions, constants and `#include` files next to the shader, like any GLSL.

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
| `time` | `float` | Seconds: the game's time while playing. In the editor it keeps running, so moving shaders move. |
| `isFrontFace` | `bool` | True when the camera sees the side the mesh's normals point to. |

### SurfaceOutput

| Field | Type | Default | What it is |
| --- | --- | --- | --- |
| `baseColor` | `vec3` | white | Linear color, 0 to 1. Multiplied by the object's Mesh Renderer `Tint`. |
| `alpha` | `float` | `1` | With the material's **Alpha Mode** set to Masked, pixels below its **Alpha Cutoff** are cut out. |
| `metallic` | `float` | `0` | 0 for plastic, stone, wood and paint; 1 for bare metal. |
| `roughness` | `float` | `0.6` | 0 is a mirror, 1 is matte. |
| `normal` | `vec3` | `(0, 0, 1)` | Tangent space, like a normal map's: `(0, 0, 1)` is the mesh's own normal. Use `UnpackNormal` on a normal map's color. |
| `occlusion` | `float` | `1` | Ambient occlusion: 1 none, 0 no ambient light reaches it. |
| `emission` | `vec3` | `0` | Light the surface gives off: color times nits, like a material's emission. |

## Properties

Declare a property at the top level of the file, with an optional default after `=`. Up to 16 per shader.

| Type | Field in the material | Read it as |
| --- | --- | --- |
| `float` | A number | `Rust` |
| `int` | A whole number | `Count` |
| `bool` | A checkbox | `Animate` |
| `vec2`, `vec3`, `vec4` | 2, 3 or 4 numbers | `Offset.x` |
| `vec3` or `vec4` with `[Color]` | A color picker (vec4 adds alpha) | `Color.rgb` |
| `texture2D` | A texture slot | `Sample(RustMask, i.uv)` |

Attributes go before a property, any number of them:

| Attribute | What it does |
| --- | --- |
| `[Range(min, max)]` | Limits a number field (values outside are clamped). |
| `[Color]` | Shows a `vec3` or `vec4` as a color. |
| `[Label("Rust Mask")]` | The field's name in the inspector (otherwise `RustMask` shows as "Rust Mask"). |
| `[ToolTip("...")]` | Shown when the pointer rests on the field. |
| `[Header("Edge")]` | A small heading above the field, to group the ones after it. |

A texture property with no texture set reads white; `HasTexture(Name)` tells whether one is set. A material keeps
values for properties the shader no longer has (renamed or removed): they show dimmed with **Remove**, so nothing is
lost if the property comes back.

In the material inspector, the shader's fields come right below **Shader**. The standard fields below them (Base
Color, Metallic, Roughness and so on) are the material's **fallback**: what it looks like where the shader can't run.
**Shading**, **Tiling**, **Offset** and **Alpha Mode** with **Alpha Cutoff** still apply to the shader.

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
| `CellNoise(p)` | Cellular noise: the distance to the nearest of randomly placed points (cracks, scales, cells). |

## Built-in shaders

Four sample shaders ship with the engine, in the Assets panel's **Built-in > Shaders** folder, each with a built-in
material that uses it in **Built-in > Materials**:

| Shader | Material | What it shows |
| --- | --- | --- |
| Rust Shader | Rusty Metal | Patches of rust grown from noise in world space, or from a mask texture. |
| Rock Shader | Mossy Rock | Layered stone colored in world space (no uvs needed), with moss on the faces that point up and an optional rock texture projected from three sides. |
| Scanlines Shader | Scanline Hologram | A solid glowing hologram: lines scrolling up with `i.time` and a glowing rim. |
| Dissolve Shader | Dissolving Metal | Metal that burns away and back in a noise pattern with a glowing edge (a Masked material). |

To build on one, select it and click **Make an Editable Copy**: the copy goes to `Assets/Shaders`. The test scene
`shaders` (Debug > New Shaders Test) shows them all side by side, next to plain plaster.

## Tips

- Keep work per pixel small: a shader runs for every pixel of every object that uses it. `FractalNoise` with many
  octaves on a large surface costs more than a texture read.
- Noise in world space (`i.worldPosition`) never stretches, whatever the mesh's uvs, but it slides across a moving
  object. Use `i.uv` or `i.meshUv` for patterns that should stick to the object.
- Each shader is drawn in its own batch, so a scene with many different shaders makes more draw calls than one that
  shares a few shaders among many materials.
