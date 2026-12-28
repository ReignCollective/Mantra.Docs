# Water

A **Water** component draws a water surface at its object's height: a pool or a pond (**Rectangle**), water of any
shape with islands in it (**Outline**), a river or stream that runs downhill along a curve (**River**), or a sea that reaches the horizon wherever the camera goes (**Ocean**). It moves with waves made from the wind, shows what is
under it bent and colored by the water, reflects what is above it, and foams along shores and on steep crests. It is
lit like everything else, so with no light it is black.

## Adding water

In the Hierarchy, right-click and pick **Create Water**, then:

| Item | What you get |
| --- | --- |
| **Lake** | A 20 x 20 m Rectangle with the Lake look. |
| **Pool** | An 8 x 4 m Rectangle, 2 m deep, with the Pool look (clear, nearly still, no foam). |
| **Ocean** | Endless Ocean water with the Ocean look. |
| **River** | A River with the River look along a short, gently bent 40 m curve, 8 m wide and 1.5 m deep. Move its points with **Edit Spline**. |

Or add it to any object with **Add Component > Environment > Water**. Move the object to set the water's height. A
Rectangle or an Outline also turns and scales with its object; when a Rectangle is selected, the Scene view outlines
its surface and the box of its Depth.

When a water is selected, the Scene view also draws a thin white line where it meets the ground (terrains and
meshes), so you can see where its shore is from above.

## Water of any shape

With **Shape** set to **Outline**, the water fills the closed curves of a [Spline](spline.md) on the same object, at the
object's height. Choosing Outline in the Properties panel adds a Spline with a square curve the size of the rectangle
if the object has none (or press **Add Outline**); then press **Edit Spline** (or `P`) and move, add and delete points
like any other spline. Points marked **Corner** make sharp corners, for a quay or a canal.

- **Islands**: a closed curve inside another is dry land, one inside that is water again, and so on.
- **Open curves** make no water. The Properties panel says how many are left out, so you can close them.
- Only the curves' shape seen from above counts: the points' heights, widths and depths are not used.

### Fit to Shore

Instead of drawing the outline by hand, put the object over the place the water should fill, at the height of its
surface, and press **Fit to Shore**. The outline becomes the area water poured in there would cover, held in by higher
ground (terrains and meshes, including those with no collider), with dry land inside it as islands. Press it again
after the ground or the water's height changes. It is one undo step.

- **Edge Overlap** pushes the edge this many meters out under the banks, so it ends where the ground hides it (1 by
  default).
- If the ground does not hold the water in all round, the outline stops where the search stopped (up to 4 km across)
  and the button says it spills: raise the banks or lower the water.
- Where the ground at the object is above the water, nothing changes and the button says why.

The fitted outline is a Spline like any other, so you can edit it afterwards. Fit to Shore also works on a Rectangle:
it turns it into an Outline.

## Rivers

With **Shape** set to **River**, the water runs along the curves of a [Spline](spline.md) on the same object, from each
curve's first point to its last. Choosing River in the Properties panel adds a Spline with a short curve if the object
has none (or press **Add River Curve**); then press **Edit Spline** (or `P`) and move, add and delete points.

- **Height**: the surface is at each point's height (with the object's), blended smoothly between points, so a river
  runs downhill wherever its points do. Put each point at the height the water should be there.
- **Width, Depth and Speed** come from the points too: a river can be a narrow, quick stream in the hills and widen,
  deepen and slow down toward a lake. Turn on the Spline's **Show Widths** to see and drag the widths. The water's own
  **Depth** is not used.
- **It flows**: ripples, foam and caustics move downstream at **Flow Speed** times each point's Speed. It runs faster
  where the river drops (**Speed From Slope**) and slower near its banks than in the middle.
- **Rapids**: where the surface drops steeply (more than **Rapids Slope**), it foams white (**Rapids Foam**).
- **Edge Overlap** pushes the water out this many meters past each point's width, under the banks, so its edge ends
  where the ground hides it. On the inside of a tight bend it stops short, so the two sides never cross.
- **Tributaries**: several curves make several rivers in one object. A curve whose end lies in another curve's water
  (a stream that ends inside a bigger river) joins it there: its surface comes down to the bigger river's level, it
  stays whole up to the river's edge, then fades out across the river. Put the stream's last point a little way into
  the river.
- **Ends**: what an open end that is not in another curve does. `Fade` (the default): it fades out over about its
  width where it is, for a river that runs out of sight or into the ground. `Into Water`: where an end lies in another
  water (a lake, the sea, another River object), it comes down to that water's level and fades out across it, the same
  way a tributary joins. Put the last point in the lake; the river follows the lake if the lake moves or its level
  changes. `Waterfall`: the same where an end lies in another water; anywhere else it pours over the edge where it
  ends and falls to the ground or the water below (see [Waterfalls](#waterfalls)).
- **Reverse** flows the other way, from each curve's last point to its first, without moving any points.

The thin white shoreline line the Scene view draws for a selected water follows a river's banks too.

### Waterfalls

Where a river drops at least **Fall Height** (2 m by default) steeply (more than 0.7 m down for every meter along), it
becomes a waterfall: the water leaves the top level, curves over the edge and falls faster and faster to the bottom.
The falling sheet is white, streaked water that pours down at the speed water falls; a tall fall thins and breaks up
toward the bottom. Below it, the pool churns white and settles downstream.

- **Making one**: put two points close together across the drop, one at the top and one at the bottom, a few meters
  apart along the river. A drop lower than Fall Height (or every drop, with Fall Height 0) stays rapids.
- **A river that ends at a cliff**: set **Ends** to `Waterfall`. Where the last point is not in another water, the
  river carries on past it the way it runs, thrown off the edge at its flow speed, and falls until it reaches the
  ground or a water below (a lake, the sea, another river). If it is too slow to clear the cliff it runs down the
  face instead. Ground higher than the water at the end (the bank around a channel that stops short of the edge)
  doesn't stop it, so the last point can be a little way back from the edge.
- **Carve Terrain** digs a fall's channel down to the straight line from its top to its bottom, so the rock never
  shows through the curved sheet.
- **Spray and sound**: while the game plays, each fall gets a child object, **Waterfall 1**, **Waterfall 2** and so on,
  never saved, with a [Particle System](particle-system.md) of fine spray rising where the water lands (more for wider and
  taller falls) and a looping [Audio Source](audio.md) of **Fall Sound**, louder and heard farther for taller falls.
  Turn **Spray** off, or clear Fall Sound, for neither. `FallEffects` lists them from a script, to change their
  settings.

```csharp
using Mantra.Engine;

// Quieter, smaller waterfalls: turn down each one's spray and sound once the game is running.
public class QuietFalls : Component
{
    private bool _done;

    protected override void Update()
    {
        Water water = GameObject.GetComponent<Water>()!;
        if (_done || water.FallEffects.Count == 0)
            return;
        foreach (GameObject fall in water.FallEffects)
        {
            fall.GetComponent<ParticleSystem>()!.Rate *= 0.5f;
            fall.GetComponent<AudioSource>()!.Volume *= 0.5f;
        }
        _done = true;
    }
}
```

The falls are made again whenever the river or these settings change, so changes made from a script last until then.

### Currents

Moving water pushes things along. A River flows by itself; a Rectangle, Outline or Ocean can have a **Current** too
(**Current Speed** and **Current Direction**), for a lake's outflow, a tidal channel or a sea current. Its ripples and
foam drift with it, and the Scene view draws a selected water's current as an arrow.

- Floating bodies drift with it: [Buoyancy](buoyancy.md)'s **Current Drag** says how much (0.5 by default: a crate
  drifts at about half the river's speed). A log swings round where one end is in faster water than the other.
- Swimmers: Mantra has no built-in swimming, but `Water.CurrentAt(point)` is the current wherever a point is in water
  (zero elsewhere). Add it to how a character moves while it is in the water:

```csharp
using System.Numerics;
using Mantra.Engine;

// A swimmer the river carries along: its own stroke plus the current where it is.
public class Swimmer : Component
{
    public float Speed = 2f;

    protected override void FixedUpdate()
    {
        CharacterController controller = GameObject.GetComponent<CharacterController>()!;
        Vector2 input = Input.Action("Move").ReadVec2();
        var stroke = new Vector3(input.X, 0f, input.Y) * Speed;
        controller.Move(stroke + Water.CurrentAt(controller.Position));
    }
}
```

- `SampleFlow(point)` gives one water's current: for a River, downstream at the speed its ripples move (faster where
  it drops, slower toward the banks, easing out at its ends); zero outside the water.
- A river's sound: put an [Audio Source](audio.md#sound-along-a-river) on the River with **Along Spline** set to
  **Nearest Point**, and one looping sound is heard all along it, louder over rapids. The built-in
  `BuiltinAudioClips.River` is a sound to start with.

The current never changes over time and is worked out from the water's settings alone, so in a networked game the
server and every player agree on it without sending anything.

### Fitting a river to the ground

Two buttons under a River's settings shape the river and the terrain to each other. Each is one undo step, and both can
be pressed again after you move points.

- **Fit to Terrain** puts each point on the terrain below it: at the level the ground there holds, which is its lower
  bank (the ground at the river's edges), or its bed (the lowest ground across its width) plus its Depth where that is
  lower. Then it evens the heights out so the river never runs uphill the way it flows: a point the ground would put
  higher than the one before it is brought down to it. Mark a point **Locked** (in Edit Spline) to keep a height you set
  by hand, such as a dam's or a lake's level; the points just before a Locked point that is higher than them come up
  to it. Meshes (bridges, rocks) are not counted, only terrains.
- **Carve Terrain** digs the channel into the terrain: the bed is the point's Depth below the surface across the middle
  of the river, rising to the surface at the water's edge, then the banks slope up to the ground around over **Bank
  Width**. It only digs, so ground that is already lower (a pit, a lake's basin) stays as it is. It only touches the
  terrain tiles the river crosses, so it is quick on big terrains. Under **Ground** you can also have it paint a terrain
  layer on the bed (**Bed Layer**) and the banks (**Bank Layer**), and clear grass, trees and rocks from the water
  (**Clear Foliage**, on by default).

A good order for a new river: draw its points roughly over the valley, press **Fit to Terrain**, check the heights
(lock any you want to keep and fit again), then **Carve Terrain**. Where a stream joins a river, the deeper bed wins, so
the main river's bed runs on under the join.

### Rivers from a generator

A whole river network can be made from code in one call: `Water.SetRiver(curves)` takes a list of curves, each a list of
`SplinePoint`s from source to mouth (in the object's own space: with the object at the origin, unturned and unscaled,
that is world space). A curve whose last point lies in another curve's water joins it as a tributary. Then
`CarveTerrain()` digs every channel.

A terrain generator usually knows its rivers as cells of a grid: each with a water level, a width and a depth. This
joins such cells into curves: each curve starts at a cell nothing flows into and follows the water downhill until it
reaches a cell another curve already took (where it ends, inside that river) or has nowhere lower to go. Every few
cells become one point, and points keep the generator's levels (Locked, so Fit to Terrain leaves them).

```csharp
using System.Numerics;
using Mantra.Engine;

public readonly record struct RiverCell(float X, float Z, float Width, float Depth, float Level);

public static class RiverNetworks
{
    public static List<List<SplinePoint>> TraceRivers(IReadOnlyList<RiverCell> cells, float cellSize, int keepEvery = 4)
    {
        var byCell = new Dictionary<(int, int), int>();
        for (int i = 0; i < cells.Count; i++)
            byCell[((int)MathF.Round(cells[i].X / cellSize), (int)MathF.Round(cells[i].Z / cellSize))] = i;

        // Where each cell's water goes: its lowest river neighbour, if lower than itself.
        var next = new int[cells.Count];
        var fedBy = new int[cells.Count];
        foreach (((int x, int z), int i) in byCell)
        {
            next[i] = -1;
            float lowest = cells[i].Level;
            for (int dz = -1; dz <= 1; dz++)
                for (int dx = -1; dx <= 1; dx++)
                    if ((dx, dz) != (0, 0) && byCell.TryGetValue((x + dx, z + dz), out int j) && cells[j].Level < lowest)
                    {
                        lowest = cells[j].Level;
                        next[i] = j;
                    }
            if (next[i] >= 0)
                fedBy[next[i]]++;
        }

        // The biggest rivers first (the widest at their mouth), so a main river stays one curve and its tributaries end in it.
        var taken = new bool[cells.Count];
        var curves = new List<List<SplinePoint>>();
        IEnumerable<int> sources = Enumerable.Range(0, cells.Count).Where(i => fedBy[i] == 0)
            .OrderByDescending(i => Mouth(i).Width);
        foreach (int source in sources)
        {
            var path = new List<int>();
            int at = source;
            while (at >= 0 && !taken[at])
            {
                taken[at] = true;
                path.Add(at);
                at = next[at];
            }
            if (at >= 0)
                path.Add(at);   // the cell of the river it joins: the curve ends inside it
            if (path.Count < 2)
                continue;

            var points = new List<SplinePoint>();
            for (int k = 0; k < path.Count; k++)
            {
                if (k % keepEvery != 0 && k != path.Count - 1)
                    continue;
                RiverCell c = cells[path[k]];
                points.Add(new SplinePoint(new Vector3(c.X, c.Level, c.Z), c.Width, c.Depth, Locked: true));
            }
            curves.Add(points);
        }
        return curves;

        RiverCell Mouth(int i)
        {
            int guard = 0;
            while (next[i] >= 0 && guard++ < cells.Count)
                i = next[i];
            return cells[i];
        }
    }
}
```

Then, on an object at the origin:

<!-- fragment -->
```csharp
Water rivers = GameObject.GetComponent<Water>()!;
rivers.SetRiver(RiverNetworks.TraceRivers(cells, cellSize));
rivers.CarveTerrain();   // every terrain in the scene; or pass one Terrain
```

As a guide, 78 km of rivers over a 12 x 12 km terrain (4 m between samples) takes about 3 seconds to carve in a Debug
build, less in Release. One River object can hold a whole network (up to 100,000 points); split a very large world's
rivers into a few objects if you want to carve or edit regions apart.

## Settings

| Setting | Default | What it does |
| --- | --- | --- |
| **Shape** | `Rectangle` | `Rectangle`: a rectangle of **Size** at the object's height. `Outline`: the closed curves of a Spline on the same object (see [Water of any shape](#water-of-any-shape)). `River`: water along the curves of a Spline on the same object, at its points' heights, widths and depths (see [Rivers](#rivers)). `Ocean`: endless water at the object's height, out to the camera's far clip. |
| **Size** | `20, 20` | Rectangle only. Meters along the object's X and Z (times its scale). |
| **Depth** | `10` | Rectangle and Outline. How deep the body of water is, in meters. Where nothing solid is under the surface (a pool floating in the air), the water is this deep. |
| **Edge Foam** | `0` | Outline only. Meters. A band of foam along the outline's edge, for water against a wall or a quay where there is no shallow shore to foam. 0 is none. |
| **Edge Overlap** | `1` | Outline and River. Meters. How far **Fit to Shore** pushes an Outline's edge out under the banks, and how far a River reaches past its points' widths. |
| **Current Speed** | `0` | Rectangle, Outline and Ocean. Meters per second a current moves the water (see [Currents](#currents)): its ripples and foam drift with it, and it carries floating bodies. 0 is still water. |
| **Current Direction** | `0` | Rectangle, Outline and Ocean. Degrees around +Y the current runs: 0 toward +X, 90 toward +Z. |
| **Flow Speed** | `1.5` | River only. Meters per second the surface moves downstream (times each point's Speed). 0 is still. |
| **Speed From Slope** | `0.5` | River only. How much faster it runs where it drops: 0 the same everywhere, 1 up to five times as fast (where it drops 5 cm or more for every meter along). |
| **Rapids Foam** | `0.5` | River only. How white the water gets where it drops steeply: 0 to 1. |
| **Rapids Slope** | `0.05` | River only. How steep a drop starts to foam, in meters down for every meter along (0.05 is 5%); it is all white water from about twice that. |
| **Ends** | `Fade` | River only. `Fade`: open ends fade out over about the river's width. `Into Water`: an end that lies in another water comes down to its level and fades out across it (see [Rivers](#rivers)). `Waterfall`: the same in another water; anywhere else it pours over the edge and falls to the ground or water below (see [Waterfalls](#waterfalls)). |
| **Reverse** | off | River only. Flows from each curve's last point to its first. |
| **Fall Height** | `2` | River only, under Waterfalls. Meters. A steep drop at least this high is a waterfall; lower ones stay rapids. 0 is no waterfalls. |
| **Spray** | on | River only, under Waterfalls. While playing, spray rises where each waterfall lands. |
| **Fall Sound** | `Waterfall` (built in) | River only, under Waterfalls. The looping sound each waterfall plays while playing. Clear it for none. |
| **Bank Width** | `4` | River only, under Ground. Meters from the water's edge over which **Carve Terrain** slopes the banks up to the ground around. |
| **Bed Layer** | `None` | River only, under Ground. The terrain layer **Carve Terrain** paints on the river's bed. |
| **Bank Layer** | `None` | River only, under Ground. The terrain layer **Carve Terrain** paints on its banks. |
| **Clear Foliage** | on | River only, under Ground. **Carve Terrain** also clears grass and placed foliage (trees, rocks) from the water. |
| **Preset** | `Lake` | Fills in the settings below with the look of a kind of water (see [Presets](#presets)). Changing any of them makes it `Custom`. |
| **Water Color** | blue-green | The color the water takes where it is deep. It is the color the water scatters, lit by the scene's light (like fog), not a light of its own. |
| **Clarity** | `6` | How far you can see into the water, in meters, before it is mostly its own color. Red fades first, then green, then blue, so shallow water is clear and deep water takes its color. |
| **Wind Speed** | `5` | Meters per second. Stronger wind makes longer, higher waves. |
| **Wind Direction** | `0` | Degrees around +Y: 0 blows toward +X, 90 toward +Z. The waves travel with it. |
| **Wave Height** | `1` | Scales the waves: 0 is still water, 1 what the wind makes, up to 4. |
| **Choppiness** | `0.5` | 0 is round, rolling waves; 1 sharp crests and flat troughs. |
| **Ripples Texture** | `Water Ripples` (built in) | The small ripples: a tiling normal map, scrolled two ways across the surface. Pick your own .png or clear it for no ripples (see [Your own textures](#your-own-textures)). |
| **Ripples Scale** | `4` | Meters. The size of the small ripples' pattern. |
| **Ripples Strength** | `0.5` | How strongly the ripples bend the surface: 0 to 1. |
| **Roughness** | `0.05` | 0 is a mirror. Rougher water blurs its reflections and spreads the sun's highlight. |
| **Refraction** | `0.5` | How much the waves bend what is seen under the water: 0 to 1. |
| **Shore Foam** | `0.6` | Meters. Foam where the water is shallower than this: along shores, around rocks and posts. 0 is none. |
| **Crest Foam** | `0.3` | Foam on the steepest wave crests: 0 to 1. |
| **Foam Texture** | `Water Foam` (built in) | The foam's pattern: a tiling mask, white where there is foam. Pick your own .png or clear it for no foam. |
| **Foam Scale** | `3` | Meters. The size of the foam's pattern. |
| **Caustics** | `0.5` | How strongly the sunlight on things under the water gathers into moving bright lines: 0 to 1. They move the light around, never add any, and fade out a few meters down. |
| **Caustics Texture** | `Water Caustics` (built in) | The caustics' pattern: a tiling grayscale image. Pick your own .png or clear it for none. |
| **Caustics Scale** | `2` | Meters. The size of the caustics' pattern. |
| **Reflections** | `Planar` | How the water shows what is above it: `Planar`, `RayTraced`, `ScreenSpace` or `ProbesAndSky` (see [Reflections](#reflections)). |
| **Reflection Resolution** | `Half` | Planar only. The size of the reflection against the view's: `Full`, `Half` or `Quarter`. |

### Presets

| Preset | Looks like |
| --- | --- |
| `Ocean` | Deep blue sea, a fresh breeze, foam on the crests and along the shore. |
| `Lake` | Blue-green water a few meters clear, small waves. |
| `Pool` | Clear light-blue water, nearly still, no foam. |
| `Swamp` | Murky green-brown water you cannot see into, still and a little dull. |
| `Tropical` | Turquoise water clear for meters, gentle waves, bright foam on the beach. |
| `Stylized` | Saturated blue, sharp crests and plenty of foam, for a cartoon look. |
| `Stream` | A clear, quick mountain stream: you see the stones on its bed, and it foams where it drops. |
| `River` | A green-blue river a few meters clear, running steadily, some foam at the banks and over drops. |
| `Muddy River` | Brown water you cannot see into, slow and heavy, little foam. |
| `Canal` | Still, dark green water that barely moves, no rapids. |

The river presets also set **Flow Speed** and **Rapids Foam**; the others leave them as they are.

To share one look between scenes, make a prefab of a Water object.

### Your own textures

**Ripples Texture**, **Foam Texture** and **Caustics Texture** take any .png in the project; the presets leave them as
they are. They should tile seamlessly, and they are read as plain data, not as colors (no sRGB):

- **Ripples Texture**: a tangent-space normal map, the kind most tools make (flat is the light blue `128, 128, 255`).
  Red tilts the surface toward +X and green toward +Z. **Ripples Scale** sets how many meters one copy covers, and
  **Ripples Strength** how strongly it bends the surface. Two copies scroll across each other, one turned, so the
  pattern does not repeat in plain sight.
- **Foam Texture**: a grayscale mask from its red channel. White is full foam, black is none: the shallow strip along a
  shore is only as foamy as the mask is bright, and crests foam only where the mask is not black. **Foam Scale** sets
  how many meters one copy covers.

- **Caustics Texture**: a grayscale pattern from its red channel. Two copies drift across each other and multiply, so
  the light is brightest where their bright lines cross. Keep its average mid gray (`128`): then the caustics move the
  light around without making the floor brighter or darker overall. **Caustics Scale** sets how many meters one copy
  covers.

The built-in ones are `BuiltinWaterTextures.Ripples`, `BuiltinWaterTextures.Foam` and `BuiltinWaterTextures.Caustics`
(`"builtin:Water Ripples"`, `"builtin:Water Foam"` and `"builtin:Water Caustics"`), to set back from a script.

## Waves

The waves are a set of eight waves made from the wind: the longest is the one that wind would raise on open water,
the others shorter, spread around the wind's direction. The same settings always make the same water. They follow the
game's time, so the time scale and pause apply to them; while the scene is not playing, the Scene view moves them
anyway, so you can see what you are setting.

Far away, waves too small to see are smoothed out, so the distance does not shimmer. The surface is drawn finer near
the camera and coarser far away (the Wireframe draw mode shows its grid).

### The height of the water in scripts

`SampleHeight` gives exactly the height that is drawn, waves included, at a point's x and z. `SampleNormal` gives the
surface's direction there. Use them for anything that rides on the water:

```csharp
using System.Numerics;
using Mantra.Engine;

// Keeps a buoy on the water's surface, tilted with the waves.
public class Bob : Component
{
    public Water? Water;
    public float Float = 0.2f;   // how far it sticks out of the water

    protected override void Update()
    {
        if (Water is null)
            return;

        Vector3 at = Transform.Position;
        Transform.Position = new Vector3(at.X, Water.SampleHeight(at) + Float, at.Z);

        // Keep its heading, tilt its up toward the water's.
        Vector3 forward = Vector3.Transform(Vector3.UnitZ, Transform.Rotation);
        Transform.Rotation = Rotations.LookRotation(forward, Water.SampleNormal(at.X, at.Z));
    }
}
```

| Member of `Water` | What it is |
| --- | --- |
| `SampleHeight(x, z)`, `SampleHeight(point)` | The surface's height there, in meters (the object's height plus the waves; for a River, its surface there, or the object's height away from it). |
| `SampleNormal(x, z)` | The surface's normal there. |
| `Contains(point)` | Whether a world point is in this water: under its surface (waves included) and, for a Rectangle or an Outline, inside it and no deeper than its **Depth**; for a River, inside its width (with **Edge Overlap**) and no deeper than its points' depth there. An Ocean reaches all the way down. |
| `Water.Find(point)` | The water a point is in, across every loaded scene of the playing world (from a component's code), or null. Where waters overlap, the one whose surface is highest there. `Water.Find(world, point)` asks a given world. |
| `SampleFlow(point)` | How fast and which way the water moves at a world point's x and z, in meters per second (level, world space): a River's flow there, or a Rectangle, Outline or Ocean's **Current**. Zero where this water is not. It ignores the point's height. |
| `Water.CurrentAt(point)` | The current of the water a point is in (see `Water.Find`), or zero. `Water.CurrentAt(world, point)` asks a given world. |
| `Height` | The surface's height at rest (the object's height). |
| `WaveTime` | The waves' clock: the game's time while playing, `Water.PreviewTime` otherwise. |
| `SetRiver(curves)` | Makes the water a River along these curves (each a list of `SplinePoint`s, source to mouth), replacing the Spline's curves (adding a Spline if there is none), in one call. Returns the Spline. See [Rivers from a generator](#rivers-from-a-generator). |
| `FitToTerrain(groundHeight)` | What **Fit to Terrain** does. With no arguments it reads the scene's terrains; or pass your own `groundHeight(x, z)`. Returns a `WaterTerrainFit`: `Moved` (points put on the ground), `NoGround` (points with no ground under them, left as they were) and `Problem` (why nothing ran, or null). |
| `CarveTerrain(terrain, beforeChange)` | What **Carve Terrain** does, on one terrain or (with none) every terrain in the water's scenes. `beforeChange` is called with each terrain tile just before it first changes (to keep a copy). Returns the tiles it changed. |
| `FitToShore(groundHeight, maxSize)` | What **Fit to Shore** does. With no arguments it reads the scene's terrains; pass your own `groundHeight(x, z)` (world meters, null for no ground there) to fit to anything else. `maxSize` caps the area searched (4000 m). Returns a `WaterShoreFit`: `Fitted`, `Spills`, `Islands` (how many) and `Problem` (why nothing changed, or null). |
| `OpenOutlineCurves` | Outline only: how many of the spline's curves are open and so make no water. |
| `HasRiverCurves` | River only: whether its spline has a curve of two points or more, so there is water to draw. |

`WaterShore.Shoreline(water, groundHeight)` gives the line where a water meets the ground as world-space segments
(what the Scene view draws), and `WaterShore.TerrainGround(world)` the ground height of a world's terrains, to pass to
either.

```csharp
using Mantra.Engine;

// Fits this object's water to the terrain when the level loads (after the terrain is made).
public class FitLake : Component
{
    protected override void Start()
    {
        WaterShoreFit fit = GameObject.GetComponent<Water>()!.FitToShore();
        if (fit.Problem is { } problem)
            Debug.Log(problem);
    }
}
```

## How it looks

Each point of the water shows:

- **What is under it**, bent by the waves (**Refraction**) and absorbed through as much water as lies between the
  surface and the ground behind it (**Clarity**, color by color). Shallow water shows the sand; deep water shows only
  its own color.
- **The water's own color**, lit by the sun (with its shadows), point and spot lights and ambient light, as much as the
  water hides of what is behind it.
- **Reflections**, more of them the flatter you look across the water (Fresnel), and the sun's highlight.
- **Foam** along shores and on crests, a rough white surface lit like the rest.
- **A soft edge**: the water fades out over the last few centimeters, so there is no hard line on the shore. An
  Outline's own edge is smooth too, a pixel wide wherever it shows (against a wall, or over a drop), and **Edge Foam**
  can add foam along it.
- **Fog**, like every other surface.

Under the water, things get less light the deeper they are: the water absorbs the sun's light and the ambient light on
their way down, red first. Where the sun shines in, its light gathers into moving **caustics** on everything under
the surface: the floor, rocks, a diver. They follow the light's slant and fade out a few meters down.

To make something float instead of riding on `SampleHeight` by hand, give it a Rigidbody and a
[Buoyancy](buoyancy.md).

## Under the water

When the camera goes into a water, the water becomes what it sees through:

- **Everything is seen through the water**, absorbed color by color with distance (red first, then green; **Clarity**
  sets how far you can see) and filled in with the water's own color, lit by the light coming down into it, dimmer the
  deeper the camera is. The sky and anything above the surface show through it too.
- **The surface from below** is a window overhead: straight up you see out, bent by the waves; further out than about
  49 degrees from straight up it reflects the water below back down (total internal reflection), like a ceiling of
  water.
- **Half in, half out**: a camera at the surface sees both, with a thin, soft waterline across the picture where the
  surface meets it (it follows the waves' height at the camera; the line itself is straight).
- **Sound** is muffled while the [Audio Listener](audio.md#audio-listener) is under water (**Muffle Under Water**).

Without light, under the water is black too: the water never gives off light of its own.

## Reflections

| Reflections | How | Good at | Not so good at |
| --- | --- | --- | --- |
| `Planar` | The scene drawn a second time, from the camera mirrored in the water, cut at the surface. | Exact: everything above the water shows, also what is off screen. | Costs one more (smaller, simpler) view per water height in sight. |
| `RayTraced` | Screen space first, then a ray through the [ray scene](reflections.md#what-rays-see) wherever screen space finds nothing. | What is off screen or hidden shows too, without drawing the scene twice. | Needs a GPU that can trace rays and **Ray Tracing Quality** Medium or High; reflected objects are lit more simply than in planar reflections. |
| `ScreenSpace` | Traced through this frame's image. | Almost free. | What is off screen or hidden behind something does not show in the water; near the screen's edges reflections fade to probes and the sky. |
| `ProbesAndSky` | Reflection probes and the sky only. | The cheapest. | Nearby objects do not show at all. |

Where planar or screen-space reflections find nothing, the water reflects the reflection probes around it and the sky.

**Ray Traced** water traces its rays where screen space finds nothing, as it is drawn (no blending over frames), so
moving waves never smear. It uses the game's **Ray Tracing Quality** (see
[Reflections](reflections.md#for-the-whole-game)): on Medium one ray serves each 2 x 2 block of pixels (a quarter of
the rays; waves hide the difference), on High every pixel traces its own; the quality also sets how far rays go and
what lights what they hit.
On Low, on a GPU that cannot trace rays, and in planar reflections of other waters, it is exactly `ScreenSpace`. Water
itself is not in the ray scene, so it never shows in another water's ray-traced reflection.

**Planar** reflections are drawn at **Reflection Resolution** (half the view's size by default) and leave out what
costs much and shows little in a reflection: ambient occlusion, screen-space reflections, bloom and auto exposure
(they use the view's exposure). Waters at the same height share one reflection, so a lake and an ocean at sea level
cost one; up to four heights per view get one, and any more use screen-space reflections. The water itself is not in
its reflection. Objects and lamps that lie wholly under the water are left out of the mirrored view, since nothing of
them could show in it.

The mirrored view only draws the part of the picture its water covers on screen (with a little room for the waves),
so a small pool in a big room costs a small view: fewer objects pass its culling and fewer pixels are drawn, at the
same sharpness. A lake that fills most of the screen gets the whole view. The mirrored view draws no sun shadow maps
of its own either: it uses the camera's, from the frame before, so the reflection of a sunlit wall keeps its shadows
for no extra drawing. Something that moves shows its shadow in the reflection one frame late, and a point the
camera's shadow maps do not reach (behind the camera, far off) is lit by the sun without a shadow in the reflection.

A planar reflection is only drawn for water that can be seen. Water inside the view but hidden behind walls (a pool
two rooms away) shows no pixel, and after three such frames in a row its mirrored view is no longer drawn. Water that
has not been seen yet counts as hidden too. When water comes into sight, it uses screen-space reflection for a frame or
two, then its planar reflection. The first frame of a newly opened scene draws every water's planar
reflection at once. So a level can have planar water in one room without the rooms around it paying for it. The profiler shows the mirrored view under `GPU.PlanarReflection` (and `Render.PlanarReflection`
on the CPU), and the water's own drawing under `GPU.Water`. `Render.PlanarReflectionDrawn` counts the objects the
mirrored views drew, and with `--profile-gpu-work` their work is counted in two parts: `PlanarReflection.Shadows` (the
mirrored view's own shadow maps, now only those of point and spot lights) and `PlanarReflection.Scene` (the rest of it). See [Counting GPU work](../tools/gpu-work.md).

A **River** with **Planar** reflections is mirrored at the height of its reach nearest the camera. Further up or
down a river that runs downhill that mirror no longer matches, so there its reflections fade to the reflection probes
and the sky. Reaches at very different heights in view at once (a river seen from high above) mostly reflect the sky.

`Graphics.WaterReflections` caps every water's reflections for the whole game, for a quality option in a settings menu:
each water reflects as its own **Reflections** asks, but no better than the cap. From the best to the cheapest:
`Planar`, `RayTraced`, `ScreenSpace`, `ProbesAndSky`. See
[Graphics settings](../scripting/graphics.md#water-reflections).

## See-through things and water

Water is drawn with the see-through things (see [Draw order](transparency.md#draw-order)): see-through objects wholly
under the surface are drawn before it and show through it, absorbed with what is behind them but not bent; everything
else is drawn after it, so smoke, glass and holograms above the water are never covered by it. Water does not write
depth, and it casts no shadows.

## Where waters overlap

Where two waters overlap (a stream joining a river, a river running into a lake, two Rectangles side by side), each
pixel shows only the front-most water that covers it, so the overlap is never darker or brighter than either water
alone. A water's fading edge or end is the exception: it is drawn over the water under it, so a stream blends into the
river it joins. When waters that may overlap are in view (their areas meet and their surfaces are within a meter of
each other in height, or a River has a tributary), a small extra pass finds the front-most one; the profiler shows it
as `GPU.WaterFront`. Other waters cost nothing extra.

## Draw modes

In the Scene view's **Unlit** draw mode water shows as its flat Water Color; **Wireframe** shows the grid it is drawn
with.

## Not yet

- Under the water the surface is flat as far as the water's haze goes (only the surface itself, seen from below, has
  waves), and light shafts in the water are not drawn.
- The waves push nothing sideways: floating things bob and tip with them, and drift only with a current or a river.
- A waterfall's sheet is one surface: no water behind it, and it never splits around rocks. It falls along the
  river, so a fall that overhangs much (water thrown far out) needs its bottom point far enough out to match.
- An Outline is flat: water at different heights (stepped terraces) needs one Water per height.
