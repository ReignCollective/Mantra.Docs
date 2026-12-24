# Built-in assets

Mantra ships with assets you can use in any project without making files: materials, custom shaders, terrain surfaces, decals, a sky,
particle and water textures, sounds, acoustic presets and an animated character. The Assets panel lists them in the **Built-in** folder,
below your project's Assets folder, in one folder per kind.

| Folder | What is in it |
| --- | --- |
| Materials | Default Material (matte white, what a new scene's floor and cube use), Glass, Refractive Glass, Frosted Glass, Hologram, Stained Glass, Mirror, Chrome, Brushed Metal, Polished Floor, Plaster, Mannequin Shell, Mannequin Frame and Mannequin Light (what the Mannequin wears), and seven that use the built-in shaders: Rusty Metal, Mossy Rock, Scanline Hologram, Dissolving Metal, Green Jelly, Toon Paint, Comic Print |
| Shaders | Rust Shader, Rock Shader, Scanlines Shader, Dissolve Shader, Jelly Shader, and Toon Shader and Comic Shader, which [light themselves](../components/custom-lighting.md): sample [custom shaders](../components/custom-shaders.md); Card Shader, which draws [card](../components/level-of-detail.md#cards) levels of detail |
| Shader Graphs | Rust Graph, Dissolve Graph, Hologram Graph, Waving Flag Graph, Force Field Graph, and Toon Graph and Comic Graph, which [light themselves](../components/shader-graphs.md#lighting-the-surface-yourself), and the subgraphs Rust Mask, Moss on Top, Scrolling Lines, Toon Lighting and Comic Ink: sample [shader graphs](../components/shader-graphs.md#built-in-sample-graphs) |
| Terrain Surfaces | Lawn Grass, Meadow Grass, Rock, Dirt, Snow |
| Decals | Asphalt Crack, Asphalt Patch, Pothole, Oil Stain, Worn Road Line, Fallen Leaves: materials for [decals](../components/decals.md#built-in-decals) on roads and worn places. Their pictures are made by the engine, so they can't be copied |
| Skies | Default Sky, and Atmosphere, which [follows the sun](../scripting/sky.md) from day to night |
| Textures | Soft Dot, Smoke, Spark, Ring (particles), Water Ripples, Water Foam, Water Caustics, Moon |
| Light Cookies | Flashlight Cookie, Window Cookie, Blinds Cookie, Leaves Cookie, Clouds Cookie, Lantern Cookie: pictures for a light's [Cookie](../components/light.md#light-cookies) slot |
| Audio Clips | Tone, Noise, Blip, Music, Birds |
| Acoustic Materials | Generic, Brick, Concrete, Ceramic Tile, Gravel, Carpet, Glass, Plaster, Wood, Metal, Rock, Foliage, Fabric, Water |
| Characters | [The Mannequin](../components/mannequin.md): its model, Mannequin Avatar, and the clips Mannequin Idle, Walk, Run, Jump, Wave, Sit and T-Pose |

Use them like your own files: drag a material onto an object in the Scene view or the Hierarchy, drag any of them
into a slot that takes them, or pick them from a slot's list, where they come right after None. The Assets panel's
search finds them too.

## They never change

Built-in assets can't be renamed, moved or deleted, and nothing can be added to the Built-in folder. Selecting one
shows its values in Properties, read-only. Objects that use a built-in never lose it.

To change one, make your own copy: click **Make an Editable Copy** in Properties, or right-click it and pick the
same item. Materials, shaders, shader graphs and acoustic presets can be copied. The copy goes to `Assets/Materials`
(a shader's or shader graph's to `Assets/Shaders`; a shader graph's copy also opens in the Graph panel), named
"Default Material (1)" (then (2), and so on), with the built-in's values, and opens in Properties ready to edit.
Point your objects at the copy to use it.

## IDs

Every built-in has a fixed ID, like the IDs your own assets keep in their `.meta` files. Scenes, prefabs and data
assets save that ID, so a built-in that is renamed in a later version of Mantra still loads. Scenes saved before
built-ins had IDs name them as `"builtin:Default Material"`, and they still load; saving them again writes the IDs.

Scripts name built-ins by their constants, such as `BuiltinMaterials.Default`, `BuiltinSkies.DefaultSky` or
`BuiltinAudioClips.Tone`. `BuiltinAssets.All` lists every built-in with its ID, and `BuiltinAssets.Find` looks one
up by its reference or ID.

```csharp
using Mantra.Engine;

public class Whiten : Component
{
    protected override void Start()
    {
        GameObject.GetComponent<MeshRenderer>()!.Material = BuiltinMaterials.Default;
        Debug.Log($"Default Material's ID: {BuiltinAssets.Find(BuiltinMaterials.Default)!.Id}");
    }
}
```
