# Terrain and Terrain Collider

**Terrain** draws ground from a height map: hills, mountains and valleys, painted with up to four layers (grass, rock,
dirt, snow), with holes cut wherever you want an opening. **Terrain Collider** makes that ground solid. Together they
cover anything from one small flat field for a stylized game to many kilometers of open world.

A terrain draws its detail level by level on the GPU: full detail near the camera, coarser with distance, blended
smoothly so nothing pops and no cracks open. Its cost follows how much of the screen it covers, not how big it is, so
a far-off mountain range costs about as much as a near hill.

## Making a terrain

Right click in the Hierarchy > **Create 3D Object > Terrain**. This makes a new `.terrain` file in the Assets panel's
current folder (one flat tile, 128 x 128 m at 0.5 m between samples) and an object with a Terrain and a Terrain
Collider, centered on the parent (or the world origin).

## How a terrain is stored

A terrain file holds a grid of **samples**: a height in meters every `Spacing` meters (0.5 m by default) across the
ground. The samples are grouped in **tiles** of 256 x 256 squares. A terrain can have any number of tiles, in any
layout (a long valley, an island, an L shape), and grows by adding tiles. Neighbouring tiles share the samples along
their common edge, so there is never a seam between them.

Each sample also holds:

- **paint**: four weights, one per layer, saying how much of each layer covers the ground there;
- **a hole flag**: a square with any open corner is open. Nothing is drawn there and nothing collides with it, so a
  hole is the entrance to a cave or a tunnel built from ordinary meshes below.

| Spacing | One tile covers | 16 x 16 tiles cover |
| --- | --- | --- |
| 0.25 m | 64 m | 1 km |
| 0.5 m (default) | 128 m | 2 km |
| 1 m | 256 m | 4 km |
| 2 m | 512 m | 8 km |

## Terrain properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Data` | `string` (asset, `.terrain`) | `""` | The terrain file to draw. |
| `RuntimeData` | `TerrainData` | `null` | A terrain made or loaded in code. When set, it is drawn instead of `Data`. Not saved with the scene. |
| `Layer1Material` .. `Layer4Material` | `string` (asset, `.mat`) | `""` | Each layer's material. `""`: the layer's built-in surface (see below). |
| `Layer1Color` .. `Layer4Color` | `Vector3` (color) | white | Multiplies the layer's colors (linear RGB). White keeps them as they are. |
| `BuiltinSurfaces` | `bool` | `true` | Whether layers with no material use the built-in surfaces. Off, they are plain surfaces in the layer's color: set the colors for flat-shaded or stylized ground. |
| `Layer1Size` .. `Layer4Size` | `float` | 4, 8, 4, 8 | How many meters the layer's textures span before they repeat. |
| `CastShadows` | `bool` | `true` | Whether the terrain casts shadows from the sun. |
| `Detail` | `float` (advanced) | `1` | How far each detail level reaches: 1 is the least detail that still blends seamlessly, 2 keeps full detail twice as far. Clamped to 1..4. |

Only the GameObject's **position** places the terrain. A terrain is never rotated or scaled, so its heights stay in
meters and its grid lines up with the world. The first sample of tile (0, 0) sits at the object's position.

Layer textures are tiled across the world, not per tile, so they continue across tile edges without a break. A
layer's material can use every map a material has (base color, metallic and roughness, normal, occlusion).

## Built-in surfaces

A new terrain looks like ground straight away: each layer with no material uses a built-in surface, with a color
image, a normal map and roughness, made by the engine itself when it is first needed (nothing to import or license).

| Layer | Built-in surface |
| --- | --- |
| 1 | Grass: short grass in clumps, with yellowed and darker patches. |
| 2 | Rock: weathered stone with cracks, grain and a little lichen. |
| 3 | Dirt: packed earth with pebbles and half-buried stones. |
| 4 | Snow: soft drifts, slightly blue in the hollows. |

Tint a surface with its layer's color (a drier grass, a redder rock), change how often it repeats with the layer's
size, or replace it with a material of your own. `TerrainLayerTextures.Generate(TerrainSurface.Rock, 1024)` returns the
images themselves, to save or to use elsewhere. The ground also gets a slow light and dark variation over tens to
hundreds of meters, so the repeating textures do not show as a pattern.

## Terrain methods

| Member | Description |
| --- | --- |
| `TerrainData` | The data being drawn: `RuntimeData`, else the loaded `Data` file, else `null`. |
| `Origin` | The world position of the terrain's first sample (its object's position). |
| `HeightAt(Vector3 worldPosition)` | The ground height under a world point, or `null` off the terrain or over a hole. |
| `WorldBounds` | The world-space box around the whole terrain, or `null` when it has no tiles. |
| `Raycast(Ray ray, float maxDistance)` | Where a world-space ray first hits the ground (in units of its direction), or `null`. Rays pass through holes. |

`HeightAt` and `Raycast` follow the same triangles that are drawn and collided with, so an object placed with them
sits exactly on the visible ground.

## Terrain Collider

Add a Terrain Collider next to a Terrain to make it solid. It has no settings of its own beyond those every collider
has (`IsTrigger`, `Material`; see [Colliders](colliders.md)). It always takes its shape and place from the Terrain on
the same GameObject, so `Center` is not used.

- It is always static: the ground never moves.
- Holes are open: bodies and character controllers fall through them.
- When the terrain is edited, only the tiles that changed are rebuilt, on the next physics step.
- Raycasts and other queries (`Scene.Physics.Raycast`, ...) hit it like any collider.

## TerrainData

`TerrainData` is the terrain itself, the same thing a `.terrain` file holds. Make one in code and give it to a
Terrain's `RuntimeData`, or load one with `TerrainData.Load(path)`. Positions here are in the terrain's own space:
meters from its first sample.

| Member | Description |
| --- | --- |
| `new TerrainData(float spacing = 0.5f)` | An empty terrain with that many meters between samples. |
| `Spacing`, `TileSize` | Meters between samples, and across one tile (256 x `Spacing`). |
| `AddTile(int x, int z, float height = 0)` | Adds tile (x, z). A tile next to existing ones starts from their edges, so it joins them smoothly; a lone tile is flat at `height`. |
| `RemoveTile(int x, int z)` | Removes a tile. |
| `GetTile(int x, int z)`, `Tiles`, `TileCount` | The tiles. A `TerrainTile` has `Heights`, `Holes` and `Paint` arrays of 257 x 257 samples. |
| `SetHeight(long sx, long sz, float height)` | Sets one sample's height, counted in samples from the first one, in every tile that shares it. |
| `SetHole(long sx, long sz, bool open)` | Opens or closes the ground at one sample. |
| `MarkChanged(TerrainTile tile)` | Call after writing a tile's arrays directly, so the terrain is drawn and collided with again. |
| `TryGetHeight(float x, float z, out float height)` | The height at a point; false off the terrain or over a hole. |
| `GetNormal(float x, float z)`, `IsHole(float x, float z)` | The surface direction, and whether a point is open. |
| `Raycast(Ray ray, float maxDistance, out float distance)` | The first hit along a ray, in the terrain's space. |
| `Save(string path)`, `Load(string path)` | Writes and reads `.terrain` files (compressed). |

## Generating terrain

`TerrainGenerator.Generate(data, settings)` fills every tile with hills, ridged mountains and valleys from a seed, and
paints them: grass (layer 1) by default, rock (layer 2) on slopes steeper than about 35 degrees, dirt (layer 3) on low
flat ground, snow (layer 4) above the snow line. The same seed and settings always make the same terrain.

| Setting | Default | Description |
| --- | --- | --- |
| `Seed` | `1` | Picks the shape. |
| `Height` | `400` | The height of the tallest mountains, in meters. |
| `FeatureSize` | `2000` | The size of the largest features (mountain ranges), in meters. |
| `Ridges` | `0.6` | 0: only rolling hills; 1: only sharp ridged mountains. |
| `Warp` | `0.35` | How much shapes are bent into natural curves. |
| `SnowLine` | `300` | Height above which snow is painted. |

`TerrainGenerator.Paint(data, snowLine)` repaints from the heights alone, and `TerrainGenerator.Pack(a, b, c, d)` turns
four layer weights into the value a `Paint` sample holds.

## Heightmaps

A heightmap is a grayscale image of a terrain seen from above: black is the lowest ground, white the highest. Most
terrain tools and map sites can make one.

**Importing.** Put the image in the project (a PNG, or a RAW/R16 file of 16-bit little-endian values with as many rows
as columns), right-click it in the Assets panel and pick **Create Terrain from Heightmap...**. Choose the spacing between
samples in meters and the heights black and white stand for, then **Create**. The terrain file goes beside the image,
with one sample per pixel and as many tiles as cover it (a 1025 x 1025 image makes 4 x 4 tiles of 256 quads; a 1024 x
1024 one too, its last row repeated), and a new object shows it, centred, with a Terrain Collider. Edit > Undo removes
the object. The top row of the image becomes the terrain's +Z edge, so the map reads as seen from above with +Z up the page. Use a 16-bit PNG where you can:
an 8-bit image has only 256 height steps, which shows as terracing on tall terrain.

**Exporting.** Pick **Export Heightmap** from the Terrain component's menu (the dots at its right). It writes a 16-bit
PNG of every tile beside the terrain file, black at the terrain's lowest point and white at its highest, and the
status bar says which heights those are. The file remembers them too, so importing it again starts with the same
values and rebuilds the same ground.

From code, `TerrainHeightmap` does the same:

```csharp
using Mantra.Engine;

public static class HeightmapTools
{
    // A 2 km island from a 2049 x 2049 heightmap: 1 m apart, sea floor at -20 m, peaks at 600 m.
    public static TerrainData Island(string path) => TerrainHeightmap.Load(path).ToTerrain(1f, -20f, 600f);

    // The terrain's heights as a 16-bit PNG, and the heights black and white stand for.
    public static (float Min, float Max) Export(TerrainData data, string path)
    {
        TerrainHeightmap map = TerrainHeightmap.FromTerrain(data);
        System.IO.File.WriteAllBytes(path, map.EncodePng());
        return map.Range!.Value;
    }
}
```

| `TerrainHeightmap` member | Description |
| --- | --- |
| `Load(path)`, `Decode(bytes, extension)` | Reads a PNG (any bit depth; gray, or the red channel of color) or RAW/R16 file. |
| `Width`, `Height`, `Values` | The size, and the values row by row, 0 (black) to 65535 (white). |
| `Range` | For a PNG written by `EncodePng`, the heights black and white stand for; otherwise null. |
| `ToTerrain(spacing, minHeight, maxHeight)` | A new `TerrainData` with one sample per pixel. |
| `FromTerrain(data)` | The heightmap of a terrain's heights, over all its tiles. |
| `EncodePng()`, `EncodeRaw()` | The heightmap as a 16-bit gray PNG (with its `Range`) or as RAW. |

## Examples

### A generated island of hills

```csharp
using System.Numerics;
using Mantra.Engine;

// Makes a 1 x 1 km generated terrain when the game starts, centered on this object, and makes it solid.
public class HillsMaker : Component
{
    public int Seed { get; set; } = 42;
    public float MountainHeight { get; set; } = 120f;

    protected override void Start()
    {
        var data = new TerrainData(spacing: 1f);           // 256 m tiles
        for (int z = 0; z < 4; z++)
        {
            for (int x = 0; x < 4; x++)
                data.AddTile(x, z);
        }

        TerrainGenerator.Generate(data, new TerrainGenerator.Settings
        {
            Seed = Seed,
            Height = MountainHeight,
            FeatureSize = 600f,
            SnowLine = MountainHeight * 0.8f,
        });

        GameObject ground = Scene.CreateGameObject("Hills");
        ground.Transform.Position = Transform.Position - new Vector3(512f, 0f, 512f);
        Terrain terrain = ground.AddComponent<Terrain>();
        terrain.RuntimeData = data;
        ground.AddComponent<TerrainCollider>();
    }
}
```

### Placing objects on the ground

```csharp
using System.Numerics;
using Mantra.Engine;

// Drops a ring of cubes onto the terrain on the same object, each sitting exactly on the ground.
public class RingOfStones : Component
{
    public int Count { get; set; } = 12;
    public float Radius { get; set; } = 20f;

    protected override void Start()
    {
        Terrain? terrain = GameObject.GetComponent<Terrain>();
        if (terrain?.WorldBounds is not { } bounds)
            return;

        Vector3 center = (bounds.Min + bounds.Max) * 0.5f;
        for (int i = 0; i < Count; i++)
        {
            float angle = i * MathF.Tau / Count;
            var at = center + new Vector3(MathF.Cos(angle), 0f, MathF.Sin(angle)) * Radius;
            if (terrain.HeightAt(at) is not { } ground)
                continue;   // off the terrain, or over a hole

            GameObject stone = Scene.CreateGameObject($"Stone {i + 1}");
            stone.Transform.Position = new Vector3(at.X, ground + 0.5f, at.Z);
            stone.AddComponent<MeshRenderer>().Mesh = BuiltinMeshes.Cube;
        }
    }
}
```

### Opening a cave entrance

```csharp
using System.Numerics;
using Mantra.Engine;

// Cuts a round hole in the terrain on the same object, at a world position, when the game starts.
// Build the cave below it from meshes; players and bodies fall through the opening.
public class CaveEntrance : Component
{
    public Vector3 Center { get; set; } = new(10f, 0f, 10f);
    public float Radius { get; set; } = 3f;

    protected override void Start()
    {
        Terrain? terrain = GameObject.GetComponent<Terrain>();
        if (terrain?.TerrainData is not { } data)
            return;

        // World meters to sample numbers.
        Vector3 local = Center - terrain.Origin;
        long cx = (long)MathF.Round(local.X / data.Spacing), cz = (long)MathF.Round(local.Z / data.Spacing);
        long r = (long)MathF.Ceiling(Radius / data.Spacing);

        for (long z = cz - r; z <= cz + r; z++)
        {
            for (long x = cx - r; x <= cx + r; x++)
            {
                if ((x - cx) * (x - cx) + (z - cz) * (z - cz) <= r * r)
                    data.SetHole(x, z, true);
            }
        }
    }
}
```

Edits made in Play Mode change the loaded terrain for everyone using that file until it is reloaded. To keep them,
call `data.Save(path)`.
