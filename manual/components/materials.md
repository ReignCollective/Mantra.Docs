# Materials and textures

A material says what a surface is made of. It is a `.mat` file in the project (Assets panel > right click >
**Create > Material**), picked in a [Mesh Renderer](mesh-renderer.md)'s **Material** slot. A texture is an image
file in the project that a material (or a UI Image, a particle system, a water surface) draws with.

A material can also draw with a [custom shader](custom-shaders.md): GLSL code of your own for the surface, which
Mantra lights like any other.

Select a material or a texture in the Assets panel to edit it in the Properties panel. Every change is saved to the
file at once and shows in every view on the next frame; Edit > Undo takes it back.

## The material inspector

At the top is a **preview**: a sphere with the material, lit by a fixed studio light, redrawn whenever the material or
one of its textures changes. Beside it, **Start From...** sets the fields for a common kind of surface in one undo
step (see [Presets](#presets)).

### Shading

| Field | Default | What it does |
| --- | --- | --- |
| **Shading** | Lit | **Lit**: shaded by the scene's lights, with shadows and reflections: every real surface. **Unlit**: the color as it is, with no light, shadows or reflections (fog still covers it): screens, signs, holograms, markers, flat stylized looks. |
| **Lighting Style** | Scene | Lit only: **Scene** follows the scene's Shading Style; **Realistic** or **Toon** is always that style (see [Toon shading](toon-shading.md)). |
| **Ink** | Outline and Creases | Opaque and cut-out only: which ink lines the material draws when the camera has Ink Outlines on: **Off**, **Outline**, **Outline and Creases** or **Bold** (see [Ink outlines](ink-outlines.md)). |
| **Outline** | Off | Opaque only: **Hull** draws a line of its own around every mesh with the material, with any camera and any shader (see [Hull outlines](hull-outlines.md)). |
| **Outline Width** | 3 | Hull only: the line's width in pixels on a view 1080 pixels tall, the same near and far. |
| **Outline Color** | black | Hull only: the line's color, shown as it is whatever the light and the exposure. |
| **Unlit Brightness** | 1 | Unlit only, in nits like emission: how bright white is. Exposure brightens and darkens it like a lit surface, so it sits naturally among lit objects. 1 shows close to white at the default exposure (EV100 0); a scene lit with real-world sunlight (EV100 around 15) needs thousands. |
| **Ignore Exposure** | off | Unlit only: show the color as it is on screen whatever the camera's exposure. White stays white in a dark cave and in daylight: for markers, icons and flat looks. |

An Unlit surface still casts shadows on others, and still glows by its emission on top of its color. It shows in
ray-traced reflections as its color.

### Surface

| Field | Default | What it does |
| --- | --- | --- |
| **Base Color** | white | Linear RGB and alpha, multiplied with the base map. |
| **Base Map** | none | The surface's picture: an image, or a [render texture](render-textures.md) a camera draws into. |
| **Vertex Colors** | off | Multiply the base color with the mesh's own vertex colors. |
| **Metallic**, **Roughness** | 0, 0.6 | 0 is plastic, wood, stone; 1 is bare metal. Roughness 0 is a mirror, 1 is matte. (Lit only.) |
| **Metal/Rough** | none | Roughness in green, metallic in blue (the glTF layout), multiplied with the two values. (Lit only.) |
| **Normal Map**, **Normal Scale** | none, 1 | Bumps and grooves, and how strongly they bend the surface (0 to 2). (Lit only.) |
| **Occlusion Map**, **Occlusion** | none, 1 | Ambient occlusion in red: darkens ambient light only. (Lit only.) |
| **Tiling** | 1, 1 | How many times every map repeats across the mesh. 4, 4 repeats a brick texture four times each way across a wall. A negative value mirrors that way. What shows between the copies is each texture's own [Wrap](#texture-settings). |
| **Offset** | 0, 0 | Slides every map across the mesh, in whole textures: 0.5 moves it by half a texture. |
| **UV Source** | Mesh | Where the maps are read: **Mesh**, the mesh's own texture coordinates, or **Screen**, where each pixel is on screen (top-left of the view to bottom-right), for windows and portals showing a [render texture](render-textures.md#windows-and-portals-uv-source-screen). |

Tiling and Offset apply to all of the material's maps together, and to masked cutouts, shadows and ray-traced
reflections too, so everything stays lined up. Terrain layers have their own scale.

The **Emission** and **Transparency** sections are as before: see [Mesh Renderer](mesh-renderer.md#materials) and
[Transparent materials](transparency.md).

For Opaque and Masked materials, the Transparency section has **Fade Edges Into Ground** (off by default): the mesh
fades out where its corners say so, such as along a [Spline Mesh's Edge Fade](spline-mesh.md#soft-edges), so the
ground under it shows through. Meshes without fades look the same with it on.

### Rain

Lit materials get wet with the scene's [Wetness and Puddles](../scripting/wet-surfaces.md): rough ones a lot, metal and
gloss paint hardly at all.

| Field | Default | What it does |
| --- | --- | --- |
| **Gets Wet** | 1 | How much of the scene's Wetness and Puddles shows on this material. 0 never gets wet. |
| **Puddles** | 1 | How much of its level parts puddles may cover. Lower it for grass and gravel, and set it to 0 for table tops. (Opaque and Masked only.) |

### Light through cloth and leaves

Curtains, paper, lampshades and leaves are not see-through, but light comes through them. For Opaque and Masked
materials, the Transparency section has:

| Field | Default | What it does |
| --- | --- | --- |
| **Translucency** | 0 | The share of the light that shines through, 0 (solid) to 1. |
| **Translucency Color** | white | Multiplied with the base color for the light that shines through. White is the surface's own color. |
| **Crown Depth** | 0 | For the leaves of trees and bushes: how many meters into a crown sunlight carries on from leaf to leaf. 0 is off. See [Leaves in a crown](#leaves-in-a-crown). |

With Translucency above 0:

- The surface **glows** where a light is behind it: the sun, a lamp, or the sky and other ambient light. What stands
  between the light and the surface, such as a window's bars, shows on it as a shadow.
- That share of the light **goes on past it**. Its shadow from the sun and from lamps is that much lighter, so sun falls
  through a curtain onto the floor, and two curtains behind each other let less through than one.
- An [Interior Volume](interior-volume.md) lets that share of the daylight into the room.

| For | Translucency |
| --- | --- |
| Heavy curtains | 0.05 to 0.15 |
| Ordinary curtains, a paper lampshade | 0.3 |
| Sheer curtains | 0.6 |
| Leaves | 0.5 to 1 |

A curtain or a leaf can be a single sheet of triangles: both of its sides are drawn and lit. **Debug > New Translucency
Test** (`translucency` in the [test scenes](../tools/test-scenes.md)) shows a room with curtains and a lampshade, and a
tree.

```csharp
using System.Numerics;
using Mantra.Engine;

public class SunnyCurtain : Component
{
    protected override void Start()
    {
        Material cloth = GameObject.GetComponent<MeshRenderer>()!.OwnMaterial();
        cloth.Translucency = 0.3f;
        cloth.TranslucencyColor = new Vector3(1f, 0.9f, 0.75f);   // a warmer glow
    }
}
```

Good to know:

- The light on the floor behind a colored curtain is not colored by it, only weaker.
- In a room with an [Interior Volume](interior-volume.md), the part of a curtain that hangs against a wall stays dark.
  Only the part in front of the window glows.
- Metal lets nothing through: Translucency fades out as **Metallic** goes to 1.
- In a scene with [Toon shading](toon-shading.md), a lamp's shadow stays solid. The sun's lets light through in both
  styles.
- Ray-traced reflections show translucent things as solid ones.
- Materials with Translucency cost a little more to draw, and need extra shadow maps for the sun while one is in view.
  Nothing changes for scenes without any.

### Leaves in a crown

A crown is thousands of leaves, and each one shades those under it. Even with **Translucency** at 1, leaves inside a
dense crown can end up dark. **Crown Depth** lets sunlight carry on through the crown: the further a leaf is behind the
first thing in the sun's way, the less it gets, with about a third left at Crown Depth. 4 m suits most trees.

- Set it on the leaves' material, not on the bark, which should have no Translucency at all.
- Leave it at 0 for single sheets such as curtains.
- It counts how far ahead the first thing in the sun's way is. A hill or a house far off still shades leaves fully. A
  wall within a few meters lets some light on that it shouldn't.
- The crown casts a solid shadow on everything else, so trees with a Crown Depth cost less than trees whose leaves only
  have Translucency.

It works for trees placed as objects and for [foliage layers](foliage.md#light-through-leaves).

### Presets

**Start From...** sets the values that make a look and leaves the rest alone: the textures, the tiling, and (unless
the look needs its own) the base color.

| Preset | What it sets |
| --- | --- |
| Plastic | Opaque, lit, not metallic, roughness 0.4. |
| Metal | Opaque, lit, fully metallic, roughness 0.25. |
| Glass | Transparent, refractive, nearly clear, very smooth (like `builtin:Refractive Glass`). |
| Frosted Glass | Transparent, blurred and slightly bent (like `builtin:Frosted Glass`). |
| Emissive Screen | A glossy black panel whose picture is its glow: the base map moves to the Emissive Map, emission white at 1 nit. Raise **Intensity** for scenes lit with real-world brightness. |
| Unlit | Shading Unlit. |
| Foliage Cutout | Masked at alpha 0.5, rough, not metallic: leaves, fences, grass cards. |

Scripts can use the same presets: `MaterialPresets.Apply(MaterialPresets.Metal, material)` on any `Material`, such as
one made in code, or one read with `Material.Load` (then `Save` it to change the file).

## Changing materials from scripts

A script can change materials while the game plays, in three ways:

```csharp
using System.Numerics;
using Mantra.Engine;

public class MaterialTricks : Component
{
    protected override void Start()
    {
        // 1. A project material, shared: every object that uses the file changes.
        Material lava = Materials.Load("Materials/Lava.mat");
        lava.EmissiveIntensity = 4f;

        // 2. This object's own copy: only this object changes.
        MeshRenderer renderer = GameObject.GetComponent<MeshRenderer>()!;
        Material mine = renderer.OwnMaterial();
        mine.BaseColor = new Vector3(1f, 0.2f, 0.2f);
        mine.BaseColorTexture = Textures.Load("Textures/Crate.png");
        mine.Tiling = new Vector2(4f, 4f);

        // 3. A brand-new material, which any number of objects can share.
        var glow = new Material { Shading = Shading.Unlit, BaseColor = Vector3.One, Name = "Glow" };
        renderer.SetMaterial(glow);
    }
}
```

- **`Materials.Load(path)`** gives the material every object using that file draws with; loading it again gives the
  same one. Changes show on all of them from the next frame. **Stop puts it back** as the file says: a script never
  writes the file. Built-in materials (`builtin:Glass`) can't be changed this way; copy one with `OwnMaterial`.
- **`renderer.OwnMaterial()`** copies what the object draws with now (its file, a built-in material, or the default
  look) into a material of its own, the first time it is called, and returns the same copy after that.
- **`new Material { ... }`** with **`renderer.SetMaterial(material)`** draws with a material made in code. Every
  property in this page's tables is there, by the inspector's names (`BaseColor`, `Roughness`, `EmissiveTexture`,
  `AlphaMode`, `Tiling`, `Shading`, ...). `SetMaterial` also takes a material from `Materials.Load`.
- **`Textures.Load(path)`** gives a texture (any of the formats below) with its `Width` and `Height`. Give it to any
  texture property of a material.
- A material with a [custom shader](custom-shaders.md) sets the shader's own values with `SetFloat`, `SetInt`,
  `SetBool`, `SetColor`, `SetVector` and `SetTexture`, by the property's name (see
  [Setting values from scripts](custom-shaders.md#setting-values-from-scripts)).

While the game plays, the object's **Material** field in the Properties panel shows the name of a material made by a
script (or "Made by a script"). Materials made while playing are let go at Stop and are never saved with the scene; to
keep a look, make a `.mat` file.

**What it costs.** Changing a material uploads it again on the next frame, which is cheap. Objects that share a mesh
still draw together in one instanced draw whatever their materials, so an object with its own material costs no extra
draw call. Each material takes one of the renderer's 4,096 material slots while it is drawn; a material that hasn't
been drawn for a few seconds gives its slot back. For a color, a glow or a fade on many objects, the Mesh Renderer's
own **Tint**, **Emission** and **Alpha** are cheaper still: they take no slot at all.

## Textures

### Formats

| Format | Extensions | Notes |
| --- | --- | --- |
| PNG | `.png` | Every color type and bit depth (not interlaced). Lossless, with alpha: the best choice for most textures. |
| JPEG | `.jpg`, `.jpeg` | Baseline and progressive, grayscale and color, any chroma subsampling. Small files for photos and scanned surfaces. No alpha. The EXIF orientation tag is not applied: rotate the image in a paint program first. |
| TGA | `.tga` | True color (with alpha), grayscale and color-mapped, raw or run-length encoded. |
| BMP | `.bmp` | 1, 4, 8, 16, 24 and 32-bit (with alpha). Not run-length encoded ones. |

Every texture slot takes every format. Mantra decodes them itself, with no outside libraries.

### Texture settings

Select a texture in the Assets panel to see it, its size in pixels and the memory it takes on the GPU, and its
settings. They are saved in the texture's `.meta` file (beside its ID), and everything drawing with it changes at once.

| Setting | Default | What it does |
| --- | --- | --- |
| **Wrap** | Repeat | What shows past the texture's edges, where a material's tiling or offset takes it: **Repeat** tiles it, **Clamp** stretches the edge pixels on forever (decals, screens, anything that must not tile), **Mirror** tiles it with every other copy flipped, so the seams match. |
| **Filter** | Smooth | **Smooth** blends between pixels and between sizes. **Pixelated** keeps crisp square pixels up close and still smooths far away so it doesn't shimmer: pixel art on 3D surfaces. **Pixelated Sharp** keeps square pixels at every distance and makes no smaller copies (mipmaps). |
| **Color Space** | Auto (by use) | **Auto**: base and emissive maps, UI images and particle textures are colors (sRGB); normal, metal/rough and occlusion maps are data. **Color** or **Data** override it for a texture that is used where Auto guesses wrong, such as a mask in a base map. UI images always draw their pixels as they are. |
| **Max Size** | Full | The largest width or height to load: a bigger image is shrunk by halves (keeping its shape) when it loads, saving memory for big source images. The file is not changed. |
| **Compression** | Auto (by use) | How the texture is kept in graphics memory: see [Compression](#compression). |

The settings belong to the texture, so every material that uses it gets the same wrap and filter. For one texture with
two different settings, make a copy of the file.

### Compression

Textures are compressed in graphics memory, where the graphics card reads them without unpacking them first. A
4096 x 4096 texture takes 85 MB uncompressed and 21 MB with High Quality, and takes less work to read. The picture file
itself never changes.

| Compression | Memory | Use it for |
| --- | --- | --- |
| **Auto (by use)** | | The default. Normal Map where a material uses the texture as its normal map, High Quality everywhere else. UI images, textures with a Pixelated filter and pictures smaller than 128 x 128 pixels stay uncompressed. |
| **None** | all of it | Every pixel exactly as in the file. For lookup tables, or a texture where you can see a difference. |
| **High Quality (BC7)** | a quarter | Nearly everything, with or without alpha. Hard to tell from the original. |
| **Small (BC1, BC3)** | an eighth, or a quarter with alpha | Many textures seen from afar or in passing. Soft gradients can show bands and small blocks. |
| **Normal Map (BC5)** | a quarter | Normal maps only. It keeps the red and green channels very precisely and works blue out from them. |
| **Grayscale (BC4)** | an eighth | Masks and height maps. Only the red channel is kept, and shown as gray. A texture read as colors (a base or emissive map) uses Small instead. |

In the editor a new texture shows at once, uncompressed. Mantra then compresses it in the background, with **Compressing
textures** in the status bar, and swaps it in when it is done. The result is kept in the project's `Library` folder, so
this happens once per texture, and again when its file or its settings change. The texture's Properties show what it takes
before and after.

A normal map that a [custom shader](custom-shaders.md) reads through a texture property of its own counts as any other
texture there. Give it **Normal Map** yourself, and read it with `UnpackNormal`.

[Game builds](../editor/building.md) ship textures already compressed.

## Examples

### Highlight an object with an unlit material

```csharp
using Mantra.Engine;

// Swaps an object's material for an unlit, glowing outline color while it is pointed at, and back after.
// Make "Materials/Highlight.mat" with Start From > Unlit, a bright base color and Ignore Exposure on.
public class Highlightable : Component
{
    public string HighlightMaterial { get; set; } = "Materials/Highlight.mat";

    private MeshRenderer? _renderer;
    private string _normal = "";
    private bool _lit;

    protected override void Start()
    {
        _renderer = GameObject.GetComponent<MeshRenderer>();
        _normal = _renderer?.Material ?? "";
    }

    public void SetHighlighted(bool on)
    {
        if (_renderer is null || on == _lit)
            return;
        _lit = on;
        _renderer.Material = on ? HighlightMaterial : _normal;
    }
}
```

### Flash an object red when it is hit

```csharp
using System.Numerics;
using Mantra.Engine;

// Fades this object's own material from red back to its normal color over a quarter of a second.
public class HitFlash : Component
{
    private Material? _material;
    private Vector3 _normal;
    private float _flash;

    protected override void Start()
    {
        _material = GameObject.GetComponent<MeshRenderer>()?.OwnMaterial();
        _normal = _material?.BaseColor ?? Vector3.One;
    }

    public void Hit() => _flash = 1f;

    protected override void Update()
    {
        if (_material is null || _flash <= 0f)
            return;
        _flash = MathF.Max(0f, _flash - Time.DeltaTime * 4f);
        _material.BaseColor = Vector3.Lerp(_normal, new Vector3(1f, 0f, 0f), _flash);
    }
}
```

For many objects flashing at once, set the Mesh Renderer's `Tint` instead: it needs no material of its own.

### Make every lava object pulse together

```csharp
using Mantra.Engine;

public class LavaPulse : Component
{
    private Material? _lava;

    protected override void Start() => _lava = Materials.Load("Materials/Lava.mat");

    protected override void Update()
    {
        if (_lava is not null)
            _lava.EmissiveIntensity = 3f + 1.5f * MathF.Sin(Time.ElapsedTime * 2f);
    }
}
```

### Make a tiled floor material from a script tool

```csharp
using System.Numerics;
using Mantra.Engine;

// Writes a stone floor material that repeats its textures every metre on a floor of the given size.
public static class FloorMaterials
{
    public static void Write(string path, string colorTexture, string normalTexture, Vector2 floorSize)
    {
        var material = new Material
        {
            BaseColorTexture = colorTexture,
            NormalTexture = normalTexture,
            Tiling = floorSize,   // one copy per metre
        };
        MaterialPresets.Apply(MaterialPresets.Plastic, material);
        material.Roughness = 0.8f;
        material.Save(path);
    }
}
```
