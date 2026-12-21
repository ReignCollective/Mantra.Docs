# Decals

A **Decal** lays a material's picture over whatever is inside a box: cracks, patches, potholes, oil stains and faded
lines on a road, leaf litter on a path, stains on a wall, posters, footprints. The picture follows the surface under it,
so a crack laid across a road bends over its crown and down onto the terrain at its edge, with nothing to model or
line up.

A decal changes the **color**, **bumps** (normal map) and **roughness** of the surface before it is lit, so lights,
shadows, reflections and fog treat it as part of that surface: a crack's groove catches the low sun, an oil stain shines
in it. Decals are cheap: hundreds can be in view along a road. For many decals without an object each, place them
[from code](#many-decals-from-code).

## Placing a decal

1. Right click in the Hierarchy > **Create 3D Object > Decal** (or **Add Component > Rendering > Decal** on any object).
   The new decal is an oil stain, 1 m across.
2. Move it onto a surface and pick its **Material**: one of the [built-in decals](#built-in-decals) or your own.
3. Set **Size**: X and Z are the picture's width and height, in meters; Y is how deep the box reaches. Surfaces inside
   the box get the picture, laid on from the top of the box (+Y) downward. The object's scale multiplies it.

Selected, a decal shows its box in the Scene view: the top face, where the picture is laid on from, is drawn bright and
the rest faint, an arrow points the way it is laid on, and a notch on the top face marks the picture's top edge. Turn
the object to turn the picture: its right edge is toward the object's +X and its top edge toward its +Z.

Clicking a decal's picture on a surface in the Scene view selects the decal (the one laid on top, where several cover
the spot), not the road under it.

Keep the box no deeper than it needs to be. A decal for a road can be 30 cm deep: everything in the box gets the
picture, so a deep box also paints a curb, a car parked over it, or the player's feet.

## Steep sides and the box's ends

A decal laid on from above shouldn't smear down a curb's side or a wall. **Max Angle** stops it: surfaces turned more
than that many degrees from the decal's direction (its object's up) get none of it, and it fades out over the
**Angle Fade** degrees before that. The default, 70 degrees fading over 20, covers a road's crown and banks and the
hills of a terrain, and leaves out curb faces and walls. Raise it for leaves that should cover a steep bank too.

**End Fade** fades the picture out near the top and bottom of the box, so it doesn't stop at a hard line where a slope
leaves the box. 0.1 (the default) fades it over the outer tenth of the box's depth at each end.

## Several decals on one spot

Where decals overlap, a higher **Sort Order** is laid over a lower one. For a road: patches at 0, cracks and potholes at
1, oil stains at 2, painted lines at 3 and leaves at 4, so a crack shows on a patch and leaves cover the lines. Decals
with the same Sort Order are laid on in no set order.

**Surfaces** picks what a decal goes on: **Everything** (meshes and the terrain), **Meshes** only (a road mesh but not
the grass beside it) or **Terrain** only (tire tracks on the ground that leave a rock alone).

**Affects** picks what a decal changes. Turn **Color** off for a decal that is only bumps, such as a seam pressed into
concrete. Turn **Normal** off to lay a picture on without its bumps, and **Roughness** off to leave the shine of the
surface under it alone.

## Built-in decals

The engine has its own decal materials for roads and worn places (made by the engine, free to use in any game). Pick
them in the Material slot's list, or name them in code with `BuiltinDecals`. Tint them with **Tint**: a yellow road
line, a red-brown stain.

| Decal | Reference | What it is |
| --- | --- | --- |
| Asphalt Crack | `builtin:Asphalt Crack` | A long crack across the picture with a few branches and hairlines: a groove with a dirty edge. |
| Asphalt Patch | `builtin:Asphalt Patch` | A rectangle of newer, darker asphalt with a glossy tar seam around it. |
| Pothole | `builtin:Pothole` | A round hole with steep broken walls and gravel at the bottom. |
| Oil Stain | `builtin:Oil Stain` | A dark, glossy oil stain with a few drops beside it (color and shine, no bumps). |
| Worn Road Line | `builtin:Worn Road Line` | A worn white paint stripe running from the picture's bottom to its top. It repeats seamlessly that way: for a whole line, make the box as long as the line and set **UV Size** to (1, length / width). |
| Fallen Leaves | `builtin:Fallen Leaves` | A scatter of autumn leaves, thinning out toward the edge. |

They are in the Project panel's built-in assets too, under **Decals**.

## Your own decal materials

Any [material](materials.md) can be a decal. The decal uses its:

- **base color** picture and its alpha: the alpha is where the decal covers, so the picture needs a soft alpha edge;
- **normal map**, for bumps;
- **metallic-roughness** picture (or its Roughness and Metallic values), for shine;
- **tiling and offset**.

Set the base color texture's **Wrap** to **Clamp** (see [Texture settings](materials.md#texture-settings)), so the
picture's edge isn't repeated at the box's edges. Leave it on Repeat for a picture that is meant to repeat, like a road
line.

For a sheet of several pictures in one texture, such as 4 by 4 cracks, pick one with the decal's **UV Offset** and
**UV Size** (under **Advanced**): offset (0.25, 0.5) and size (0.25, 0.25) is the second picture across in the third
row down. One material for the whole sheet keeps it all in one texture.

## What gets decals

Decals go on opaque meshes (including [custom shaders](custom-shaders.md) and [shader graphs](shader-graphs.md)) and the
[terrain](terrain.md). They aren't laid on:

- [foliage](foliage.md) (grass and trees), [water](water.md), [see-through materials](transparency.md),
  [particles](particle-system.md) or unlit materials;
- [baked light](probes.md): bakes see the surfaces without their decals.

Screen-space reflections and ambient occlusion see the surface's bumps and shine without the decal's; its color still
shows in them.

## Limits and cost

- Up to **2,048 decals** are drawn in each view at once. With more in view, the nearest are drawn. Out-of-view decals
  and decals past their **Draw Distance** (100 m by default; they fade out over the last tenth) cost nothing on the
  graphics card.
- Up to **32 decals** can cover one small block of the screen. Thousands of decals in one spot, such as hundreds of
  footprints over each other, lose some of them there.
- The graphics card's cost is in the pixels a decal covers, so many small decals cost about the same as a few big ones
  covering the same area. Each surface checks only the decals in its block of the screen.

The Game view's **Stats** show how many decals are drawn (**Decals**, under **Rendering**), and the profiler has a
**Render.Collect.Decals** marker for gathering them each frame.

## Many decals from code

A road tool can scatter hundreds of cracks and stains without an object for each: add them to the scene's decal list,
`scene.Decals`. They draw exactly like Decal components, with the same settings, but aren't saved with the scene (make
them again when it loads, or when your tool builds the road) and go away with it.

```csharp
using System.Numerics;
using Mantra.Engine;

// Scatters cracks, patches and oil stains along a road's spline, and paints a dashed yellow center line.
// Put it on the object with the road's Spline.
public class RoadWear : Component
{
    public int Seed { get; set; } = 1;
    public float CracksPerKm { get; set; } = 400f;

    private readonly List<DecalId> _placed = new();

    protected override void Start() => Scatter();

    protected override void OnDestroy() => Clear();

    public void Scatter()
    {
        Clear();
        Spline? spline = GameObject.GetComponent<Spline>();
        if (spline is null || spline.CurveCount == 0)
            return;

        var random = new Random(Seed);
        float length = spline.GetLength(0);

        // Wear: a crack, patch or oil stain every few meters, anywhere across the road.
        int count = (int)(length / 1000f * CracksPerKm);
        for (int i = 0; i < count; i++)
        {
            SplineSample at = spline.Evaluate(0, random.NextSingle() * length);
            Vector3 right = Vector3.Normalize(new Vector3(at.Direction.Z, 0f, -at.Direction.X));
            Vector3 spot = at.Position + right * (random.NextSingle() - 0.5f) * at.Width * 0.8f;

            float roll = random.NextSingle();
            (string material, float size, int order) = roll switch
            {
                < 0.6f => (BuiltinDecals.Crack, 1.5f + random.NextSingle() * 1.5f, 1),
                < 0.85f => (BuiltinDecals.Patch, 1f + random.NextSingle() * 2f, 0),
                _ => (BuiltinDecals.OilStain, 0.6f + random.NextSingle() * 0.6f, 2),
            };

            Place(new DecalPlacement
            {
                Position = spot,
                Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, random.NextSingle() * MathF.Tau),
                Size = new Vector3(size, 0.4f, size),
                Material = material,
                SortOrder = order,
                Surfaces = DecalSurfaces.Meshes,   // the road mesh, not the grass beside it
            });
        }

        // A dashed center line: 3 m dashes every 9 m, each turned to run along the road.
        for (float d = 0f; d < length; d += 9f)
        {
            SplineSample at = spline.Evaluate(0, d + 1.5f);
            Place(new DecalPlacement
            {
                Position = at.Position,
                Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathF.Atan2(at.Direction.X, at.Direction.Z)),
                Size = new Vector3(0.15f, 0.4f, 3f),
                Material = BuiltinDecals.RoadLine,
                Tint = new Vector3(1f, 0.75f, 0.1f),
                UvSize = new Vector2(1f, 3f / 0.15f),
                SortOrder = 3,
            });
        }
    }

    public void Clear()
    {
        foreach (DecalId id in _placed)
            Scene.Decals.Remove(id);
        _placed.Clear();
    }

    private void Place(DecalPlacement decal) => _placed.Add(Scene.Decals.Add(decal));
}
```

A placement's **Position** and **Rotation** are in world space, and move with the world's
[floating origin](floating-origin.md). Give it a **Parent** to place it in an object's space instead: the decal then
moves, turns and scales with that object, shows only while the object is active, and is removed when the object is
destroyed. Bullet holes that stay on a moving car's door:

```csharp
using System.Numerics;
using Mantra.Engine;

// Leaves a bullet hole where a shot along the object's forward hits something. Call Shoot from your weapon.
public class BulletHoles : Component
{
    public string HoleMaterial { get; set; } = "Decals/BulletHole.mat";
    public float Range { get; set; } = 200f;

    public void Shoot()
    {
        if (!Scene.Physics.Raycast(Transform.Position, Transform.Forward, out RaycastHit hit, Range))
            return;

        // The box's up (+Y) along the surface's normal, so the hole is laid on the surface it hit.
        Vector3 across = Vector3.Cross(hit.Normal, MathF.Abs(hit.Normal.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitX);
        Quaternion facing = Rotations.LookRotation(across, hit.Normal);

        // In the hit object's space, so the hole moves with it and goes when it is destroyed.
        Transform target = hit.Transform;
        Scene.Decals.Add(new DecalPlacement
        {
            Parent = target,
            Position = target.InverseTransformPoint(hit.Point),
            Rotation = Quaternion.Inverse(target.Rotation) * facing,
            Size = new Vector3(0.08f, 0.04f, 0.08f) / target.LossyScale.X,   // the object's space is scaled with it
            Material = HoleMaterial,
            MaxAngle = 90f,
        });
    }
}
```

Start a placement from `new DecalPlacement()` or `new DecalPlacement { ... }`: those have the defaults below.
`default(DecalPlacement)` has a zero size and draws nothing.

## Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Material` | material | Oil Stain from the Create menu, otherwise none | The material whose picture is laid on: its color and alpha, normal map and roughness. Empty draws nothing. |
| `Size` | `Vector3` | `1, 1, 1` | The box, in meters (times the object's scale): X and Z are the picture's width and height, Y how deep the box reaches. At least 0.01. |
| `Opacity` | `float` | `1` | How strongly the decal covers what is under it, 0 to 1 (times its picture's alpha). |
| `Tint` | `Vector3` | `1, 1, 1` | Multiplies the picture's color (linear RGB). |
| `AffectsColor` | `bool` | `true` | The decal changes the color of what is under it. |
| `AffectsNormal` | `bool` | `true` | The decal's normal map changes the bumps of what is under it. |
| `AffectsRoughness` | `bool` | `true` | The decal's roughness and metallic change those of what is under it. |
| `Surfaces` | `DecalSurfaces` | `Everything` | **Everything**, **Meshes** or **Terrain**. |
| `MaxAngle` | `float` | `70` | Surfaces turned more than this many degrees from the decal's direction get none of it. 0 to 180. |
| `AngleFade` | `float` | `20` | Degrees before Max Angle over which the decal fades out. 0: a hard cut. |
| `EndFade` | `float` | `0.1` | How much of the box's depth fades out at its top and bottom ends, 0 to 0.5. |
| `DrawDistance` | `float` | `100` | Meters from the camera the decal is drawn to; it fades out over the last tenth. At least 1. |
| `SortOrder` | `int` | `0` | Higher decals are laid over lower ones. |
| `UvOffset` | `Vector2` | `0, 0` | Advanced: where the part of the picture used starts, 0 to 1 across and down the picture. |
| `UvSize` | `Vector2` | `1, 1` | Advanced: the size of the part of the picture used. Above 1 repeats the picture (with a Repeat texture). |

`DecalPlacement` has the same settings, plus `Position`, `Rotation` (identity lays it on from above) and `Parent` (null:
world space).

The scene's decal list, `scene.Decals` (main thread only):

| Member | Description |
| --- | --- |
| `DecalId Add(in DecalPlacement decal)` | Adds a decal and returns its id. |
| `bool Set(DecalId id, in DecalPlacement decal)` | Changes a decal's placement and settings; false if it isn't in the list. |
| `bool TryGet(DecalId id, out DecalPlacement decal)` | Reads one back. |
| `bool Contains(DecalId id)` | Whether it is still in the list (a decal with a parent is removed when the parent is destroyed). |
| `bool Remove(DecalId id)` | Removes one; false if it was already gone. |
| `void Clear()` | Removes them all. |
| `int Count` | How many the list holds. |
| `int Version` | Goes up whenever one is added, changed or removed. |

`DecalId.None` (and `default`) names no decal; ids are never reused, so an old id never names a newer decal.

`BuiltinDecals` holds the built-in materials' references (`Crack`, `Patch`, `Pothole`, `OilStain`, `RoadLine`,
`Leaves`) and `All`, the list of them.

## Test scene

The editor's **Debug > New Decal Test** opens a stretch of road with curbs, a sidewalk and a wall, worn by Decal
components (the edge lines, leaves and a wall stain) and by decals placed from code (the center dashes, cracks, patches,
potholes and stains).
