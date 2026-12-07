# Materials and textures

A material says what a surface is made of. It is a `.mat` file in the project (Assets panel > right click >
**Create > Material**), picked in a [Mesh Renderer](mesh-renderer.md)'s **Material** slot. A texture is an image
file in the project that a material (or a UI Image, a particle system, a water surface) draws with.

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
| **Unlit Brightness** | 1 | Unlit only, in nits like emission: how bright white is. Exposure brightens and darkens it like a lit surface, so it sits naturally among lit objects. 1 shows close to white at the default exposure (EV100 0); a scene lit with real-world sunlight (EV100 around 15) needs thousands. |
| **Ignore Exposure** | off | Unlit only: show the color as it is on screen whatever the camera's exposure. White stays white in a dark cave and in daylight: for markers, icons and flat looks. |

An Unlit surface still casts shadows on others, and still glows by its emission on top of its color. It shows in
ray-traced reflections as its color.

### Surface

| Field | Default | What it does |
| --- | --- | --- |
| **Base Color** | white | Linear RGB and alpha, multiplied with the base map. |
| **Base Map** | none | The surface's picture. |
| **Vertex Colors** | off | Multiply the base color with the mesh's own vertex colors. |
| **Metallic**, **Roughness** | 0, 0.6 | 0 is plastic, wood, stone; 1 is bare metal. Roughness 0 is a mirror, 1 is matte. (Lit only.) |
| **Metal/Rough** | none | Roughness in green, metallic in blue (the glTF layout), multiplied with the two values. (Lit only.) |
| **Normal Map**, **Normal Scale** | none, 1 | Bumps and grooves, and how strongly they bend the surface (0 to 2). (Lit only.) |
| **Occlusion Map**, **Occlusion** | none, 1 | Ambient occlusion in red: darkens ambient light only. (Lit only.) |
| **Tiling** | 1, 1 | How many times every map repeats across the mesh. 4, 4 repeats a brick texture four times each way across a wall. A negative value mirrors that way. What shows between the copies is each texture's own [Wrap](#texture-settings). |
| **Offset** | 0, 0 | Slides every map across the mesh, in whole textures: 0.5 moves it by half a texture. |

Tiling and Offset apply to all of the material's maps together, and to masked cutouts, shadows and ray-traced
reflections too, so everything stays lined up. Terrain layers have their own scale.

The **Emission** and **Transparency** sections are as before: see [Mesh Renderer](mesh-renderer.md#materials) and
[Transparent materials](transparency.md).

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

Scripts can use the same presets: `MaterialPresets.Apply(MaterialPresets.Metal, material)` on a `Material` read with
`Material.Load` (then `Save` it).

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

The settings belong to the texture, so every material that uses it gets the same wrap and filter. For one texture with
two different settings, make a copy of the file.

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
