# Terrain Modifiers

A **Terrain Modifier** changes the ground in one place without changing the saved terrain: it flattens a pad for a
house, cuts a road into a hillside, paints a parking lot, clears the trees and grass off it. Turn the modifier off, or delete it, and the ground is
exactly as it was. Move it, resize it or bend its spline, and the ground follows at once.

Use modifiers for anything that sits on the land and might move: buildings, roads, yards, ramps, quarries. Use the
[terrain brushes](terrain.md#sculpting-and-painting) for the land itself.

## Saved ground and the ground as drawn

Every terrain has two versions of its ground wherever a modifier reaches:

- **The saved ground**: what the `.terrain` file holds, and what the brushes, generators and `SetHeights` change.
- **The ground as drawn**: the saved ground with every enabled modifier over it applied, one after the other.

Everything you see and touch uses the ground as drawn: drawing, shadows, the [Terrain Collider](terrain.md#terrain-collider),
raycasts, `HeightAt`, grass and trees (they sit on the new ground), ray tracing, and the far, coarse terrain of a
[big terrain](terrain-streaming.md). Saving the terrain writes only the saved ground. The modifiers themselves are
components, saved with the scene like any other.

Where no modifier reaches, nothing extra is kept: a terrain keeps a second copy only of the tiles a modifier touches.
Under the Terrain component's header, Properties says how many tiles modifiers change and the memory those copies
take.

Modifiers work in the editor and while playing, on clients and on a dedicated server alike, so every player stands
on the same ground. A game build writes them into the game's copy of the terrain, so in the game they cost nothing
(see [Baking modifiers into the terrain](#baking-modifiers-into-the-terrain)).

## Terrain Flatten

**Terrain Flatten** is the modifier that comes with Mantra. It flattens the ground under a rectangle or along a
spline, blends it back into the land around, and can paint it with one of the terrain's layers.

### A building pad

1. Make an empty object and put it where the pad goes. Its height sets the pad's level.
2. **Add Component > Environment > Terrain Flatten**.
3. Set **Size** to the pad's width and depth in meters, and turn the object to line it up.
4. Set **Falloff** to how far the ground slopes back to its own shape past the edge (a bank).
5. Optional: set **Paint Layer** to a layer (say your dirt or gravel) to paint the pad.

Trees, rocks and bushes standing on the pad are hidden, and no grass grows on it (see [Trees and grass](#trees-and-grass)).

While the object is selected, the Scene view draws the pad's rectangle in orange at its height, the edge of the
falloff faintly around it, and a faint box around all the ground it can change.

### A road or a path

1. Make a [Spline](spline.md) (Hierarchy right click > **Create Spline**) and draw the road's line with the Spline
   tool. Each point's **Width** is the road's width there: turn on **Show Widths** to see and drag them.
2. Add **Terrain Flatten** to the same object and set **Shape** to **Spline**.
3. The ground is flattened along every curve at the curve's own height, so the road climbs and falls with its points.
   Raise or lower points to grade the road; hold **Ctrl** while dragging a point to drop it onto the ground.

Every edit of the spline reshapes the ground as you drag, and each is one step of **Edit > Undo**.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Shape` | `TerrainFlattenShape` | `Box` | **Box**: a rectangle at the object's height. **Spline**: a strip along the Spline on the same object, each point's Width wide, at the curve's height. |
| `Size` | `Vector2` | `10, 10` | Box only: the rectangle's size in meters along the object's X and Z (times its scale). |
| `Falloff` | `float` | `4` | Meters past the edge over which the ground blends back to its own shape. 0 makes a sharp step. |
| `Strength` | `float` | `1` | How far the ground moves toward the shape's height: 1 all the way, 0.5 half way. |
| `Mode` | `TerrainFlattenMode` | `Flatten` | **Flatten**: up or down. **Raise Only**: fills hollows and leaves higher ground alone. **Lower Only**: cuts into higher ground and leaves hollows alone. |
| `PaintLayer` | `int` | `0` | The [terrain layer](terrain.md#terrain-layers) painted inside the shape, picked by name, or None to leave the paint alone. In a script, the layer's `Id` + 1, or 0 for none. |
| `PaintFalloff` | `float` | `1` | Meters past the edge over which the paint fades out. |
| `HideObjects` | `bool` | `true` | Hides the placed objects (trees, rocks, bushes) standing inside the shape and the inner half of the falloff. |
| `GrassAmount` | `float` | `0` | How much grass grows inside the shape: 0 none, 1 all of it. It grows back over the falloff. |
| `Order` | `int` | `0` | Where this modifier comes among others over the same ground: lower first. See below. |
| `BakeOnBuild` | `bool` | `true` | Write this modifier into the game's terrain when building. Turn it off for a modifier that changes while playing. See [In a game build](#in-a-game-build). |

## Trees and grass

A modifier can also say what grows on its ground: it can hide the [placed objects](foliage.md) (trees, rocks, bushes)
standing there and thin the grass. Like the ground, the terrain's saved foliage is never changed: turn the modifier
off, or **Hide Objects**, and the trees are back where they were. Painting foliage still changes the saved foliage,
and the brush places no objects where a modifier hides them.

Objects are hidden even far away, on parts of a [big terrain](terrain-streaming.md) that aren't in memory, so a road
cut through a forest stays clear when you see it from a distant hill. Working that out for parts not in memory
happens in the background, so after opening a scene or moving a modifier the far trees can take a moment to go.

## Several modifiers over the same ground

Modifiers apply one after the other, lowest **Order** first, so a higher one works on what the lower ones made. A
house pad with Order 1 placed on a road with Order 0 is flattened to its own height on top of the road. Modifiers with
the same Order apply in the order they were loaded.

## Terrains that modifiers leave alone

A modifier changes every terrain its area reaches. With two terrains over each other, such as a detailed map and a
coarse backdrop a few meters under it that carries the land on past the map's edge, a road shapes both: the backdrop
is lifted to the road's height too, and its big triangles can show through the road and its banks.

To prevent that, select the backdrop terrain and turn off **Use Modifiers** in its Terrain component. Every modifier
then leaves it alone, in the editor, in the game and in a game build, and its ground is drawn as saved. From code, set
`Terrain.UseModifiers`.

## Sculpting and painting under a modifier

The brushes always change the saved ground, even where a modifier covers it. The modifier is then applied again over
the new shape, so under a fully flattened pad you see no change while you sculpt, and in its falloff you see the
blend of both. Turn the modifier off to see or sculpt the saved ground beneath it.

## Baking modifiers into the terrain

Baking writes what modifiers change into the saved ground, so the terrain itself holds the flattened pads, the
painted roads and the cleared trees. The ground looks the same; it just no longer needs the modifier to work out.

### In a game build

A game build bakes the modifiers of each scene into the game's copy of its terrain, so a road costs nothing while
playing and every player, client or dedicated server, has exactly the same ground. The terrain in your project stays
as it is, and the modifiers stay in the scene, so you keep moving and editing them in the editor.

In the game, a baked modifier knows its ground is already in the terrain and leaves it alone: moving it from code
won't change the ground there. For a modifier that should change while playing (a pad that appears when the player
builds a house, a crater), turn off its **Bake On Build**: it then runs in the game just as in the editor.

The build's messages say what was baked, for example `Baked 12 Terrain Modifiers into Terrains/World.terrain (40 tiles
changed)`. Turn off **Bake Modifiers** in the [Build panel](../editor/building.md#options) to ship the terrains as
they are and run every modifier in the game.

A terrain is baked only when one scene uses it with one Terrain component. When two scenes (or two Terrain
components) draw the same terrain file, its modifiers aren't baked, the build's messages say so, and they run in the
game.

### Bake into Terrain

To make a modifier's change part of the terrain for good, select the modifier and click **Bake into Terrain** at the
bottom of its section in Properties. Its change goes into the saved ground of every terrain it touches, the trees
it hides are deleted and the grass it thins is thinned, and the modifier is turned off. You can then sculpt the
ground it made with the brushes, or delete the modifier. It is one step of **Edit > Undo**, and the terrain saves
with the scene.

Other modifiers over the same ground stay as they were and apply over the new ground.

From code, `TerrainData.BakeModifiers(modifiers)` does the same for the modifiers given (turn them off afterward,
or they apply twice).

## Writing your own modifier

Derive from `TerrainModifier` and fill in two methods:

- `GetAreas` adds the world-space boxes your modifier may change. Seen from above they must cover every sample it
  changes; their height range must hold every height it can make.
- `Prepare` returns the work: a function that changes one `TerrainModifierGrid` (one tile of 257 x 257 samples) at a
  time. It runs on worker threads, several tiles at once, so it must only read what it copied when it was prepared,
  never the scene.

Moving the object, turning it on or off, and changing its fields in Properties are noticed by themselves. When code
changes something the work depends on, call `MarkChanged()`.

This modifier digs a round pond into the ground: a smooth bowl whose rim is at the object's height. It only ever
lowers the ground, so it never makes a wall where the land is already lower.

```csharp
using System.Numerics;
using Mantra.Engine;

public class RoundPond : TerrainModifier
{
    public float Radius = 6f;   // meters
    public float Depth = 1.5f;  // meters below the rim at the middle

    // It only reshapes the ground: no need to look at trees far away.
    protected override bool MayHideObjects => false;

    protected override void GetAreas(List<Bounds> areas)
    {
        Vector3 center = Transform.Position;
        areas.Add(new Bounds(
            new Vector3(center.X - Radius, center.Y - Depth, center.Z - Radius),
            new Vector3(center.X + Radius, center.Y, center.Z + Radius)));
    }

    protected override Action<TerrainModifierGrid>? Prepare()
    {
        // Copies of everything the work reads: it runs later, on other threads.
        Vector3 center = Transform.Position;
        float radius = Radius, depth = Depth;
        if (radius <= 0f || depth <= 0f)
            return null;

        return grid =>
        {
            if (!grid.Overlap(center.X - radius, center.Z - radius, center.X + radius, center.Z + radius,
                    out int x0, out int z0, out int x1, out int z1))
                return;

            Span<float> heights = grid.Heights;
            for (int z = z0; z <= z1; z++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float dx = grid.WorldX(x) - center.X, dz = grid.WorldZ(z) - center.Z;
                    float d = MathF.Sqrt(dx * dx + dz * dz) / radius;
                    if (d >= 1f)
                        continue;

                    float bowl = grid.ToHeight(center.Y - depth * (0.5f + 0.5f * MathF.Cos(d * MathF.PI)));
                    int i = TerrainModifierGrid.Index(x, z);
                    heights[i] = MathF.Min(heights[i], bowl);
                }
            }
        };
    }
}
```

### TerrainModifier

| Member | Description |
| --- | --- |
| `Order` | Where this modifier comes among others over the same ground: lower first. |
| `BakeOnBuild` | Whether a game build writes this modifier into the game's terrain. `true` by default. |
| `MarkChanged()` | Says that the work or areas changed: the ground under the old and new areas is worked out again at the next frame. Cheap; call it as often as you like. |
| `GetAreas(List<Bounds> areas)` | Override: adds the world-space boxes the modifier may change. |
| `Prepare()` | Override: returns the work for each tile under the areas, or `null` to change nothing. Runs on the main thread; the work runs on workers. |
| `MayHideObjects` | Override and return false when the work never hides objects (never writes `Objects`), so the parts of a big terrain that aren't in memory aren't read to find out. `true` by default. |
| `InputVersion` | Override when the work reads something from elsewhere: a number that changes whenever that does (a Terrain Flatten returns its spline's `Version`). The modifier is prepared again when it changes. |
| `Areas` | The world-space boxes the modifier reached when it was last worked out. |

If the work throws an exception, the Console says so once per change of the modifier, and the modifiers after it
still apply.

### TerrainModifierGrid

The samples the work changes, row by row (index `z * 257 + x`). Heights are in the terrain's own meters, measured from
the height of its object; `ToHeight` and `ToWorldY` convert.

| Member | Description |
| --- | --- |
| `Heights`, `Holes`, `Paint` | The ground as drawn, to change. They already hold what the modifiers before this one made. A hole flag of 1 opens every square touching the sample. |
| `BaseHeights`, `BaseHoles`, `BasePaint` | The saved ground, to read. |
| `Objects` | Which placed objects stay, one byte per square of ground (256 x 256 squares, index `z * 256 + x`): 255 keeps the objects standing in a square, below 128 hides them. Starts at 255. |
| `Grass` | How much grass grows, one byte per square: every grass layer's density times this / 255. Starts at 255. |
| `QuadIndex(x, z)`, `QuadX(x)`, `QuadZ(z)` | A square's index, and the world position of its middle. |
| `OverlapQuads(minX, minZ, maxX, maxZ, out x0, out z0, out x1, out z1)` | The squares whose middles are inside a world rectangle, kept within `Region`. |
| `Region` | The samples to work on, inclusive. Only change samples inside it; the rest may not be worked out again this time. |
| `Overlap(Bounds area, out x0, out z0, out x1, out z1)` | The samples inside a world-space box seen from above, kept within `Region`. False when there are none. Also takes a rectangle as `minX, minZ, maxX, maxZ`. |
| `WorldX(x)`, `WorldZ(z)` | The world position of a sample column and row. |
| `ToHeight(worldY)`, `ToWorldY(height)` | Converts between world heights and the heights the arrays hold. |
| `Index(x, z)` | The index of a sample. |
| `PaintLayer(index, layer, amount)` | Paints a sample toward one [layer](terrain.md#terrain-layers) (its `Id`), as the paint brush does. |
| `GetPaint(index)`, `SetPaint(index, paint)` | A sample's paint as a `TerrainPaint`, whatever layers it uses. `Paint` alone holds only the weights, enough for terrains painted with their first four layers. |
| `PaintToward(paint, layer, amount)` | `Paint` weights moved toward one of the first four layers (0 to 3). Use `PaintLayer` where the terrain may have more. |
| `Spacing` | Meters between samples. |
| `Level` | 0 for a tile. Above 0, the grid is a coarse page of the far terrain, every 2^Level-th sample over 2^Level x 2^Level tiles; the same work runs on it at that spacing. `Objects` and `Grass` aren't used on a page: skip them there. |
| `Terrain`, `X`, `Z`, `Origin` | The terrain, the tile's place in its grid, and the world position of sample (0, 0). |

## Reading the ground from code

`Terrain.HeightAt`, `Terrain.Raycast`, `TerrainData.TryGetHeight`, `GetNormal` and `IsHole` all answer for the ground
as drawn. `GetHeights` and `GetPaint` read the saved ground; `GetShownHeights` and `GetShownPaint` read a rectangle of
the ground as drawn.

Modifier changes are worked out once a frame, before physics and drawing. If code changes a modifier and then reads the
ground in the same frame, call `Terrain.ApplyModifiers()` in between:

```csharp
using System.Numerics;
using Mantra.Engine;

public class HouseLots : Component
{
    public Terrain? Ground;
    public int DirtLayer = 3;

    // Flattens and paints a lot for a house, then says where its floor is.
    public float MakeLot(Vector3 at, float yaw, Vector2 size)
    {
        GameObject lot = Scene.CreateGameObject("Lot");
        lot.Transform.Position = new Vector3(at.X, Ground?.HeightAt(at) ?? at.Y, at.Z);
        lot.Transform.LocalEulerAngles = new Vector3(0f, yaw, 0f);

        TerrainFlatten pad = lot.AddComponent<TerrainFlatten>();
        pad.Size = size;
        pad.Falloff = 3f;
        pad.PaintLayer = DirtLayer;

        Ground?.ApplyModifiers();
        return Ground?.HeightAt(lot.Transform.Position) ?? lot.Transform.Position.Y;
    }
}
```

A modifier whose work reads the saved ground far from the samples it changes (a road whose grade follows the land
along its whole length) can listen to `TerrainData.BaseChanged`, raised after a brush, `SetHeights` or an undo changes
a tile's saved ground, and call `MarkChanged()` from it.

`TerrainData.IsObjectHidden(x, z)` says whether a modifier hides the placed objects standing at a point.

`TerrainData.ShownCopies` says how many tiles hold a copy of the ground as drawn, and how many bytes those copies take.
