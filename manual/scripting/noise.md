# Noise

`Noise` makes smooth random patterns: rolling hills, ridged mountains, wandering coastlines, cracks and stones,
flickering lights, wind gusts. It is the same noise the terrain generator, the terrain brushes and the built-in
terrain textures use, so shapes you make in scripts match the ones the editor makes.

Every function is **deterministic**: the same point and seed always give the same value, on every machine, so a whole
landscape can be stored as its seed. The functions are safe to call from several threads at once.

## Size and seed

Noise has features about one unit across. Divide the position by the size you want:

<!-- fragment -->
```csharp
float h = Noise.Fractal(x / 50f, z / 50f);   // hills about 50 m apart
```

The seed picks a different pattern of the same character. Use different seeds for things that should not line up
(the height and the moisture of a map, say).

## The functions

| Function | Range | Description |
| --- | --- | --- |
| `Gradient(x, y, seed = 0)` | about -1..1 | One layer of smooth (Perlin-style) noise. 0 at every whole-number point. |
| `Fractal(x, y, seed = 0, octaves = 5, gain = 0.5f)` | about -1..1 | Several layers of `Gradient`, each about twice as fine and `gain` times as strong as the last: natural detail at every scale. Lower `gain` is smoother. |
| `Fractal(Vector2 p, seed, FractalSettings)` | about -1..1 | The same with every setting: `Octaves`, `Lacunarity` (how much finer each layer is, about 2) and `Gain`. |
| `Ridged(x, y, seed = 0, octaves = 6, gain = 0.5f)` | 0..1 | Sharp crests where the noise crosses zero, like mountain ridges, with finer ridges mostly on the high ground. |
| `Ridged(Vector2 p, seed, FractalSettings)` | 0..1 | The same with every setting. |
| `Warp(Vector2 p, amount, seed = 0, scale = 2f, octaves = 3)` | a point | Domain warp: `p` moved by up to about `amount` along a slow noise. Read any noise at the warped point to bend straight ridges and round blobs into flowing shapes. |
| `Cellular(x, y, seed = 0)` | distances | Worley noise: the distances `(F1, F2)` to the nearest and second-nearest of one random point per cell. `F2 - F1` is near 0 on the borders between cells: cracks, stones, scales. |
| `GradientTiled`, `FractalTiled(u, v, cells, octaves, seed)`, `CellularTiled(u, v, cells, seed)` | as above | Versions that repeat exactly: (u, v) in 0..1 covers one tile of `cells` features each way, for seamless textures. |
| `Hash(x, y, seed)`, `Value01(x, y, seed)` | 32 bits, 0..1 | A random number per whole-number point: white noise, one value per cell. |
| `Mix(uint)` | 32 bits | Mixes the bits of a number (a fast integer hash). |

`Noise.FractalSettings.Default` is 5 octaves, lacunarity 2.03, gain 0.5.

## Example: an island

Shapes every tile of the terrain on the same object into an island: fractal hills, bent by a warp, sinking into the
sea toward the edges, with ridged mountains in the middle.

```csharp
using System.Numerics;
using Mantra.Engine;

public class IslandMaker : Component
{
    public int Seed = 7;
    public float Height = 80f;      // meters, at the highest
    public float Size = 400f;       // meters across, from the terrain's first sample

    protected override void Start()
    {
        if (GameObject.GetComponent<Terrain>()?.TerrainData is not { } data)
            return;

        uint seed = (uint)Seed;
        const int n = TerrainData.TileSamples;
        foreach (TerrainTile tile in data.Tiles)
        {
            for (int z = 0; z < n; z++)
            {
                for (int x = 0; x < n; x++)
                {
                    // Meters from the first sample, then -1..1 across the island, bent so the coast wanders.
                    float mx = (tile.X * TerrainData.TileQuads + x) * data.Spacing;
                    float mz = (tile.Z * TerrainData.TileQuads + z) * data.Spacing;
                    Vector2 p = new Vector2(mx, mz) / Size * 2f - Vector2.One;
                    Vector2 bent = Noise.Warp(p * 3f, 0.6f, seed) / 3f;

                    float hills = Noise.Fractal(bent.X * 4f, bent.Y * 4f, seed) * 0.5f + 0.5f;
                    float peaks = Noise.Ridged(bent.X * 3f, bent.Y * 3f, seed + 1);
                    float land = 1f - Math.Clamp(bent.Length(), 0f, 1f);   // 1 in the middle, 0 at the coast

                    tile.Heights[z * n + x] = (hills * 0.4f + peaks * 0.6f * land) * land * Height - 5f;
                }
            }

            data.MarkChanged(tile);   // the arrays were written directly: redraw and rebuild the collider
        }
    }
}
```

## Example: a flickering torch

Noise over time makes motion that wanders without repeating, smoother than random numbers.

```csharp
using Mantra.Engine;

public class Flicker : Component
{
    public float BaseIntensity = 2f;
    public float Speed = 3f;

    private Light? _light;
    private uint _seed;

    protected override void Start()
    {
        _light = GameObject.GetComponent<Light>();
        _seed = (uint)GameObject.Name.Length * 7919u;   // each torch name flickers its own way
    }

    protected override void Update()
    {
        if (_light is null)
            return;

        float n = Noise.Fractal(Time.ElapsedTime * Speed, 0.5f, _seed, octaves: 3);
        _light.Intensity = BaseIntensity * (1f + 0.3f * n);
    }
}
```
