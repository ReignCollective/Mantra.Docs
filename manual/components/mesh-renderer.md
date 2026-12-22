# Mesh Renderer

Draws a mesh at its GameObject's Transform, with a material.

A mesh is drawn when its object is active in the hierarchy, the Mesh Renderer is enabled and it has a mesh. Meshes
are in local space, so the Transform's position, rotation and scale place them in the world.

## Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Mesh` | `MeshHandle` | none | The mesh to draw: one of the built-in meshes, or, when `Model` is set, the model's mesh number `ModelMesh` (then reading it returns the model's mesh, and setting it changes nothing). |
| `Model` | `string` (asset, `.fbx`) | `""` | An imported model whose mesh this draws, or `""` to draw `Mesh`. |
| `ModelMesh` | `int` | `0` | Which of the model's meshes to draw. |
| `ModelMeshName` | `string?` | | The name of the model's mesh being drawn (`null` without a model). Set it to pick a mesh by name, so code keeps working when the model's parts are reordered. A name the model does not have throws, listing the names it has. Not saved: `ModelMesh` is. |
| `Material` | `string` (asset, `.mat`) | `""` | The material to draw with. `""`: the mesh's own vertex colors, on a rough, non-metallic surface that does not glow. `"builtin:Default Material"` is matte full white, what a new scene's objects start with. The [built-in materials](transparency.md#built-in-materials) are `"builtin:Glass"`, `"builtin:Refractive Glass"`, `"builtin:Frosted Glass"`, `"builtin:Hologram"` and `"builtin:Stained Glass"`, plus the shiny [reflective materials](#built-in-reflective-materials) `"builtin:Mirror"`, `"builtin:Chrome"`, `"builtin:Brushed Metal"` and `"builtin:Polished Floor"`, and the [custom shader](custom-shaders.md) samples `"builtin:Rusty Metal"`, `"builtin:Mossy Rock"`, `"builtin:Scanline Hologram"`, `"builtin:Dissolving Metal"`, `"builtin:Green Jelly"`, `"builtin:Toon Paint"` and `"builtin:Comic Print"`. |
| `Tint` | `Vector3` (color) | white | Multiplies the material's base color for this object alone (linear RGB, 0 to 1). |
| `EmissiveColor` | `Vector3` (color) | black | Light this object gives off on top of its material's (linear RGB). |
| `EmissiveIntensity` | `float` | `0` | Multiplies `EmissiveColor`: luminance in nits, like a material's (1 shows close to white at the default exposure). |
| `CastShadows` | `bool` | `true` | Whether the mesh casts shadows from lights that have them. |
| `ReceiveShadows` | `bool` | `true` | Whether shadows (and contact shadows) fall on the mesh. |
| `VisibleInReflections` | `bool` | `true` | Whether the mesh shows in ray-traced reflections, and casts [ray-traced shadows](../scripting/graphics.md#ray-traced-shadows) (when it is off, its shadow comes from the shadow maps). Turn it off for small details that would never be seen in a reflection. See [The ray scene](../editor/draw-modes.md#the-ray-scene). |
| `Alpha` | `float` | `1` | How see-through this object is, 0 to 1, multiplied with its material's alpha. Below 1 any material draws see-through, fading everything; see [Fading any object](transparency.md#fading-any-object). Kept to 8 bits. |
| `SortingLayer` | `string` | `""` | When the object is drawn see-through, the [sorting layer](sprite-renderer.md#sorting-layers) it is drawn in (`""` is Default): layers further up draw on top. |
| `SortPriority` | `int` | `0` | Added to the material's Sort Priority when the object is drawn see-through: lower is drawn before (behind) higher. See [Draw order](transparency.md#draw-order). |
| `LodBias` | `float` | `1` | For a mesh with [levels of detail](level-of-detail.md#meshes-with-levels): scales its size on screen before a level is picked, so 2 keeps each level until the object is half as big. Shown only for meshes with levels. |
| `ForceLodLevel` | `int` | `-1` | For a mesh with levels of detail: a level to always draw (0 is the mesh itself), or -1 to pick by size on screen. Shown only for meshes with levels. |
| `LodLevelCount` | `int` | | Read only: how many levels the mesh has (1 without levels). |

`ModelLibrary.FindMesh(model, name)` gives the number of a model's mesh by name (-1 if there is none), for code that
builds many renderers from one model.

`Model` and `Material` hold asset references: an asset ID, or a path relative to the `Assets` folder such as
`"Materials/Gold.mat"`. See [Asset references](../scripting/inspector-fields.md#asset-references).

## Built-in meshes

`BuiltinMeshes` has the meshes every renderer knows:

| Mesh | What it is |
| --- | --- |
| `BuiltinMeshes.Cube` | A 1 x 1 x 1 cube centered on the origin, one flat color per face. |
| `BuiltinMeshes.Sphere` | A smooth sphere 1 unit across (radius 0.5), centered on the origin, white. |
| `BuiltinMeshes.Capsule` | A capsule 2 units tall from tip to tip and 1 across, standing on Y, centered on the origin, white: the shape of a default Capsule Collider, for stand-in characters. **Create 3D Object > Capsule** in the Hierarchy makes one. |
| `BuiltinMeshes.Floor` | A 12 x 12 checkerboard of 1 x 1 tiles on the XZ plane, centered on the origin. |
| `BuiltinMeshes.Triangle` | A flat colored triangle, about 1 unit big, in the XY plane. |
| `BuiltinMeshes.Card` | The square a [card](level-of-detail.md#cards) level draws, 2 units across, turned toward the camera by the Card Shader. |

`MeshHandle.None` (the default) means no mesh. `handle.IsNone` tests for it.

## Imported models

Select an `.fbx` file in the Assets panel to see it in the Properties panel. A live preview of the model sits at the
bottom of the panel, lit like the asset thumbnails: drag it to turn the model, scroll to zoom, and double-click to put
the view back. Above the preview, the collapsible **Model Info** section lists its triangles, meshes, nodes and size,
the materials it was imported with (each with the project `.mat` of the same name that it uses, or a note that there
is none, so those parts draw with the model's vertex colors), its **Rig** (how many bones it has and how many of its
meshes are skinned) and its animations (see [Animator](animator.md)). Meshes that bend with bones are drawn by a
[Skinned Mesh Renderer](skinned-mesh-renderer.md). Meshes named `_LOD0`, `_LOD1`... become
[levels of detail](level-of-detail.md#meshes-with-levels), and **Generate LODs** makes them for you.

To make the preview bigger or smaller, drag the grip at the top of the bottom block, just above Model Info. Only the
preview changes size: Model Info and the animation player keep their height and move with it. Double-click the grip to
go back to the automatic size (square, at most half the panel). The editor remembers the height, and the same preview
in an animation clip's Properties uses it too.

## Meshes made by scripts

`MeshData` is a mesh a script builds: corner positions and the triangles between them, with optional normals,
texture coordinates and colors. Its `Handle` goes in `MeshRenderer.Mesh`. Many renderers can share one `MeshData`,
and they are drawn together in one instanced draw.

| Member | What it does |
| --- | --- |
| `new MeshData(name)` | An empty mesh. |
| `MeshData.Cylinder(sides, radius, height, smooth)` | A cylinder or prism standing on the XZ plane, centered on the origin, with caps: 6 sides is a hexagon, 32 or more looks round (`smooth: true` lights the sides as one round surface). |
| `SetTriangles(positions, triangles, normals, uvs, colors)` | Sets the shape: every three entries of `triangles` are indices into `positions`. The rest are per corner and optional: without normals every triangle is lit flat (faceted). Renderers show the change on the next frame. |
| `SetTriangles(positions, triangles, normals, uvs, colors, edgeFades)` | The same, with how far each corner fades into the ground (0 to 1, one per position), for materials with **Fade Edges Into Ground**: see [Soft edges](spline-mesh.md#soft-edges). |
| `Clear()` | Removes every triangle. |
| `Handle` | What `MeshRenderer.Mesh` takes. |
| `TriangleCount`, `Bounds`, `Revision` | How many triangles, the box around them, and a number that goes up at every change. |
| `Dispose()` | Frees the mesh; renderers still using it draw nothing. |
| `SetLods(levels, screenSizes)` | Gives the mesh [levels of detail](level-of-detail.md#meshes-with-levels): other meshes drawn in its place as it gets smaller on screen. |
| `GenerateLods(levels)` | Makes up to `levels` cheaper versions of the mesh (about half the triangles each) and uses them as its levels. |

A mesh made while the game plays belongs to that play: Stop frees it. Both sides of every triangle are drawn, so the
order of a triangle's corners does not matter. Colors are RGB from 0 to 1, as a color picker shows them; they show
with no material, or with a material that has **Vertex Colors** on. A [Mesh Collider](colliders.md) on the same
object takes its shape from the mesh when the collider is added or enabled.

## Materials

A material is a `.mat` file in the project (Assets panel > right click > **Create > Material**): base color, metallic,
roughness, normal, occlusion and emissive maps, alpha. Its **Alpha Mode** is **Opaque**, **Masked** (cut out below
the cutoff: leaves, fences) or **Transparent** (see-through: glass, holograms; see
[Transparent materials](transparency.md)). Curtains, lampshades and leaves can let light through without being
see-through: see [Light through cloth and leaves](materials.md#light-through-cloth-and-leaves). Set a Mesh Renderer's material by picking it in the inspector,
by dragging the material onto the object, or from a script by assigning the reference. Its **Shading** (Lit or
Unlit), **Tiling** and **Offset**, the **Start From...** presets, and the texture formats and settings are on
[Materials and textures](materials.md). A script can also give the object a material of its own with
`renderer.OwnMaterial()`, or draw with one made in code through `renderer.SetMaterial(material)`: see
[Changing materials from scripts](materials.md#changing-materials-from-scripts).

### Default Material

`BuiltinMaterials.Default` (`"builtin:Default Material"`) is matte, full white and not metallic. The Floor and Cube of a
new scene use it. It shows light and shadow as they are, which suits blocking out a level before it has its own
materials. It is in the Assets panel's [Built-in folder](../editor/built-in-assets.md) and in every Material slot's
list. To change it, make an editable copy and use that instead.

### Built-in reflective materials

Four shiny opaque materials ship with the engine, for trying out reflections without making materials first:

| Reference | What it is |
| --- | --- |
| `BuiltinMaterials.Mirror` (`"builtin:Mirror"`) | A perfect mirror: white metal with no roughness. |
| `BuiltinMaterials.Chrome` (`"builtin:Chrome"`) | Polished chrome, a touch less sharp than a mirror. |
| `BuiltinMaterials.BrushedMetal` (`"builtin:Brushed Metal"`) | Metal rough enough to blur its reflections. |
| `BuiltinMaterials.PolishedFloor` (`"builtin:Polished Floor"`) | A dark, glossy, non-metal floor, like polished stone. |

Pick them in a Mesh Renderer's **Material** slot, or set the reference from a script.

A model's vertex colors (painted in a modeling program and exported with the FBX) are used on their own when a
renderer has no material. To keep them under a material, so that the surface can be glossy or metallic, turn on the
material's **Vertex Colors**: the base color (and base map) is then multiplied with them. One material can then
color a whole low-poly model, or shade water from shallow to deep along its vertices.

A material file is shared by every renderer that uses it. To color or light up one object on its own, use the
renderer's `Tint`, `EmissiveColor` and `EmissiveIntensity`: they change only that object, in the inspector or from a
script, and objects that share a mesh are still drawn together in one instanced draw whatever their tints. One white
material can then serve a whole palette. `Tint` is kept to 8 bits per channel. For a different texture or surface
(metallic, rough), switch the renderer to another material file; it picks up a changed reference on the next frame,
and a material file edited on disk is reloaded automatically.

## Examples

### One material, many colors, and a hit flash

```csharp
using System.Numerics;
using Mantra.Engine;

// A gem that takes its color from a palette (one white material for every gem), and flashes when hit.
public class Gem : Component
{
    public int ColorIndex { get; set; }

    private static readonly Vector3[] Palette =
    [
        new(0.9f, 0.15f, 0.1f), new(0.1f, 0.6f, 0.2f), new(0.15f, 0.3f, 0.9f), new(0.95f, 0.8f, 0.1f),
    ];

    private MeshRenderer? _renderer;
    private float _flash;

    protected override void Start()
    {
        _renderer = GameObject.GetComponent<MeshRenderer>();
        if (_renderer is not null)
            _renderer.Tint = Palette[Math.Abs(ColorIndex) % Palette.Length];
    }

    public void Hit() => _flash = 1f;

    protected override void Update()
    {
        if (_renderer is null || _flash <= 0f)
            return;

        _flash = MathF.Max(0f, _flash - Time.DeltaTime * 4f);   // a quarter-second flash
        _renderer.EmissiveColor = Vector3.One;
        _renderer.EmissiveIntensity = 3f * _flash;
    }
}
```

### A board of hexagonal tiles from one mesh

```csharp
using System.Numerics;
using Mantra.Engine;

// Lays out a hexagonal board of flat hex tiles. Every tile shares one MeshData, so the whole board is one draw.
public class HexBoard : Component
{
    public int Rings { get; set; } = 5;
    public float TileRadius { get; set; } = 0.5f;
    public string TileMaterial { get; set; } = "";

    private MeshData? _tile;

    protected override void Start()
    {
        _tile = MeshData.Cylinder(sides: 6, radius: TileRadius * 0.95f, height: 0.15f, name: "Hex Tile");

        float width = MathF.Sqrt(3f) * TileRadius;   // distance between neighbouring centres
        for (int q = -Rings; q <= Rings; q++)
        {
            for (int r = Math.Max(-Rings, -q - Rings); r <= Math.Min(Rings, -q + Rings); r++)
            {
                GameObject tile = Scene.CreateGameObject($"Tile {q},{r}", Transform);
                tile.Transform.LocalPosition = new Vector3(width * (q + r * 0.5f), 0f, 1.5f * TileRadius * r);
                tile.Transform.LocalRotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathF.PI / 6f);   // pointy side forward
                MeshRenderer renderer = tile.AddComponent<MeshRenderer>();
                renderer.Mesh = _tile.Handle;
                renderer.Material = TileMaterial;
            }
        }
    }
}
```

### A shape of your own

```csharp
using System.Numerics;
using Mantra.Engine;

// A square pyramid built from five corners, each with its own color (blended across the faces).
public class Pyramid : Component
{
    protected override void Start()
    {
        var mesh = new MeshData("Pyramid");
        Vector3[] corners =
        [
            new(-0.5f, 0f, -0.5f), new(0.5f, 0f, -0.5f), new(0.5f, 0f, 0.5f), new(-0.5f, 0f, 0.5f),   // base
            new(0f, 1f, 0f),                                                                       // tip
        ];
        int[] triangles =
        [
            0, 1, 2, 0, 2, 3,   // base
            0, 1, 4, 1, 2, 4, 2, 3, 4, 3, 0, 4,
        ];
        Vector3[] colors = [new(1f, 0.3f, 0.2f), new(1f, 0.8f, 0.2f), new(0.3f, 0.8f, 0.3f), new(0.2f, 0.5f, 1f), Vector3.One];
        mesh.SetTriangles(corners, triangles, colors: colors);

        (GameObject.GetComponent<MeshRenderer>() ?? GameObject.AddComponent<MeshRenderer>()).Mesh = mesh.Handle;
    }
}
```

### Building a visible object from code

```csharp
using System.Numerics;
using Mantra.Engine;

// Builds a little tower of cubes when the game starts. Pick a material for the cubes in the inspector (optional).
public class TowerBuilder : Component
{
    public int Height { get; set; } = 5;
    [Asset(".mat")] public string CubeMaterial { get; set; } = "";

    protected override void Start()
    {
        for (int i = 0; i < Height; i++)
        {
            GameObject cube = Scene.CreateGameObject($"Block {i + 1}", Transform);   // a child of this object
            cube.Transform.LocalPosition = new Vector3(0f, i + 0.5f, 0f);
            cube.Transform.LocalRotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, i * 0.2f);

            MeshRenderer renderer = cube.AddComponent<MeshRenderer>();
            renderer.Mesh = BuiltinMeshes.Cube;
            renderer.Material = CubeMaterial;
        }
    }
}
```

### Spawning an imported model

An FBX file imports as a tree of nodes and one or more meshes; `ModelMesh` picks which mesh a renderer draws.
`ModelInstances.Instantiate` builds the whole model as GameObjects, with a Mesh Renderer per mesh, the same way
dragging an FBX into the scene does:

```csharp
using System.Numerics;
using Mantra.Engine;

// Spawns a copy of an imported model in front of this object each time Interact is pressed. Pick the .fbx.
public class ModelSpawner : Component
{
    [Asset(".fbx")] public string Model { get; set; } = "";
    [Asset(".mat")] public string Material { get; set; } = "";   // used for every mesh; "" for vertex colors

    private int _spawned;

    protected override void Update()
    {
        if (!Input.Action("Interact").WasPressedThisFrame || Model.Length == 0)
            return;

        // Loads (and imports, the first time) the model; null if the file is missing or broken.
        if (ModelLibrary.Load(Model) is not { } data)
            return;

        _spawned++;
        GameObject copy = ModelInstances.Instantiate(Scene, data, Model, $"Model {_spawned}",
            materialFor: _ => Material);   // gets each mesh's FBX material name; returns the .mat to use

        copy.Transform.Position = Transform.Position + Transform.Forward * (2f + _spawned);
    }
}
```

`ModelLibrary.Load(reference)` returns the model's `ModelData`: its `Meshes` (each with a `Name`, the FBX
`MaterialName` and its vertices) and its `Nodes` (the FBX hierarchy).

### Hiding, showing and swapping

```csharp
using Mantra.Engine;

// A traffic light: cycles three lamp objects through materials. Pick the lamps and the two materials.
public class TrafficLight : Component
{
    public MeshRenderer? Red { get; set; }
    public MeshRenderer? Amber { get; set; }
    public MeshRenderer? Green { get; set; }
    [Asset(".mat")] public string LitMaterial { get; set; } = "";
    [Asset(".mat")] public string UnlitMaterial { get; set; } = "";
    public float SecondsPerPhase { get; set; } = 3f;

    private float _timer;
    private int _phase;

    protected override void Start() => Show();

    protected override void Update()
    {
        _timer += Time.DeltaTime;
        if (_timer < SecondsPerPhase)
            return;

        _timer = 0f;
        _phase = (_phase + 1) % 3;
        Show();
    }

    private void Show()
    {
        Set(Green, _phase == 0);
        Set(Amber, _phase == 1);
        Set(Red, _phase == 2);
    }

    private void Set(MeshRenderer? lamp, bool lit)
    {
        if (lamp is not null)
            lamp.Material = lit ? LitMaterial : UnlitMaterial;
    }
}
```

To hide an object without destroying it, disable its renderer (`renderer.Enabled = false`): it stops being drawn,
while its colliders and scripts carry on. To switch the whole object off, use `GameObject.SetActive(false)`.

For a material that glows, set its **Emissive** color and intensity. Emissive surfaces light up in the image but do not
light other objects, except through baked lighting ([Probe Volume](probes.md)).
