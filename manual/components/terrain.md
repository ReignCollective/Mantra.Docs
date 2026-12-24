# Terrain and Terrain Collider

**Terrain** draws ground from a height map: hills, mountains and valleys, painted with as many layers as it needs (grass, rock,
dirt, snow), with holes cut wherever you want an opening. **Terrain Collider** makes that ground solid. Together they
cover anything from one small flat field for a stylized game to many kilometers of open world.

A terrain draws its detail level by level on the GPU: full detail near the camera, coarser with distance, blended
smoothly so nothing pops and no cracks open. Its cost follows how much of the screen it covers, not how big it is, so
a far-off mountain range costs about as much as a near hill.

To flatten or paint ground for buildings and roads without changing the saved terrain, use
[Terrain Modifiers](terrain-modifiers.md): move or remove one and the ground follows.

## Making a terrain

Right click in the Hierarchy > **Create 3D Object > Terrain**. This makes a new `.terrain` file in the Assets panel's
current folder (one flat tile, 128 x 128 m at 0.5 m between samples) and an object with a Terrain and a Terrain
Collider, centered on the parent (or the world origin).

## Sculpting and painting

Select a terrain and the Scene view shows the **Terrain Tools** panel, floating at its top left. From top to bottom it
holds the tool list, the **Add / Remove Tiles** button, the brush's **Size**, **Strength** and **Soft**, and under a line
the picked tool's own settings. Drag the panel's title to move it out of the way. Like the Scene view's other floating
buttons, it fades out while the pointer rests and comes back as soon as the pointer moves over the view.

Pick a tool, then press and drag on the ground. A ring
follows the pointer: the outer ring is the brush's reach, the inner one its full-strength middle (it grows as **Soft** goes down). Its color says what a
stroke would do with the keys you hold: blue for the tool itself, orange when Ctrl reverses it (Lower, Fill), green
when Shift smooths.

Under the Terrain component's header, the Properties panel says what its file holds: how many tiles, the area they
cover, the sample spacing and the lowest and highest ground. It follows your edits as you sculpt.

The rest of the component is grouped in foldouts:

- **Terrain Layers**: the surfaces the ground is painted with. See [Terrain layers](#terrain-layers).
- **Foliage**: the terrain's grass and tree layers, their prefabs and settings. See [Foliage](foliage.md).
- **Rendering**: **Cast Shadows**, **Ink** and **Detail**.

| Tool | What it does |
| --- | --- |
| **Select** | No brush: the object's move handle, as for any object. |
| **Raise / Lower** | Pushes the ground up. Hold still to keep building. Hold Ctrl to lower instead. |
| **Smooth** | Evens out bumps and sharp edges. |
| **Flatten** | Levels the ground to the height where the stroke began: paths, building plots, ledges. Tick **Level to** to level every stroke to one height instead (a level ring shows it); Ctrl+click the ground to pick one up. |
| **Roughen** | Adds natural-looking bumps, sized to the brush. |
| **Terrace** | Cuts the slopes into steps, **Step** meters apart (2 by default), with softened edges. |
| **Erode** | Weathers the ground as rain would: water runs downhill and carves branching gullies, leaving sediment where it slows. Hold to wear deeper. **Erode All** does the whole terrain at once. Switch **Water** to **Crumble** to let steep ground slide down instead (see below). |
| **Paint** | Paints the chosen [layer](#terrain-layers). Repeated strokes blend toward it. |
| **Hole / Fill** | Opens the ground (Ctrl closes it again). Holes follow the grid, one square per sample spacing. |
| **Ramp** | Press where a ramp starts, drag to where it ends and let go: a straight slope between the two heights, as wide as the brush. Roads, paths up a hill, access ramps. |
| **Stamp** | Adds a whole landform with one click, as wide as the brush: a hill, mountain, mesa, crater or volcano. Ctrl+click carves it in. |
| **Foliage** | Paints grass and trees (or any prefab) onto the ground. Ctrl or Shift erases. See [Foliage](foliage.md). |

| Key | Action |
| --- | --- |
| Ctrl (Cmd on macOS) while stroking | Reverses the tool: Raise lowers, Hole fills. With Flatten, a click picks up the ground's height to level to. |
| Shift while stroking | Smooths, whatever the tool (except Paint and Hole). With Ramp, keeps the ramp level at its start's height. |
| `1` to `9`, `0` | Pick a tool, in the list's order: `1` Raise / Lower, `2` Smooth, `3` Flatten, `4` Roughen, `5` Terrace, `6` Erode, `7` Paint, `8` Hole / Fill, `9` Ramp, `0` Stamp. |
| `Q`, `E`, `R` | Back to the move, rotate or scale handle (the Select tool). |
| `[` and `]` | Brush size, smaller and larger. |
| Shift + `[` and `]` | Brush strength, down and up. |
| Ctrl + `[` and `]` | Brush softness, down and up. |
| Escape while stroking | Cancels the stroke and puts the ground back. |

- **Size** is the brush radius in meters; **Strength** goes from 0 to 1. A held brush builds up at the same rate on
  any machine, however fast it draws.
- **Soft** is how much of the brush fades out toward its edge: 0 is a hard-edged disc for crisp cliffs and plateaus,
  1 fades all the way from the middle for gentle hills. It is 0.7 to start.
- Every stroke is one step of Edit > Undo, however long it was.
- Sculpting is off while the game plays; stop first.
- Saving the scene also writes every terrain changed since, to its own `.terrain` file (and its
  [foliage settings](foliage.md#how-foliage-is-stored) to the small `.meta` file beside it).

### Erosion

Hills raised with a brush, generated or imported often look too smooth. **Erode** simulates rain: thousands of water
droplets start under the brush, run downhill, pick up soil where they speed up and drop it where they slow down or the
ground flattens. Over a few seconds of holding, the slopes gain branching gullies and ridges and the valleys fill a
little. Strength sets how much rain falls each moment; erosion only ever wears ground down and moves it downhill.

With Erode picked, **Erode All** at the bottom of the panel rains on the whole terrain at once, as one undo step. Click it again
to weather further. On a large terrain this takes a moment.

### Crumbling cliffs

With **Erode** picked, set its first field from **Water** to **Crumble**. Wherever the ground is steeper than **Angle**
(40 degrees to start), it now slides down to its foot: crests round off, sheer walls lean back, and scree heaps up
beneath them. Hold the brush to let a spot settle further; it never goes below the angle. **Crumble All** settles the
whole terrain in one step, which turns a stamped mesa into a rubble-skirted butte or knocks the walls off a too-sharp
mountain. Loose rock rests at about 35 degrees; try 50 or more to keep rugged cliffs and only break up the sheerest
faces. The angle varies a little from place to place, so slopes settle rough rather than into perfect cones, and no
ground is lost: what leaves the top lands at the bottom.

### Ramps

With **Ramp** picked, the ring shows the ramp's width (the brush size is its half width). Press on the ground where the
ramp should start and drag: an outline shows the ramp as it will be, with its edges at the slope's height and a fainter
line where the ground is now. Nothing changes until you let go; then the ground between takes a straight slope from the
start's height to the end's, its sides fading into the ground around. The ramp always reaches its slope, whatever the
strength. Hold Shift to keep it level, for a flat road along a hillside. Escape while dragging cancels it.

### Stamps

**Stamp** builds a landform in one click. Pick its **Shape** and **Height** at the bottom of the panel; **Size** sets how
far it spreads and **Strength** scales its height (at 1 it rises the full Height). Under the pointer, an outline across
its middle shows the shape it will add. The landform is added on top of the ground already there, so a hill stamped on
a slope keeps the slope, and stamping again on the same spot builds higher.

| Shape | What it adds |
| --- | --- |
| **Hill** | A round, smooth hill. |
| **Mountain** | A pointed summit with ridges and gullies down its sides. Every place gives different ridges. |
| **Mesa** | A flat-topped plateau with steep sides and a gentle apron at its foot. |
| **Crater** | A bowl sunk below the ground, ringed by a raised rim. |
| **Volcano** | A cone scored by gullies, with a sunken caldera at the top. |

Ctrl+click carves the shape in instead: a mountain becomes a pit, a crater a mound with a moat. A few stamps, then
**Erode**, make a convincing range in a minute.

### Painting by slope and height

With **Paint** picked, the bottom of the panel limits where paint lands. **Slope** takes a range in degrees
(0 is flat ground, 90 a sheer wall), and **Only between heights**, when ticked, a range of world heights in meters. Both edges are
soft, so paint fades in over a few degrees and half a meter rather than stopping in a hard line. The brush keeps those
limits too, so you can sweep a large brush over a whole mountainside and only the cliffs turn to rock.

**Paint All** paints the chosen layer everywhere those limits allow, across every tile, as one undo step. A typical
pass on fresh hills: Rock with slope 30 to 90, then Snow between heights 60 and up.

### Growing the terrain

Click **Add / Remove Tiles** in the panel and it lights up blue: the Scene view outlines the terrain's tiles and the free places along its edges. Click a free
place to add a tile there: it starts from its neighbours' edges (heights, paint and holes), so the ground carries on
without a step, and inside it blends smoothly between them. Ctrl+click a tile to remove it; the last tile always stays.
Each click is one undo step. Build any shape this way, from a single field to a long valley or an island chain. Click
the button again (or pick a tool, or press a tool's key) to go back to sculpting.

Brushes are available in code too, as `TerrainBrush`:

```csharp
using Mantra.Engine;

// Raises a soft hill, 20 m across, in the middle of the terrain on the same object, when the game starts.
public class HillMaker : Component
{
    protected override void Start()
    {
        TerrainData? data = GameObject.GetComponent<Terrain>()?.TerrainData;
        if (data is null)
            return;

        var brush = new TerrainBrush { Tool = TerrainBrushTool.Raise, Radius = 10f, Strength = 1f };
        for (int i = 0; i < 20; i++)
            brush.Apply(data, 64f, 64f);   // in meters from the terrain's first sample
    }
}
```

| `TerrainBrush` member | Default | Description |
| --- | --- | --- |
| `Tool` | `Raise` | `Raise`, `Lower`, `Smooth`, `Flatten`, `Noise`, `Terrace`, `Paint`, `Hole`, `Fill`, `Erode` or `Crumble`. |
| `Radius` | `8` | Meters. |
| `Strength` | `0.5` | 0..1. Raise and Lower move the middle by a tenth of the radius at full strength. |
| `Falloff` | `0.7` | The soft share of the radius: 0 is a hard-edged disc, 1 fades from the very middle. |
| `TargetHeight` | `0` | Flatten's height, in the terrain's own space. |
| `TerraceStep` | `2` | Terrace's step height in meters. |
| `TalusAngle` | `40` | The steepest slope Crumble leaves, in degrees. |
| `NoiseSize` | `6` | Roughen's bump size in meters. |
| `Layer` | `0` | Paint's layer: the [`Id`](#terrain-layers) of any of the terrain's layers. |
| `MinSlope`, `MaxSlope` | `0`, `90` | Paint lands only where the ground's slope, in degrees, is in this range. |
| `MinHeight`, `MaxHeight` | no limit | Paint lands only between these heights, in the terrain's own space. |
| `Apply(data, x, z)` | | One dab centered at (x, z), in meters from the terrain's first sample. Returns the tiles it changed. |
| `ApplyRamp(data, from, to)` | | A straight ramp from `from` to `to` (X and Z in meters from the terrain's first sample, Y the height), `Radius` wide on each side. Ignores `Tool`. Returns the tiles it changed. |
| `ApplyStamp(data, center, shape, height)` | | Adds a `TerrainStampShape` (`Hill`, `Mountain`, `Mesa`, `Crater`, `Volcano`) around `center` (terrain space), `Radius` across and `height` meters high at full `Strength`, on top of the ground. A negative height carves it in. Ignores `Tool`. Returns the tiles it changed. |
| `ApplyEverywhere(data)` | | The tool once over every tile at full weight (no falloff). With Paint and the limits above, paints a whole terrain by rule; with Erode, rains on all of it (tiles together, so gullies cross their edges); with Crumble, settles all of it until no slope is steeper than `TalusAngle`. Returns the tiles it changed. |

For example, rock on every slope steeper than 35 degrees:

```csharp
using Mantra.Engine;

public class RockOnCliffs : Component
{
    protected override void Start()
    {
        if (GameObject.GetComponent<Terrain>()?.TerrainData is { } data)
            new TerrainBrush { Tool = TerrainBrushTool.Paint, Layer = 1, Strength = 1f, MinSlope = 35f }.ApplyEverywhere(data);
    }
}
```

A dab changes only the samples under it, and only those are sent to the GPU again, so even a large terrain stays
fast to sculpt.

## How a terrain is stored

A terrain file holds a grid of **samples**: a height in meters every `Spacing` meters (0.5 m by default) across the
ground. The samples are grouped in **tiles** of 256 x 256 squares. A terrain can have any number of tiles, in any
layout (a long valley, an island, an L shape), and grows by adding tiles. Neighbouring tiles share the samples along
their common edge, so there is never a seam between them.

Each sample also holds:

- **paint**: which layers cover the ground there, and how much of each. A sample holds up to four of the terrain's
  [layers](#terrain-layers);
- **a hole flag**: a square with any open corner is open. Nothing is drawn there and nothing collides with it, so a
  hole is the entrance to a cave or a tunnel built from ordinary meshes below.

The file also holds the terrain's [foliage](foliage.md): grass density and placed objects, per tile. The foliage layers'
settings are in the `.meta` file beside it (see [How foliage is stored](foliage.md#how-foliage-is-stored)).

A big terrain file **streams**: only the tiles around players, cameras and moving things are in memory and solid, and
the rest is read from the file as they travel. See [Big terrains (streaming)](terrain-streaming.md).

| Spacing | One tile covers | 16 x 16 tiles cover |
| --- | --- | --- |
| 0.25 m | 64 m | 1 km |
| 0.5 m (default) | 128 m | 2 km |
| 1 m | 256 m | 4 km |
| 2 m | 512 m | 8 km |

### Saving in blocks

A terrain is normally one file, and version control such as Git LFS stores a whole new copy of it with every commit that
changes it. For a big terrain that adds up fast: a 500 MB map costs 500 MB for one brush stroke. Pick **Save in Blocks**
from the Terrain component's menu (the dots at its right), then save. The terrain is then many small files, one for
every 4 x 4 tiles, and saving an edit changes only the ones it touches. On a real 492 MB map (12 x 12 km, 144 blocks) a
brush stroke changes one file of 3.4 MB. A stroke where blocks meet changes two of them, or four at a corner.

    Map.terrain            a small file that says the terrain is in blocks
    Map.terrain.meta       its ID and the foliage layers' settings, as always
    Map.terrain.blocks/    the blocks: 0_0.terrain, 1_0.terrain, -1_2.terrain...

- **Commit all of it**: both files and the folder. A Git LFS rule for `*.terrain` covers the blocks too.
- The Assets panel shows one terrain. Moving, renaming, importing or deleting it there takes the folder along. Outside the
  editor, keep the folder beside the file, with the same name.
- It opens, streams and draws as before, and scenes that use it need no change. **A built game gets one file**, put
  together by the build.
- Two people can edit different parts of the map at once. When both changed the same block, version control has you pick
  one side. Neighbouring blocks share the heights along their edge, so picking a side for one and not the other can leave a
  step in the ground: the Console says so, and where, when the terrain opens.
- The switch itself stores the whole map once more. On a big map, make it in the same commit as another change to the
  ground, which would have cost that anyway. Copies already in version control stay there.
- **Save as One File** in the same menu switches back.

Older versions of Mantra can't open a terrain saved in blocks.

## Terrain properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Data` | `string` (asset, `.terrain`) | `""` | The terrain file to draw. |
| `RuntimeData` | `TerrainData` | `null` | A terrain made or loaded in code. When set, it is drawn instead of `Data`. Not saved with the scene. |
| `UseModifiers` | `bool` | `true` | Whether [Terrain Modifiers](terrain-modifiers.md) (roads, building pads) change this terrain. Turn it off for a [backdrop terrain](terrain-modifiers.md#terrains-that-modifiers-leave-alone) under or around the real one. |
| `Layers` | `TerrainLayer[]` | four | The surfaces the ground is painted with. See [Terrain layers](#terrain-layers). |
| `BuiltinSurfaces` | `bool` | `true` | **Use Built-ins**: whether the four layers a terrain starts with use the built-in surfaces while they have no material. Off, they are plain surfaces in the layer's color: set the colors for flat-shaded or stylized ground. A layer whose material is a built-in surface draws with it either way. |
| `CastShadows` | `bool` | `true` | Whether the terrain casts shadows from the sun. Its shadow is kept from frame to frame like a still object's: a camera that moves does not draw the sun's cascades again until their areas move. |
| `Ink` | `InkLines` | `Outline` | Which ink lines the terrain draws when the camera has Ink Outlines on: by default its outline (hills against the sky and what is behind them), without creases. See [Ink outlines](ink-outlines.md). |
| `Detail` | `float` | `1` | How far each detail level reaches: 1 is the least detail that still blends seamlessly, 2 keeps full detail twice as far. Clamped to 1..4. |

Only the GameObject's **position** places the terrain. A terrain is never rotated or scaled, so its heights stay in
meters and its grid lines up with the world. The first sample of tile (0, 0) sits at the object's position.

## Terrain layers

A terrain starts with four layers, which the generator paints as grass, rock, dirt and snow. Add as many more as the
ground needs (up to 256): gravel, wet ground, moss, a second kind of grass. In the Terrain's Properties, open **Terrain
Layers**, click **Add Layer** and pick a material. The new layer is chosen in the **Paint** tool right away.

Each layer is a foldout with:

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Name` | `string` | `""` | What the editor calls it, in the Paint tool and every other list of layers. Left empty, it goes by its material's name. |
| `Material` | `string` (asset, `.mat`) | `""` | A material file, or any built-in surface (the picker lists them after None). `""`: its built-in surface for the four a terrain starts with (see below), a plain color for the others. |
| `Color` | `Vector3` (color) | white | Multiplies the layer's colors (linear RGB). White keeps them as they are. |
| `Size` | `float` | `4` | How many meters the layer's textures span before they repeat. |

**Up** and **Down** move a layer in the list, and **Remove** takes it off the terrain. Renaming or moving a layer never
changes the ground: paint belongs to the layer, not to its name or place. Where a removed layer was painted, the ground
shows the terrain's first layer until you paint over it.

Any four layers can meet at one spot. Painting a fifth there takes the place of the weakest of them. How many layers
the terrain has makes no difference to how fast it draws, only how many meet at each spot does. Painting with
more than the first four takes about 0.25 MB more memory per tile.

In a script, a layer goes by its `Id`: 0 to 3 for the four a terrain starts with, and one more for each one added. That
is the number `TerrainBrush.Layer` and `TerrainPaint` take.

| Member | Description |
| --- | --- |
| `terrain.Layers` | The layers, in the editor's order. Change one right there: `terrain.Layers[0].Color = ...`. |
| `terrain.AddLayer(material, name)` | Adds a layer at the end and returns it. |
| `terrain.RemoveLayer(layer)`, `MoveLayer(layer, index)` | Takes one off, or moves it in the list. The last layer can't be removed. |
| `terrain.GetLayer(id)`, `FindLayer(name)` | The layer with an id, or the first with a name. `null` when there is none. |
| `terrain.Layer1Material`, `Layer1Color`, `Layer1Size` .. `Layer4Size` | Short for the layers with ids 0 to 3. |

```csharp
using System.Numerics;
using Mantra.Engine;

// Gives the terrain a gravel layer and paints it over every gentle slope near the water.
public class GravelShore : Component
{
    protected override void Start()
    {
        if (GameObject.GetComponent<Terrain>() is not { TerrainData: { } data } terrain)
            return;

        TerrainLayer gravel = terrain.FindLayer("Gravel") ?? terrain.AddLayer(BuiltinTerrainMaterials.Rock, "Gravel");
        gravel.Size = 1.5f;
        gravel.Color = new Vector3(0.7f, 0.68f, 0.62f);

        var brush = new TerrainBrush { Tool = TerrainBrushTool.Paint, Layer = gravel.Id, Strength = 1f, MaxSlope = 20f, MaxHeight = 3f };
        brush.ApplyEverywhere(data);
    }
}
```

Layer textures are tiled across the world, not per tile, so they continue across tile edges without a break. A
layer's material can use every map a material has (base color, metallic and roughness, normal, occlusion).

On steep ground the layers are laid from the sides as well as from above, so a cliff's texture is not stretched into
streaks down it; gentle ground is textured from above only, at no extra cost. Where paint mixes two layers, the one
standing higher at each point shows: the bright parts of a texture (stones, tufts, ridges in snow) count as raised. Rock
then breaks through grass in ragged clumps rather than fading through it, so paint at 30% shows as scattered patches,
not a grey tint.

## Built-in surfaces

A new terrain looks like ground straight away: each of its four layers with no material uses a built-in surface, with a color
image, a normal map and roughness, made by the engine itself (nothing to import or license). Making a surface takes a
moment, so each one is made once and kept in the project's `Library/BuiltinCache` folder. When a scene with a terrain
loads, the surfaces it needs are read (or made) on other CPU cores while the scene is set up. A build ships the
surfaces its terrains use already made, so a game never makes them.

| Built-in surface | Layer that starts with it | Reference |
| --- | --- | --- |
| Lawn Grass: a lawn of short, fine blades, each one drawn, with the odd dry blade and slow changes of tone. | 1 | `builtin:Lawn Grass` |
| Meadow Grass: tufts of broad blades fanned out, for hand-painted or stylized ground. | none | `builtin:Meadow Grass` |
| Rock: weathered stone with cracks, grain and a little lichen. | 2 | `builtin:Rock` |
| Dirt: packed earth with pebbles and half-buried stones. | 3 | `builtin:Dirt` |
| Snow: soft drifts, slightly blue in the hollows. | 4 | `builtin:Snow` |

Any layer can draw with any of them: open the layer's material slot and pick one from the top of the list, after
**None**. That is how a terrain gets the meadow grass, two kinds of grass side by side, or rock on layer 1. In a script,
`BuiltinTerrainMaterials` has the references: `terrain.Layer1Material = BuiltinTerrainMaterials.MeadowGrass;`. The two
grasses have the same overall color, so swapping one for the other changes the ground up close and not from far away.

Tint a surface with its layer's color (a drier grass, a redder rock), change how often it repeats with the layer's
size, or replace it with a material of your own. The grasses are 1024 pixels across, so their blades stay sharp with
the camera near the ground; the other surfaces are 512. `TerrainLayerTextures.Generate(TerrainSurface.Rock, 1024)`
returns the images themselves at any size, to save or to use elsewhere. The ground also gets a slow light and dark
variation over tens to hundreds of meters, so the repeating textures do not show as a pattern.

## Terrain methods

| Member | Description |
| --- | --- |
| `TerrainData` | The data being drawn: `RuntimeData`, else the loaded `Data` file, else `null`. |
| `Origin` | The world position of the terrain's first sample (its object's position). |
| `HeightAt(Vector3 worldPosition)` | The ground height under a world point, or `null` off the terrain or over a hole. |
| `ApplyModifiers()` | Works out the changes of [Terrain Modifiers](terrain-modifiers.md) at once (otherwise done once a frame): call it after changing a modifier when code reads the ground in the same frame. |
| `WorldBounds` | The world-space box around the whole terrain, or `null` when it has no tiles. |
| `Raycast(Ray ray, float maxDistance)` | Where a world-space ray first hits the ground (in units of its direction), or `null`. Rays pass through holes. |
| `LoadArea(Vector3 worldPosition, float radius)` | For a [streamed](terrain-streaming.md) terrain: reads the tiles within `radius` meters on worker threads. The task completes when they're in memory (at once for a terrain kept whole). |
| `IsAreaLoaded(Vector3 worldPosition, float radius)` | Whether those tiles are in memory. |

`HeightAt` and `Raycast` follow the same triangles that are drawn and collided with, so an object placed with them
sits exactly on the visible ground.

## Terrain Collider

Add a Terrain Collider next to a Terrain to make it solid. Besides the settings every collider has (`IsTrigger`,
`Material`; see [Colliders](colliders.md)), it has one of its own, **Collision Radius** (160 m): on a
[streamed](terrain-streaming.md) terrain, the ground is solid within that distance of every character, and only there
(plus under moving bodies and around Terrain Streaming Anchors). It always takes its shape and place from the Terrain on
the same GameObject, so `Center` is not used.

- It is always static: the ground never moves.
- Holes are open: bodies and character controllers fall through them.
- When the terrain is edited, only the tiles that changed are rebuilt, on the next physics step.
- Raycasts and other queries (`Scene.Physics.Raycast`, ...) hit it like any collider. On a streamed terrain, raycasts
  hit it everywhere, even where it isn't solid yet.

## Seeing the shape

The Scene view's **Terrain** dropdown (in its toolbar) draws the land's shape over every terrain, to judge it at a
glance whatever the lighting and materials:

| Overlay | What it shows |
| --- | --- |
| **Normal** | The terrain as the view's lighting shows it. |
| **Hillshade** | Grey relief shading from a fixed light in the north-west, 45 degrees up, as on a map. Every ridge, gully and brush stroke shows. |
| **Slope** | Steepness bands over the relief: green below 15 degrees (walkable), yellow to 30, orange to 45, red to 60 and purple above (cliffs). |
| **Contours** | Lines of equal height over the normal look: thin lines every interval, a bold one every fifth. The interval follows the zoom (1, 2 or 5 times a power of ten meters). |
| **Streaming** | What a [big terrain](terrain-streaming.md) is drawn from: its own tiles in green, then coarse copies of every 2nd sample in yellow, every 4th in orange, every 8th in red and coarser in purple. A terrain kept whole is all green. |

The dropdown is highlighted while an overlay is on. It is a view setting, saved with the editor layout and never in
the scene, and the Game view never shows it.

## TerrainData

`TerrainData` is the terrain itself, the same thing a `.terrain` file holds. Make one in code and give it to a
Terrain's `RuntimeData`, or load one with `TerrainData.Load(path)`. Positions here are in the terrain's own space:
meters from its first sample.

| Member | Description |
| --- | --- |
| `new TerrainData(float spacing = 0.5f)` | An empty terrain with that many meters between samples. |
| `Spacing`, `TileSize` | Meters between samples, and across one tile (256 x `Spacing`). |
| `AddTile(int x, int z, float height = 0)` | Adds tile (x, z). A tile next to existing ones starts from their edges (heights, paint and holes), so it joins them smoothly; a lone tile is flat at `height`. |
| `RemoveTile(int x, int z)` | Removes a tile. |
| `GetTile(int x, int z)`, `Tiles`, `TileCount` | The tiles. A `TerrainTile` has `Heights`, `Holes` and `Paint` arrays of 257 x 257 samples. `GetPaint(i)` and `SetPaint(i, paint)` read and write a sample's paint whatever layers it uses; `Paint` alone holds only the weights. |
| `SetHeight(long sx, long sz, float height)` | Sets one sample's height, counted in samples from the first one, in every tile that shares it. |
| `SetHole(long sx, long sz, bool open)` | Opens or closes the ground at one sample. |
| `SampleAt(float x, float z)` | The sample nearest a point, as `(X, Z)` sample numbers for the calls below. |
| `GetHeights(long x0, long z0, int width, int depth, Span<float> heights, float missing = NaN)` | Copies a rectangle of heights, row by row (`width` samples along X, then the next row in Z), across tile edges. Samples with no tile get `missing`. Returns how many had a tile. Much faster than one call per sample. |
| `SetHeights(long x0, long z0, int width, int depth, ReadOnlySpan<float> heights, beforeChange = null)` | Writes a rectangle of heights laid out the same way, into every tile that shares them. NaN entries and samples with no tile are left alone. Only the part written is sent to the GPU and the collider again. `beforeChange` is called with each tile before it first changes (to keep an undo copy with `Capture`). Returns the tiles that changed. |
| `GetPaint(...)`, `SetPaint(...)` | The same for paint, as `TerrainPaint` values: `TerrainPaint.Of(layer)`, `TerrainPaint.Mix((layer, weight), ...)`, `paint.Toward(layer, amount)`, `paint.WeightOf(layer)` (0..255). Also takes plain `uint` weights for terrains painted with only their first four layers (0..255 each, the first in the lowest byte). |
| `GetShownHeights(...)`, `GetShownPaint(...)` | Like `GetHeights` and `GetPaint`, for the ground as drawn: with the changes of [Terrain Modifiers](terrain-modifiers.md). The calls above read and write the saved ground. |
| `BaseChanged` | Raised after the saved ground of a tile changed (a brush, `SetHeights`, an undo). |
| `ShownCopies` | How many tiles hold a copy of the ground as drawn (modifiers change them), and the bytes those copies take. |
| `BakeModifiers(modifiers, beforeChange)` | Writes what the given [Terrain Modifiers](terrain-modifiers.md#bake-into-terrain) change into the saved ground for good (heights, holes, paint, the trees they hide and the grass they thin), and returns the tiles that changed. Turn the modifiers off afterward. `beforeChange` is called with each tile before it first changes. |
| `MarkChanged(TerrainTile tile)` | Call after writing a tile's arrays directly, so the terrain is drawn and collided with again. |
| `TryGetHeight(float x, float z, out float height)` | The height at a point; false off the terrain or over a hole. |
| `GetNormal(float x, float z)`, `IsHole(float x, float z)` | The surface direction, and whether a point is open. |
| `Raycast(Ray ray, float maxDistance, out float distance)` | The first hit along a ray, in the terrain's space. |
| `Save(string path)`, `Load(string path)` | Writes and reads `.terrain` files (compressed), with the foliage layers' settings in the `.meta` file beside them. |
| `SaveInBlocks` | Whether `Save` writes the terrain [in blocks](#saving-in-blocks). Unless you set it, saving over a terrain keeps the way it is saved, so a tool that makes a map again and saves it to the same path changes only the blocks that come out different. Only for paths that end in `.terrain`. |

Read, change and write back a whole area in one go with `GetHeights` and `SetHeights`. This script digs a round pond
wherever it is placed on a terrain:

```csharp
using System.Numerics;
using Mantra.Engine;

public class Pond : Component
{
    public Terrain? Ground;
    public float Radius = 6f;    // meters
    public float Depth = 1.5f;   // meters below the ground at the middle

    protected override void Start()
    {
        if (Ground?.TerrainData is not { } data)
            return;

        // This object's position in the terrain's own space (meters from its first sample).
        Vector3 center = Ground.Transform.InverseTransformPoint(Transform.Position);

        int r = (int)MathF.Ceiling(Radius / data.Spacing);
        (long cx, long cz) = data.SampleAt(center.X, center.Z);
        int size = 2 * r + 1;
        var heights = new float[size * size];
        data.GetHeights(cx - r, cz - r, size, size, heights);

        for (int z = 0; z < size; z++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = MathF.Sqrt((x - r) * (x - r) + (z - r) * (z - r)) * data.Spacing / Radius;
                if (d < 1f)
                    heights[z * size + x] -= Depth * (0.5f + 0.5f * MathF.Cos(d * MathF.PI));   // a smooth bowl
            }
        }

        data.SetHeights(cx - r, cz - r, size, size, heights);
    }
}
```

## Generating terrain

In the editor, pick **Generate...** from the Terrain component's menu (the dots at its right). The dialog shows the
settings below, already sized to your terrain (a 128 m field gets hills, a few kilometres get mountain ranges), and
**New Seed** picks a different landscape with the same character. **Generate** fills every tile and paints it, as one
undo step; the dialog remembers your settings for next time. **Erosion** weathers the land by rain before it is
painted (0.3 to start; 0 keeps the raw shape, 1 takes a few seconds on a large terrain); **Erode All** weathers it
further afterwards.

From code, `TerrainGenerator.Generate(data, settings)` fills every tile with hills, ridged mountains and valleys from a seed, and
paints them: grass (layer 1) by default, rock (layer 2) on slopes steeper than about 35 degrees, dirt (layer 3) on low
flat ground, snow (layer 4) above the snow line. The same seed and settings always make the same terrain.

| Setting | Default | Description |
| --- | --- | --- |
| `Seed` | `1` | Picks the shape. |
| `Height` | `400` | The scale of the heights, in meters: the highest peaks reach about half of it, most ground much less. |
| `FeatureSize` | `2000` | The size of the largest features (mountain ranges), in meters. |
| `Ridges` | `0.6` | 0: only rolling hills; 1: only sharp ridged mountains. |
| `Warp` | `0.35` | How much shapes are bent into natural curves. |
| `SnowLine` | `300` | Height above which snow is painted. |
| `Snow` | `true` | Whether snow is painted at all. Off: none anywhere, whatever the snow line. |
| `DirtHeight` | `null` | Flat ground below this height (meters) is dirt, fading in from a quarter of it; 0 or less: no dirt. `null`: a fifth of the snow line. |
| `RockSlope` | `null` | Slopes steeper than about this many degrees are rock. `null`: about 35. |
| `Erosion` | `0` | How weathered the land is, 0..1: up to 10 passes of water erosion over everything before painting. |

The dialog has these too (**Snow**, **Dirt below**, **Rock above**). For a map without snow, turn **Snow** off and set
**Dirt below** yourself: left at its default, dirt follows the snow line, so a very high snow line would make all the
flat ground dirt.

`TerrainGenerator.Paint(data, settings)` repaints from the heights alone with those paint settings
(`Paint(data, snowLine)` with the defaults), and `TerrainGenerator.Pack(a, b, c, d)` turns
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
