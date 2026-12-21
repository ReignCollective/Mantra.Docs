# Spline

Smooth curves through points placed in the scene, for anything that needs a line through the world: a river, a road,
a fence, a rail. Other components read a Spline to build along it (a [Water](water.md#water-of-any-shape) set to **Outline** fills its
closed curves, a [Spline Mesh](spline-mesh.md) lays a road or a fence along it); on its own it draws its
curves in the Scene view and answers questions from scripts, such as "where is the curve 40 m along?" or "which point
of the curve is nearest to the player?".

A Spline holds **one or more curves**. Each curve passes through its points in order (a centripetal Catmull-Rom curve,
which never loops or overshoots between points that are close together), turns sharply at points marked **Corner**,
and can be **closed** into a loop. A river and its side streams can be curves of one Spline.

Each point also carries a **Width**, a **Depth**, a **Speed** and a **Roll**, blended smoothly from point to point along
the curve. What they mean is up to whatever uses the spline: a river reads Width, Depth and Speed (how wide and deep it
is there, and how fast it flows against its own speed), a [Spline Mesh](spline-mesh.md#banking) reads Width and Roll
(how wide the road is, and how far it banks). They are kept either way.

The points are stored inside the component, in the object's own space, so one Spline can hold thousands of them (up to
100,000). Moving, turning or scaling the object moves the whole spline; widths and depths grow with the larger of its
X and Z scale.

> [!NOTE]
> [Motion Path](motion-path.md) is a different tool: it moves an object along a path whose nodes are child objects.
> Use a Spline when the curve itself is what matters, or when it has too many points to be objects.

## Making a spline

In the Hierarchy, right click > **Create Spline** (or **New > Create Spline**). You get an object with one curve of
three points, 12 m long, with a gentle bend. A Spline can also be added to any object with **Add Component >
Environment > Spline**.

## Editing a spline in the Scene view

Select the spline's object and press **Edit Spline** at the top left of the Scene view (or press **P**, or **Edit
Spline** in its Properties). The curve's points show as dots, and the transform handle moves the selected points
instead of the object. Press **Edit Spline** again, **P** or **Escape** to go back to moving the object; selecting
another object leaves it too.

| To | Do |
| --- | --- |
| Select a point | Click its dot. **Shift**+click adds or removes points from the selection. |
| Select several points | Drag a box over them, starting on empty ground. |
| Move points | Drag a selected dot, or the move handle at the middle of the selection. Hold **Ctrl** while dragging a dot to put it on the ground under the pointer. |
| Add a point | **Ctrl**+click on the ground. The point goes after the selected point (before it, when the first point of a curve is selected) or at the end of the curve you edited last, and takes its neighbour's width, depth and speed. |
| Insert a point into a curve | **Ctrl**+click on the curve itself. The new point goes there, with the width, depth and speed of the points either side. |
| Draw a curve | **Shift**+drag on the ground. Your line becomes a new curve, thinned to the fewest points that keep its shape. Start the drag on the first or last point of a curve to extend that curve instead. |
| Change a width | Turn on **Show Widths**, then drag one of the small dots either side of a point. |
| Join another spline | Turn on **Snap** (beside Edit Spline, or press **N**), then drag a point's dot over another spline: it snaps onto that spline's nearest point within a few pixels of the pointer, else onto its curve, and takes its height there. A green frame shows where. The edited spline's other curves count too. Hold **Alt** while dragging to do the opposite of the Snap button for that moment. |
| Lock points' heights | Select them and press **L** (again to unlock). A locked point shows a frame around its dot, and tools that place the points for you keep its height (a River's Fit to Terrain). |
| Delete points | Select them and press **Delete** (or **Delete Points** in Properties). A curve left with no points is removed. |
| Cancel a drag | Press **Escape** before letting go. |

Points are placed on whatever is under the pointer: terrain, a floor, any mesh. Where there is nothing, they go on the
level at height 0. Every edit is one step of **Edit > Undo**.

You can't edit a spline while the game is playing.

## Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ShowWidths` | `bool` | `false` | Shows each point's Width in the Scene view as lines either side of the curve, with dots to drag it. Off: only the curve and its points. |

Under the properties, the Spline's section says how many curves and points it has and how long they are. While you
edit it, it also shows:

- the **selected points**' Position, Width, Depth, Speed, Roll (degrees of banking, positive raises the left side),
  Corner and Locked (keep the height when a river is fitted to the terrain), to type exact values (when several points are
  selected, a value that differs between them is shown blank, and typing one sets it on all of them);
- **Close Curve** / **Open Curve** (a closed curve needs at least 3 points), **Reverse** (turns the curve the other way,
  which for a river is the way it flows), **New Curve** (the next Ctrl+click starts a new curve) and **Delete
  Points**.

## Scripting

Every answer is in world space and meters. Curves are numbered from 0; points are numbered within their curve.

```csharp
using System.Numerics;
using Mantra.Engine;

// Lines a curve of the spline with posts, and keeps a light on the place of the curve nearest the player.
// Put it on the spline's object.
public class RiverBank : Component
{
    public GameObject? Post { get; set; }
    public GameObject? Player { get; set; }
    public GameObject? Marker { get; set; }
    public float PostSpacing { get; set; } = 3f;

    private Spline? _spline;

    protected override void Start()
    {
        _spline = GameObject.GetComponent<Spline>();
        if (_spline is null || _spline.CurveCount == 0 || Post is null)
            return;

        // A post every few meters along the first curve, at the edge of its width.
        var places = new List<SplineSample>();
        _spline.GetSamples(0, places, PostSpacing);
        foreach (SplineSample place in places)
        {
            Vector3 side = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, place.Direction));
            GameObject post = Scene.Instantiate(Post);
            post.Transform.Position = place.Position + side * (place.Width / 2f);
        }

        // Where is the curve 40 m along, and how wide is it there?
        SplineSample here = _spline.Evaluate(0, 40f);
        Debug.Log($"40 m along: {here.Position}, {here.Width} m wide");
    }

    protected override void Update()
    {
        if (_spline is null || Player is null || Marker is null)
            return;
        SplineSample nearest = _spline.FindNearest(Player.Transform.Position, out int curve);
        if (curve >= 0)
            Marker.Transform.Position = nearest.Position;
    }
}
```

Building a spline from a script (a level generator laying out rivers, say) replaces a curve's points in one call:

<!-- fragment -->
```csharp
Spline river = Scene.CreateGameObject("River").AddComponent<Spline>();
river.SetPoints(0, new[]
{
    new SplinePoint(new Vector3(0, 40, 0), Width: 6, Depth: 1.5f),
    new SplinePoint(new Vector3(80, 32, 30), Width: 9, Depth: 2f),
    new SplinePoint(new Vector3(150, 25, 20), Width: 14, Depth: 3f, Speed: 0.6f),
});
int stream = river.AddCurve(new[]
{
    new SplinePoint(new Vector3(60, 45, -50), Width: 3),
    new SplinePoint(new Vector3(80, 32, 30), Width: 3),
});
```

### SplinePoint

| Field | Type | Default | Description |
| --- | --- | --- | --- |
| `Position` | `Vector3` | | Where the point is, in the spline object's own space. |
| `Width` | `float` | `4` | A width at this point, in meters. |
| `Depth` | `float` | `1` | A depth at this point, in meters. |
| `Speed` | `float` | `1` | A speed multiple at this point. |
| `Corner` | `bool` | `false` | True: the curve turns sharply here. False: it passes through smoothly. |
| `Locked` | `bool` | `false` | True: tools that place the points keep this one's height (a River's Fit to Terrain). |
| `Roll` | `float` | `0` | How far the spline banks here, in degrees, turning around the way it runs. Positive raises its left side. Between -180 and 180. |

### SplineSample

A place on a curve, in world space: `Position`, `Direction` (unit length, toward the curve's last point), `Distance`
(meters from the curve's first point), and `Width`, `Depth`, `Speed` and `Roll` blended to there (Width and Depth times
the object's scale).

### Methods and properties

| Member | Description |
| --- | --- |
| `CurveCount`, `TotalPointCount` | How many curves, and how many points in all of them. |
| `GetPointCount(curve)`, `IsClosed(curve)` | One curve's number of points, and whether it is a loop. |
| `GetPoint(curve, index)`, `GetPoints(curve, list)` | Read points (in the object's own space). |
| `GetWorldPosition(curve, index)` | A point's position in the world. |
| `SetPoint(curve, index, point)`, `SetPoints(curve, points)` | Change one point, or replace a whole curve's points. |
| `InsertPoint(curve, index, point)`, `AddPoint(curve, point)`, `RemovePoint(curve, index)` | Add or remove single points. Removing a curve's last point removes the curve. |
| `AddCurve(points, closed)`, `RemoveCurve(curve)`, `Clear()` | Add a curve (returns its number), remove one, or remove them all. |
| `SetClosed(curve, closed)`, `Reverse(curve)` | Close or open a curve; turn it the other way. |
| `GetLength(curve)`, `GetPointDistance(curve, index)` | A curve's length, and how far along it a point is. |
| `Evaluate(curve, distance)` | The place that many meters along a curve (clamped to its ends; a closed curve wraps around). |
| `FindNearest(position, out curve)` | The place on any curve nearest a world position, and which curve. |
| `GetSamples(curve, list, spacing)` | Places evenly along a curve, about `spacing` meters apart, both ends included. |
| `Version`, `Changed` | `Version` goes up whenever the curves change (a script, the editor, an undo, the object moving). `Changed` is raised after a script or the editor changes the points. |
| `EditStarted`, `EditEnded`, `IsBeingEdited` | An edit made of many changes begins and ends: see below. |
| `BeginEdit()`, `EndEdit()` | Announce such an edit from your own tool (calls nest; only the outermost pair raises the events). |
| `Spline.Snap(scene, position, radius, except)` | The nearest point of any spline in the scene within `radius` meters, else the nearest place on a curve within it, as a `SplineSnap` (or null). Also takes a list of splines instead of a scene. |

### Following a spline while it is dragged

`Changed` comes with every change, which during a drag in the Scene view is every frame. Something slow to follow a
spline, such as a road that reshapes the ground or rebuilds a long mesh, can do a cheap pass while the spline is being
dragged and the full one when the drag ends. Edit Spline raises `EditStarted` as a drag of points, widths or the move
handle begins (and around drawing a curve, adding, deleting or locking points), and `EditEnded` after its last change,
also when the drag was cancelled with Escape. A [Spline Mesh](spline-mesh.md) works this way.

```csharp
using Mantra.Engine;

// Follows its spline cheaply while it is dragged, and in full once the drag is over.
public class RoadBuilder : Component
{
    private Spline? _spline;

    protected override void Start()
    {
        _spline = GameObject.GetComponent<Spline>();
        if (_spline is null)
            return;
        _spline.Changed += spline => Build(quick: spline.IsBeingEdited);
        _spline.EditEnded += _ => Build(quick: false);
    }

    private void Build(bool quick)
    {
        Debug.Log(quick ? "Quick pass while dragging" : "Full pass");
    }
}
```

Code that moves points itself, a frame at a time, can raise the same events with `BeginEdit()` and `EndEdit()`.

### Snapping from code

`Spline.Snap` finds where a position would join the splines of a scene: a driveway's end meeting a road, say. The
result names the spline, the curve, the point (-1 when the place is on the curve between points), the distance along
the curve and the world position.

<!-- fragment -->
```csharp
Vector3 end = driveway.GetWorldPosition(0, 0);
if (Spline.Snap(Scene, end, radius: 5f, except: driveway) is { } join)
{
    Vector3 local = driveway.Transform.InverseTransformPoint(join.Position);
    driveway.SetPoint(0, 0, driveway.GetPoint(0, 0) with { Position = local, Locked = true });
}
```

A point with values out of range is corrected when it is set: widths and depths are kept between 0 and 100,000 m,
speeds between 0 and 100, and a value that is not a number becomes its default (a position becomes 0, 0, 0).
