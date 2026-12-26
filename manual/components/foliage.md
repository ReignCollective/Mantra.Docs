# Foliage: grass and trees on a terrain

A terrain can carry **foliage**: grass that covers the ground in its thousands, and objects such as trees, bushes and
rocks placed one by one. You paint both onto the ground with the Foliage tool, and they stay with the terrain: saved
beside its ground, standing on it wherever you sculpt it later, and gone where you cut a hole.

Foliage is grouped in **layers**. Each layer is either:

- **Grass**: you paint how thick it grows, and the GPU scatters the plants around the camera every frame from that
  painted density. Nothing is stored per plant, so a meadow of millions of blades costs a few bytes per square of
  ground.
- **Objects** (trees, bushes, rocks): you paint where they stand. Each one is kept, with its size and turn, and at
  least the layer's **Spacing** from its neighbours.

A layer scatters one or more **prefabs**, each with a weight that says how often it is picked. Mix a few of them for
variety: short grass with some tall grass and a few flowers, pines with the odd broadleaf tree.

## Foliage layers

A terrain's foliage layers are in the **Foliage** foldout of its Terrain component in the Properties panel.

1. Select the terrain and open **Foliage** in Properties.
2. Press **Add Grass** or **Add Trees** (up to 16 layers per terrain). The new layer starts with the built-in grass, or
   with built-in pine and broadleaf trees, opens so you can set it up, and is the layer the Foliage tool paints next.

Each layer is a foldout of its own, named after the layer. Every change is one step of Edit > Undo.

| Setting | Default (grass / objects) | What it does |
| --- | --- | --- |
| **Name** | Grass / Trees | The layer's name (press Enter to apply). |
| **Prefabs** | | What the layer scatters. Drag a prefab from the Assets panel onto a slot, or click the slot to pick a built-in or one of the project's prefabs. The number beside it is its weight. **Add Prefab** adds another; **x** takes one out. |
| **Density** (grass) | 4 | Plants per square meter where the paint is full. |
| **Spacing** (objects) | 6 m | The closest two objects of the layer may stand, in meters. |
| **Scale** | 0.8 to 1.2 / 0.75 to 1.3 | Each plant's size is picked between these (1 is the prefab's own size). |
| **Draw Distance** | 80 m / 1,500 m | How far away the layer is drawn. Grass thins out with distance, the plants left drawn a little wider so the field looks as full, and shrinks away over the last part, so nothing pops. |
| **Card Distance** (objects) | 0 m | How far the last level of a prefab with levels of detail (usually its card) still draws. Past **Draw Distance** only that level draws, out to this distance. 0 draws nothing past **Draw Distance**. See [Far forests with cards](#far-forests-with-cards). |
| **Canopy Tint** (objects) | 0 | Colors the ground like treetops where the layer is too far away to draw. 1 suits most forests, up to 4 colors thinner woods more, 0 is off. See [Woods past the draw distance](#woods-past-the-draw-distance). |
| **Canopy Color** (objects) | leaf green | The color for **Canopy Tint**: how the layer looks from far away. |
| **Wind** | 1 / 0.25 | How much it sways. Gusts roll across the field as waves; each plant also flutters on its own. |
| **Translucency** (grass) | 0.5 | How much sunlight shines through the blades when you look toward the sun. |
| **Color Variety** | 0.35 / 0.25 | Patches of drier and greener plants across the field. |
| **Follow Slope** | 0.6 / 0 | 0 stands every plant straight up, 1 leans it with the slope. |
| **Simplify Far Plants** (grass) | on | Draws plants a few meters away with fewer triangles than up close, for prefabs that bring no levels of detail of their own. See [Detailed grass](#detailed-grass). |
| **Cast Shadows** | off / on | Draws the layer into the sun's shadows. Trees should; dense grass costs more for little gain. |
| **Shadow Opacity** | 0.5 / 1 | How dark the layer's shadows are, from 0 (none) to 1 (solid). Works with **Cast Shadows** off too. See [Lighter shadows](#lighter-shadows). |
| **Far Shadow LOD** (objects) | 1 Level Cheaper | How much cheaper the shadows of prefabs with levels of detail are in the sun's two far cascades: **Same as Drawn**, 1 to 3 levels cheaper, or **Card** (always the last level). See [Shadows](#shadows). |
| **Visible in Reflections** (objects) | on | Shows the layer in ray-traced reflections, near the camera. See [Trees in reflections](#trees-in-reflections). |
| **Remove Layer** | | Deletes the layer and everything painted with it (undoable). |

## Painting foliage

1. Select a terrain and pick **Foliage** in the **Terrain Tools** panel's tool list.
2. Pick the layer to paint in the panel's **Layer** list.
3. Paint on the ground. Ctrl (or Shift) while painting erases.

The brush uses the panel's **Size**, **Strength** and **Soft** as the sculpting brushes do, and the **Slope** and
**Only between heights** filters under it: grass only on ground flatter than 30 degrees, trees only below the tree
line. Every stroke is one step of Edit > Undo.

The brush places no objects where a [Terrain Modifier](terrain-modifiers.md#trees-and-grass) hides them (a road through
a forest, a building pad): they wouldn't show there.

| Setting | What it does |
| --- | --- |
| **Layer** | The layer the brush paints. Add and set up layers in the Terrain component's **Foliage** foldout (see above). |
| **Fill** (grass) | How full the brush paints, 0 to 1 of the layer's density. Paint at 0.3 for a sparse patch. |
| **Follow** (grass) | Sets the grass everywhere from one of the terrain's paint layers: full grass where that layer is fully painted, none where it is not. The quick way to grass a generated terrain, whose grass layer already marks the meadows. |
| **Clear Layer** | Erases the layer from the whole terrain; the layer and its settings stay. |
| **Paint All** | Spreads the layer over the whole terrain, wherever the slope and height filters allow. |

## Built-in foliage

Made in code by the engine, free to use in any game:

| Prefab | What it is |
| --- | --- |
| Grass | A clump of curved blades, about half a meter. |
| Tall Grass | Fewer, taller blades with dry tips, up to a meter. |
| Flowers | Short blades with a few white, yellow and violet flowers. |
| Pine Tree | A conifer of ragged tiers, about 10 m. |
| Broadleaf Tree | A round crown of leafy clumps on a branching trunk, about 9 m. |

Your own prefabs work the same way: every Mesh Renderer in the prefab is drawn, with its material, for every plant.
Keep foliage prefabs light (a few hundred triangles for grass, a few thousand for a tree), since they are drawn many
thousands of times.

## Levels of detail

Objects layers (trees, bushes, rocks) use the [levels of detail](level-of-detail.md) of their prefabs. A prefab with a
**LOD Group** on its root draws one of its levels per plant, picked on the GPU by how big that plant is on screen, with
the group's sizes and Bias and the game's and camera's LOD Bias, exactly as the same prefab placed in the scene would.
Below its last level's size a plant isn't drawn. A prefab without a LOD Group whose meshes carry their own levels
switches them the same way. Shadows can use cheaper levels, see [Shadows](#shadows).

A plant that changes level in view **dissolves** from one to the other, over the **Fade Time** of its prefab's LOD
Group (0.2 seconds by default; a prefab without a group takes that long too). Raise it for a slower, softer change, or
set it to 0 to switch at once. With TAA the dissolve is smooth. Shadows switch at once, and so do plants that change
level out of view.

A [card](level-of-detail.md#cards) level is drawn too: each far plant becomes one square turned toward the camera,
showing the baked picture nearest the direction it is seen from, and cast a shadow from it. This is what makes a
forest across kilometers affordable: thousands of far trees cost two triangles each.

Differences from objects placed in the scene:

- Grass doesn't dissolve: each plant switches at a slightly different distance, so no line shows across a field.
- A painted card shows the nearest picture, where a placed card blends the four nearest.
- Grass always draws out to its **Draw Distance**: its last level is never too small to draw.
- The built-in plants have no LOD Groups (the built-in grass keeps its own cheaper far version). Give your own tree
  prefabs levels and a card.

### Detailed grass

A clump of grass modelled blade by blade can have a thousand triangles or more, far too many once it is a few meters
away. Grass layers make two cheaper versions of such a prefab by themselves: the first keeps every blade with fewer
bends, the second also keeps fewer blades, each wider, so the field looks as full. Each takes over about where the
difference is a pixel wide, sooner or later with the LOD Bias. A field of detailed grass draws around a fifth of the
triangles this way.

This is the layer's **Simplify Far Plants**, on by default. A prefab with a LOD Group, or whose meshes carry their own
levels, uses those instead. Models under 64 triangles, and ones that aren't made of separate blades or leaves, are drawn
as they are.

The Scene view's **LOD Levels** draw mode colors painted plants by the level they draw.

### Far forests with cards

A forest that should cover the far ridges needs a long **Draw Distance**, but its mesh levels don't need to go that
far: from a kilometer away every tree is a card anyway. Set **Draw Distance** to where the mesh levels should stop and
**Card Distance** to how far the forest should reach, for example 1,500 m and 6,000 m. Inside **Draw Distance** the
levels are picked by size on screen as usual; past it only the last level draws, and it shrinks away over the last
tenth of **Card Distance**. Prefabs without levels stop at **Draw Distance**.

A baked card has no size of its own in the LOD Group, so it is never culled for being small. Give it a size to thin
out the farthest trees: a tree smaller on screen than its last level's size isn't drawn, near or far.

### Distances for the whole game

Two settings scale the distances of every foliage layer on every terrain, for a game's low and high settings or a slider
in its options menu. They are in **Settings > Graphics > Foliage**, and scripts can change them while the game runs:

| Setting | In scripts | What it scales |
| --- | --- | --- |
| **Tree Distance** | `Graphics.TreeDistanceScale` | How far objects layers (trees, bushes, rocks) draw: their **Draw Distance** and **Card Distance**. |
| **Grass Distance** | `Graphics.GrassDistanceScale` | How far grass layers draw: their **Draw Distance**. |

Both are 1 by default and go from 0.01 to 10: 0.5 draws half as far, 2 twice as far. Twice as far is four times the
ground to cover with grass, so go above 1 with care. The [Canopy Tint](#woods-past-the-draw-distance) moves along and starts
where the trees now end.

```csharp
using Mantra.Engine;

/// <summary>What an options menu calls when the player moves its two foliage sliders.</summary>
public class FoliageOptions : Component
{
    // The Draw Distance (or the Card Distance, if it is longer) that the forest was set up with, in meters.
    public float ForestDistance { get; set; } = 6000f;

    /// <summary>How far to draw trees, in meters.</summary>
    public void SetTreeDistance(float meters) => Graphics.TreeDistanceScale = meters / ForestDistance;

    /// <summary>How far to draw grass, as a share of what each grass layer is set to.</summary>
    public void SetGrassDistance(float share) => Graphics.GrassDistanceScale = share;
}
```

Use these rather than changing a layer's **Draw Distance** from a script. The layers belong to the terrain, so changing
them would change the terrain you are editing too, and the plants would have to be set up again. The scales leave the
terrain alone, cost next to nothing to change, and go back to the project's values at Stop.

### Woods past the draw distance

Past the distance a forest draws to, the terrain shows its bare ground, so distant wooded hills turn the color of leaf
litter or dirt. **Canopy Tint** keeps them the color of the forest without drawing a tree: the ground takes the layer's
**Canopy Color** where its trees stand.

- It fades in over the distances the trees fade out (**Draw Distance**, or **Card Distance** for prefabs with levels),
  so there is no line where one takes over from the other. Nearer ground is never tinted.
- It follows how densely the layer is planted. At 1 the ground is wholly the canopy's color where crowns cover half of
  it or more, since seen from afar trees hide the ground behind them. Fields, clearings and lone trees keep their
  shape. Raise it to color thinner woods more.
- Ground a [Terrain Modifier](terrain-modifiers.md#trees-and-grass) clears of trees, such as a road, isn't tinted.
- Several layers can tint the same ground; their colors mix.

To match the color, stand where you can see trees near their draw distance and the hills behind them, and change
**Canopy Color** until the two agree. The default suits green broadleaf woods.

### Light through leaves

Sunlight shines through grass by the layer's **Translucency**. For your own tree prefabs, set **Translucency** on the
leaves' material and leave it at 0 on the bark (see
[Light through cloth and leaves](materials.md#light-through-cloth-and-leaves)). Leaves then glow with the sun behind
them, and the trunk doesn't. If the insides of the crowns look too dark, set the leaves' **Crown Depth** too, to about
4 m.

A prefab whose materials have no Translucency glows all over by the layer's own amount (0.5 for a new layer), bark and
all. Where the materials have it, that amount scales theirs: 0.5 leaves them as they are, 0.25 halves them.

[Baking a card](level-of-detail.md#cards) copies the leaves' three settings to the card's material the first time, so far
trees match near ones.

### Shadows

Each of the sun's four shadow cascades picks the levels its plants cast on its own, so a far tree's shadow costs less
than the tree:

- A cascade never casts a more detailed level than the plant would have where that cascade's shadows start. A tree
  right beside you drawn at level 0 casts level 0 into the first cascade, but the second cascade, which only covers
  shadows further out, casts the level the tree would draw there.
- The two far cascades also go the layer's **Far Shadow LOD** cheaper: one level by default. **Card** casts the last
  level there whatever the distance, the cheapest choice for forests whose far shadows are soft blobs anyway.
- The game-wide **Skip Shadow LOD Levels** (Settings > Graphics > Level of Detail, see
  [Levels of detail](level-of-detail.md#settings-for-the-whole-game)) makes every cascade that many levels cheaper on
  top, for low settings.

None of this changes what the camera draws, and light bakes and captures cast full detail. Grass
casts the levels it draws.

A cascade also leaves out the plants whose shadow can't fall anywhere it is used. Each cascade covers a square around
its stretch of the view, so it also holds plants beside and behind the camera; a plant there is only cast when its
shadow, stretched along the sun's light, reaches the part of the view that reads that cascade (or what a planar water
reflection shows). The picture stays the same. In a dense forest this saves about a sixth of the shadow triangles.

#### Trees past the Shadow Distance

Nothing casts a shadow past the sun's [Shadow Distance](light.md), but trees there keep about the shade they would have:
the light is held back by the leaves it would cross, those of the tree itself and those of the woods toward the sun. So
distant woods stay as dark as near ones, with lit tops and dark bases, and don't turn pale where the shadows end. It is
automatic for tree layers with **Cast Shadows** on, for the built-in trees and for prefabs whose leaves use a cut-out
(Masked) material. The ground under those trees still has no shadows, so a longer Shadow Distance helps where that shows.

### Lighter shadows

**Shadow Opacity** sets how dark one layer's shadows are, for all of its prefabs. It fades both kinds:

- the shadows the layer casts from the sun with **Cast Shadows** on;
- the small [contact shadows](camera.md) at the plants' feet. The camera's **Contact Shadows** adds these on its own, so
  grass has them even with **Cast Shadows** off.

Grass starts at 0.5: its blades are so thin that solid shadows under them can flicker like static. Raise it for a
stronger look, or lower it if the ground under the grass still looks restless. Trees and other objects start at 1.

### Trees in reflections

[Ray-traced reflections](reflections.md) show painted trees and other objects near the camera, behind it too, so a shop
window reflects the trees across the street. **Ray Tracing Quality** sets how many:

| Ray Tracing Quality | Reach | At most |
| --- | --- | --- |
| **Low** | 60 m | 500 plants |
| **Medium** | 150 m | 2,000 plants |
| **High** | 300 m | 6,000 plants |

Where there are more plants than that, the nearest are kept, and the farthest shrink away. No plant is reflected past
its layer's own draw distance.

- A prefab with levels of detail is reflected one level cheaper than it is drawn, and never as its card: a card is one
  flat picture turned to the camera. A prefab that is only a card isn't reflected.
- Reflected trees stand still. The wind doesn't move them.
- Turn **Visible in Reflections** off for layers nobody would miss in a mirror, such as pebbles or small bushes. That
  leaves more of the plants for the trees.
- Grass is never reflected by rays. Like all foliage, it still shows in Screen Space and Hybrid reflections where it is
  in view.

## Performance

Foliage is drawn entirely by the GPU: compute shaders scatter the grass, cull everything to the camera and to each
shadow cascade, and the plants are drawn with one indexed indirect draw per prefab mesh, whatever their number. The
CPU cost is a fraction of a millisecond. Painted prefabs draw from a copy of each mesh with its shared corners merged,
so the GPU shades each corner about once instead of once per triangle that uses it.

- Past about 14 m (18 m for tall grass) the built-in grass switches to a cheaper version with fewer, wider blades. It
  looks the same at that distance and has about a third of the triangles. Shadows always use the cheap version.
- **Density** and **Draw Distance** are what decide the cost of grass: the plants drawn grow with density times distance
  squared. The defaults are a good balance; check the profiler's **Foliage.Instances** and **Foliage.Triangles**
  counters, and the GPU passes **GPU.Foliage.Scatter**, **Prepass**, **Forward** and **Shadows**, as you change them.
- Grass shadows are off by default. Turning them on for a dense layer can cost as much as drawing the grass again.
- Tree shadows can cost several times the trees themselves, since up to four cascades draw them. The profiler's
  **Foliage.ShadowTriangles** counter shows the triangles all cascades cast; **Far Shadow LOD** and **Skip Shadow LOD
  Levels** are what bring it down (see [Shadows](#shadows)).
- Trees in ray-traced reflections cost a little for each plant kept: the profiler's **Rays.Plants** counter shows how
  many, and **GPU.RayScene** and **GPU.RayTrace** what they add. Layers with **Visible in Reflections** off add nothing.
- One view holds up to 4 million plants, counting the camera and every shadow cascade. Placed objects only take room
  for what is in view, so even millions of painted trees rarely come close. If a view would need more, the farthest
  plants are left out first, and the profiler's **Foliage.Dropped** counter says how many.
- Plants wholly hidden behind the terrain or objects (a forest on the far side of a hill or behind a house) are left out by the camera's
  [occlusion culling](occlusion-culling.md): the profiler's **Occlusion.Plants** and **Occlusion.Grass** counters say
  how many.

## How foliage is stored

In the terrain's file, per tile:

- each grass layer's **density**, one byte per square of ground (0 none, 255 full), only for tiles that have any;
- each **object**: where it stands on the tile, its size, its turn, its layer and which of the layer's prefabs it is
  (16 bytes). Its height comes from the ground when it is drawn.

The **layers' settings** (their prefabs, density, colors, distances, shadows and so on) are in the terrain's `.meta`
file, a small text file beside it that also holds its ID:

- Changing a setting, or adding a layer, writes only that small file. The `.terrain` file, which can be hundreds of MB,
  stays exactly as it was, so version control such as Git LFS doesn't store another copy of it. Painting, sculpting and
  removing a layer that has something painted do change the `.terrain` file (or only the small files around the edit,
  when the terrain is [saved in blocks](terrain.md#saving-in-blocks)).
- Commit both files, and keep them together when you move the terrain outside the editor.
- The `.terrain` file has a copy of the settings from the last time it was written itself. That copy is used when the
  `.meta` file has no settings (a terrain from before they were kept there), and when something else has replaced the
  `.terrain` file with settings of its own since.
- If two people change settings at once, version control may leave a merge conflict in the `.meta` file. The Console says
  so when the terrain loads, and Mantra doesn't write over the file until you have sorted it out.
- A script or tool should save straight to the terrain's own path. Saving under another name and moving the file into
  place works, but writes the whole terrain again.

[Terrain Modifiers](terrain-modifiers.md#trees-and-grass) can hide objects and thin grass where they reach, without
changing what is stored: turn the modifier off and everything is back.

## Scripting

`TerrainData` holds the layers and what is painted; `FoliageBrush` paints like the editor's brush.

| Member | What it does |
| --- | --- |
| `FoliageLayer.Create(kind, name)` | A new layer with the defaults above (built-in grass, or built-in trees). |
| `TerrainData.AddFoliageLayer(layer)` | Adds a layer (null when there are already 16). Its `Id` names it from then on. |
| `TerrainData.RemoveFoliageLayer(id)` | Removes a layer and everything painted with it. |
| `TerrainData.FoliageLayers`, `GetFoliageLayer(id)` | The layers. |
| `TerrainData.MarkFoliageLayersChanged()` | Call after changing a layer's settings. |
| `Graphics.TreeDistanceScale`, `Graphics.GrassDistanceScale` | Scale how far every layer draws, for a game's options menu. See [Distances for the whole game](#distances-for-the-whole-game). |
| `FoliageLayer.DrawDistance`, `CardDistance` | How far the layer draws, and how far its prefabs' last level draws past that (0: no further). |
| `FoliageLayer.Translucency` | How much sunlight shines through the layer's plants (see [Light through leaves](#light-through-leaves)). |
| `FoliageLayer.CanopyTint`, `CanopyColor` | How strongly the ground is colored where the layer's objects are too far away to draw (0: off), and the color (linear). |
| `FoliageLayer.SimplifyFarPlants` | **Simplify Far Plants**: cheaper versions of a grass layer's prefabs a few meters away (default true). |
| `FoliageLayer.ShadowLodOffset` | **Far Shadow LOD**: how many levels cheaper the far cascades cast (default 1), or `FoliageLayer.ShadowCard` for always the last level. |
| `FoliageLayer.VisibleInReflections` | **Visible in Reflections**: whether ray-traced reflections show the layer's objects near the camera (default true). |
| `TerrainData.GetDensity(layer, x, z)`, `SetDensity(layer, x, z, value)` | A grass layer's density (0 to 1) at a point, in the terrain's own space. |
| `TerrainData.FillDensityFromPaint(layer, paintLayer, threshold)` | Grass everywhere from a [terrain layer](terrain.md#terrain-layers), by its `Id` (the **Follow** button). |
| `TerrainData.AddInstance(layer, prefab, x, z, scale, yaw)` | Places one object. |
| `TerrainData.CountInstances(layer)` | How many objects a layer has (hidden ones included). |
| `TerrainData.IsObjectHidden(x, z)` | Whether a [Terrain Modifier](terrain-modifiers.md#trees-and-grass) hides the objects standing at a point. |
| `FoliageBrush.Apply(data, x, z)` | One dab of the brush, as in the editor: `Layer`, `Radius`, `Strength`, `Falloff`, `Density`, `Erase` and the slope and height filters. |
| `FoliageBrush.ApplyEverywhere(data)` | The brush over the whole terrain (**Paint All**). |

Built-in prefabs are named by `BuiltinFoliage.Grass`, `TallGrass`, `Flowers`, `PineTree` and `BroadleafTree`.

## Examples

### Grass and a forest on a generated terrain

```csharp
using Mantra.Engine;

// On start, grows grass wherever the terrain's first paint layer is grass, then scatters a forest over the
// gentler slopes above 20 m.
public class Wilderness : Component
{
    public float ForestFrom { get; set; } = 20f;

    protected override void Start()
    {
        if (GameObject.GetComponent<Terrain>()?.TerrainData is not { } data)
            return;

        FoliageLayer? grass = data.AddFoliageLayer(FoliageLayer.Create(FoliageKind.Grass, "Meadow"));
        if (grass is not null)
        {
            grass.Prefabs = [new FoliagePrefab(BuiltinFoliage.Grass), new FoliagePrefab(BuiltinFoliage.Flowers, 0.05f)];
            data.MarkFoliageLayersChanged();
            data.FillDensityFromPaint(grass.Id, paintLayer: 0, threshold: 0.3f);
        }

        if (data.AddFoliageLayer(FoliageLayer.Create(FoliageKind.Objects, "Forest")) is { } forest)
        {
            new FoliageBrush { Layer = forest.Id, Strength = 1f, MaxSlope = 30f, MinHeight = ForestFrom }
                .ApplyEverywhere(data, new Random(7));
        }
    }
}
```

### A ring of trees

```csharp
using Mantra.Engine;

// Plants a ring of pine trees around the terrain's middle, each a slightly different size.
public class TreeRing : Component
{
    public int Count { get; set; } = 24;
    public float Radius { get; set; } = 40f;

    protected override void Start()
    {
        if (GameObject.GetComponent<Terrain>()?.TerrainData is not { } data)
            return;

        FoliageLayer? trees = data.AddFoliageLayer(FoliageLayer.Create(FoliageKind.Objects, "Ring"));
        if (trees is null)
            return;
        trees.Prefabs = [new FoliagePrefab(BuiltinFoliage.PineTree)];
        data.MarkFoliageLayersChanged();

        float middle = data.TileSize * 0.5f;
        var random = new Random(1);
        for (int i = 0; i < Count; i++)
        {
            float angle = i * MathF.Tau / Count;
            data.AddInstance(trees.Id, 0, middle + MathF.Cos(angle) * Radius, middle + MathF.Sin(angle) * Radius,
                scale: 0.8f + 0.4f * random.NextSingle(), yaw: random.NextSingle() * MathF.Tau);
        }
    }
}
```
