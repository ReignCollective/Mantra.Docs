# Spline Mesh

A **Spline Mesh** lays a mesh along the [Spline](spline.md) on the same object. It can sweep a **cross-section** along
the curve (a road, a curb, a sidewalk, a wall, a ditch, or a shape of your own) or **repeat a mesh** along it and bend
each copy to follow the curve (fence panels, a guardrail, rails). Edit the spline and the mesh follows at once, in the
editor and while playing.

Texture coordinates run in meters: across the shape and along the curve. A texture tiles the same on a 10 m path and a
10 km road, and doesn't stretch where the spline's points are far apart.

## A road with curbs

1. Make a [Spline](spline.md) (Hierarchy right click > **Create Spline**) and draw the road with Edit Spline. Each
   point's **Width** is the road's width there (turn on **Show Widths** to drag it).
2. **Add Component > Environment > Spline Mesh**. The default profile, **Road**, is a strip as wide as the spline with
   a gentle crown and short skirts down at the sides, so no gap shows where the ground dips under its edge.
3. Set **Material** to your asphalt.
4. For curbs, add two more Spline Meshes to the same object with **Profile** set to **Curb**, one with **Side** set to
   **Left** and one **Right**. Each sits at that edge of the road and follows its width.

To shape the ground under the road too, add a [Terrain Flatten](terrain-modifiers.md#a-road-or-a-path) set to
**Spline** on the same object: it flattens the land along the same curve, so the road sits on it.

## Soft edges

A road laid on the ground ends in a hard line where its edge meets the terrain. To blend it into the ground instead:

1. On the road's material, turn on **Fade Edges Into Ground** (under Transparency, for Opaque and Masked materials).
2. On the Spline Mesh, set **Edge Fade** to how many meters the edge fades over: 0.5 to 1 m suits a country road.

The outer **Edge Fade** meters of the road's top fade out toward its edge, and the sides dropping into the ground are
hidden, so the ground under it shows through: the [Terrain Flatten](terrain-modifiers.md#a-road-or-a-path) under the
road, with its paint (gravel, dirt) reaching a little past the road, makes the verge the asphalt fades into. A shape in
the middle of the spline fades on both sides; one at an edge (**Side** Left or Right, such as a sidewalk) fades only on
the side away from the middle.
Steep sides are passed over: the fade starts at the edge of the top, and the steep side below it fades whole.

The fade is a fine dither of pixels that [Temporal anti-aliasing](../scripting/graphics.md#anti-aliasing) smooths
into a soft blend; with other anti-aliasing it shows as a fine stipple close up. The ground showing through is lit as
if the fading part were not there: that part casts no shadow (contact shadows included), and ray-traced reflections
and shadows pass through it. Colliders still see the whole mesh. Without the material option, Edge Fade changes
nothing you can see.

Any mesh can fade like this, not only a Spline Mesh: each corner of a mesh says how far it fades, from 0 to 1. Give
`MeshData.SetTriangles` an `edgeFades` list (one per corner), set `Vertex.EdgeFade`, or give a custom profile's corners
a `Fade` (see [Scripting](#scripting)).

## Banking

Each spline point has a **Roll**, in degrees: how far the spline banks there, turning around the way it runs. Positive
raises its left side. A Spline Mesh tilts its shape by it, blended smoothly from point to point, for a banked bend or a
rail leaning into a curve. Set it with the selected points' **Roll** in the Spline's Properties while editing the
spline.

## Pieces

The mesh is cut into pieces of about **Piece Length** meters (64 by default). Each piece is an object under the Spline
Mesh's object, with a Mesh Renderer drawing it, so:

- pieces out of view aren't drawn, and each piece is culled and lit like any other mesh;
- pieces far away draw cheaper [levels of detail](level-of-detail.md): fewer rings along the curve and fewer corners
  across;
- with **Collider** on, each piece gets a [Mesh Collider](colliders.md) of its exact surface, so players walk on the
  road and bump into the wall.

The pieces are made by the Spline Mesh and are never saved: the Hierarchy shows them in grey, and they are made again
when the scene opens. Clicking one in the Scene view selects the Spline Mesh's object. Don't edit them; change the
Spline Mesh or its spline instead.

Straight, even stretches cost almost nothing: rings are only kept where the curve bends, climbs, banks or changes width.
While you drag a point, only the full detail is made; the levels of detail follow when you let go (see
[Following a spline while it is dragged](spline.md#following-a-spline-while-it-is-dragged)), or, for changes from
Properties or code, when the spline has been still for a moment.

## Repeating a mesh

Set **Mode** to **Repeat** and **Repeat Model** to a model. Its +Z (forward) runs along the spline and its +Y up. Copies
are laid one after another with **Gap** meters between them; with **Stretch** on (the default) they are stretched a
little so whole copies fill each curve exactly, and with it off they keep their length and a gap is left at the end.
Each copy bends to follow the curve, so a long guardrail panel bends around a corner. With no model, a 1 m cube is
repeated.

**Side** and **Offset** place the copies across the spline as for a profile: a fence along the right edge of a road is
**Side: Right**.

## Your own profile

Set **Profile** to **Custom** and list the corners in **Custom Points**, left to right as the spline runs, so the
surface faces up and out:

- **X**: meters across, to the right of the way the spline runs;
- **Y**: meters up from the curve;
- **Z**: 1 where the surface folds sharply (the top edge of a step), 0 where it bends smoothly (a crown).

With **Custom Fit Width** on, the shape is stretched across to each point's Width. **Edge Fade** works on custom
profiles too: their tops start at the first corner in from each end that isn't on a steep side.

## Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Mode` | `SplineMeshMode` | `Profile` | **Profile**: a cross-section swept along the spline. **Repeat**: a mesh repeated along it and bent to follow it. |
| `Profile` | `SplineMeshProfile` | `Road` | The cross-section: **Road** (stretched to the spline's Width), **Curb**, **Sidewalk**, **Wall**, **Ditch** or **Custom**. |
| `CustomPoints` | `List<Vector3>` | two corners, 2 m apart | Custom only: the corners, left to right (X across, Y up, Z 1 for a sharp fold). |
| `CustomFitWidth` | `bool` | `false` | Custom only: stretch the shape across to each point's Width. |
| `Side` | `SplineMeshSide` | `Center` | **Center**: on the middle of the spline. **Left** or **Right**: at that edge (half the Width out). On the left the shape is mirrored, so its +X points away from the middle. |
| `Offset` | `Vector2` | `0, 0` | Moves the shape across (X, away from the middle on the left) and up (Y), in meters. |
| `Caps` | `bool` | `false` | Profile only: close off both ends (a wall's ends). |
| `EdgeFade` | `float` | `0` | Profile only: meters over which the top's outer sides fade into the ground, with a material that has **Fade Edges Into Ground** on (see [Soft edges](#soft-edges)). 0: no fade. |
| `RepeatModel` | model | none | Repeat only: the model repeated, its +Z along the spline. Empty: a 1 m cube. |
| `RepeatModelMesh` | `int` | `0` | Repeat only: which of the model's meshes. |
| `Gap` | `float` | `0` | Repeat only: meters between copies. |
| `Stretch` | `bool` | `true` | Repeat only: stretch the copies so whole ones fill the curve exactly. |
| `Material` | material | none | What the pieces draw with. |
| `TextureScale` | `Vector2` | `1, 1` | Profile only: texture coordinates per meter, across (X) and along (Y). 0.25 tiles a texture once every 4 m. |
| `Spacing` | `float` | `1` | Profile only: how often the spline is measured, in meters. Smaller follows tight bends and height lines more closely. |
| `PieceLength` | `float` | `64` | About how long each piece is, in meters. |
| `Collider` | `bool` | `false` | Give each piece a Mesh Collider. |
| `CastShadows` | `bool` | `true` | Whether the pieces cast shadows. |

The built-in profiles, in meters:

| Profile | Shape |
| --- | --- |
| Road | 7 m wide (stretched to the spline's Width), 8 cm higher in the middle, with 30 cm skirts down at the sides. |
| Curb | 20 cm wide and 15 cm high, its face at the edge looking toward the road, reaching 10 cm into the ground. |
| Sidewalk | 2 m wide and 15 cm up, starting at the edge (put it after a curb with Offset X 0.2). |
| Wall | 50 cm thick and 2 m high, centered, reaching 50 cm into the ground. |
| Ditch | A V 3 m wide and 60 cm deep, centered. |

## Scripting

A road tool can make everything from code: the profile, the heights the road follows, and what it repeats. None of
these are saved, so set them again when the scene loads (in `Start`, or in the editor when the plugin's objects are
built).

```csharp
using System.Numerics;
using Mantra.Engine;

// A gravel track that follows a smoothed height line instead of the spline's own heights, with a shallow gutter on
// each side. Put it on an object with a Spline.
public class GravelTrack : Component
{
    public float GutterDepth { get; set; } = 0.15f;

    protected override void Start()
    {
        SplineMesh track = GameObject.GetComponent<SplineMesh>() ?? GameObject.AddComponent<SplineMesh>();
        track.CustomProfile = new SplineProfile(
        [
            new SplineProfilePoint(new Vector2(-3.5f, 0f)),
            new SplineProfilePoint(new Vector2(-3f, -GutterDepth)),
            new SplineProfilePoint(new Vector2(-2.5f, 0.02f), Hard: true),
            new SplineProfilePoint(new Vector2(2.5f, 0.02f), Hard: true),
            new SplineProfilePoint(new Vector2(3f, -GutterDepth)),
            new SplineProfilePoint(new Vector2(3.5f, 0f)),
        ], fitWidth: 7f);   // drawn for a 7 m spline, stretched to each point's Width

        // The height of the track's middle, in world meters, at a distance along a curve (NaN: the spline's own).
        track.HeightAlong = (curve, distance) => 20f + 0.02f * distance;
    }
}
```

When what `HeightAlong` returns changes, or the shape of a `RepeatMesh`, call `MarkChanged()`: the mesh is made again
at the next frame. `Rebuild()` makes it now, for code that reads the pieces in the same frame.

To get the mesh without the component, `MeshData.Sweep` sweeps a profile through samples of a spline. Samples are in
world space, so draw the mesh from an object at the origin with no rotation or scale:

<!-- fragment -->
```csharp
var samples = new List<SplineSample>();
spline.GetSamples(0, samples, spacing: 1f);
MeshData curb = MeshData.Sweep(samples, SplineProfile.Curb, SplineMeshSide.Right);
curbObject.AddComponent<MeshRenderer>().Mesh = curb.Handle;
```

### SplineMesh

| Member | Description |
| --- | --- |
| `CustomProfile` | A `SplineProfile` from code, used instead of `Profile`. Not saved. |
| `RepeatMesh` | A `MeshData` from code to repeat, used instead of `RepeatModel`. Not saved. |
| `HeightAlong` | `(curve, distance) => height`: the world height of the shape's middle line at a distance along a curve, or NaN to keep the spline's own. Not saved. |
| `CurrentProfile` | The profile swept now. |
| `Pieces` | The objects holding the pieces, as last made. |
| `Spline` | The spline it follows (the one on the same object). |
| `MarkChanged()` | Says something it is made from changed: made again at the next frame. |
| `Rebuild()` | Makes the pieces now, in full. |

### SplineProfile

| Member | Description |
| --- | --- |
| `SplineProfile(points, fitWidth)` | A profile through two or more `SplineProfilePoint`s, left to right. `fitWidth` above 0: the profile is drawn for a spline that wide and stretched to each point's Width. |
| `Road`, `Curb`, `Sidewalk`, `Wall`, `Ditch` | The built-in profiles. |
| `Points`, `FitWidth`, `MinX`, `MaxX`, `Width` | The corners, the width it is drawn for (0: keeps its size), and its extent across. |
| `Simplified(tolerance)` | The profile with the corners left out that move its outline by less than `tolerance` meters (sharp folds stay). |

A `SplineProfilePoint` is a `Position` (X across, Y up, in meters), `Hard` (true: the surface folds sharply there) and
`Fade` (0 to 1: how far the surface fades into the ground there, for materials with **Fade Edges Into Ground**).
Corners that fade, and their neighbors, stay in `Simplified` profiles.

### MeshData.Sweep

`MeshData.Sweep(path, profile, side, offset, textureScale, caps, name, edgeFade)` returns a new mesh: `profile` swept
through the `SplineSample`s of `path`, banked by their Roll, placed by `side` and `offset`, with texture coordinates in
meters times `textureScale`, both ends closed when `caps` is true, and its outer sides fading over `edgeFade` meters.
Dispose it when you no longer need it.
