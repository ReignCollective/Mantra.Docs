# Motion Path

Moves another object (the `Target`) smoothly along a path through points in the scene: a camera fly-through, a moving platform, a patrol, a train on a track.

The path's **nodes are the children of the Motion Path's object**, in their order in the Hierarchy. So a node is
moved, rotated, added, removed and reordered like any other object, and the Scene view draws the curve through them.
Inactive children are skipped. A node can carry a [Path Node](#path-node) component for settings of its own.

The curve passes through every node (a centripetal Catmull-Rom spline, which never loops or overshoots between nodes
that are close together) and is travelled in `Duration` seconds. By default the speed is even all the way, however
unevenly the nodes are spaced. To linger over one stretch and hurry through another, give nodes a
[Path Node](#path-node) with a `Speed`: a multiple of the even speed (0.25 is a quarter as fast, 4 is four times as
fast), blended smoothly from node to node. The whole path still takes `Duration`, so slowing one stretch makes the rest
go faster; `BaseSpeed` tells you the meters per second at a Speed of 1.

The Profiler's benchmarks play a path from start to end with the scene's main camera as the target, which makes a
repeatable camera fly-through for measuring performance: **File > Run Benchmark** in the Profiler panel, or from a
terminal:

    Mantra.Editor --benchmark "Walkthrough" --profile-out runs/before

Every benchmark runs under the same conditions, so two runs can be compared:

- The Game view comes to the front and renders at **1920 x 1080**, whatever the panel's size (a smaller panel shows
  it shrunk). From a terminal, `--profile-size` picks another size, such as `640x360` on a slow machine.
- **Vsync and every frame rate cap are off** (the game's Target FPS and the editor's frame limit), so frame times
  measure the work, not the display's refresh.
- The graphics settings are the project's (**Settings > Graphics**). They are saved with the capture and listed in
  its report, and comparing two runs with different settings says so (see
  [Same size, same settings](../tools/test-scenes.md#same-size-same-settings)). To measure another setting for one
  run without changing the project, use `--profile-graphics`.

- **The game's scripts are built first.** If they are still compiling (right after the editor opens, or after you
  changed a script), the benchmark waits for the build before it enters Play, and the Profiler panel says
  "waiting for the scripts to compile". A run that played without them would measure less work than the game does:
  objects your scripts move would stand still. If the scripts have compile errors, the benchmark fails with that
  reason (from a terminal, the editor exits with code 2) instead of measuring the game without them.

- **Ray-traced glass and water are ready first.** While the graphics driver still compiles their shaders (see
  [Glass and water](reflections.md#glass-and-water)), they draw without traced reflections, which costs less, so the
  warm-up goes on until that is done.

- **Multiplayer scenes play on their own.** In a scene that uses [networking](../scripting/networking.md), a benchmark
  starts no server and joins no players, whatever **Play As** is set to: a joining player would take the camera, and no
  two sessions are the same.
- **The camera stays on the path**, even when a script moves it too (a player's script that puts the camera at its own
  eyes, for example). The Console warns when that happens, and when the game shows another camera than the path's.

The status bar shows how far the benchmark is, and says when it finishes or fails (the Console has the reason).

When the benchmark ends, the Game view's size and vsync go back to what they were.

Every frame of a benchmark moves the game on by exactly 1/60 s, so a path with a `Duration` of 400 records 24,000
frames on any machine. `--benchmark-duration <seconds>` plays the path in that many seconds for one run, without
changing the scene: on a slow machine, `--benchmark-duration 20` sweeps the same route in 1,200 frames. The camera
then moves faster than usual, so things that are redrawn as the camera moves (the sun's shadow cascades) are redrawn
more often than at the path's own pace. Compare runs made at the same duration.

A benchmark path usually wants both: slow over the places that test something (a water surface's reflection, a dark
room for eye adaptation, a room full of particles) and fast along the corridors between them. Set a low `Speed` on the
nodes of those places and a high one on the rest, then set `Duration` to the run time you want.

## Making a path in the editor

1. In the Hierarchy, right click > **Create Motion Path**. You get a path object with three nodes, already targeting
   the game's camera.
2. Change the **Target** slot if something else should move (a platform, a guard...).
3. Move and rotate the nodes. With the path (or one of its nodes) selected, the Scene view shows **Add Node** and
   **Remove Node** buttons. When the target is a camera, **Add Node** puts the new node where the Scene view's camera
   is, after the selected node: fly the view to frame each shot, then press it.
4. Press Play: the target follows the path.

## Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Target` | `GameObject?` | none | The object the path moves: its position, and its rotation unless `Orientation` is `Keep`. None: the path moves nothing. A node of the path itself cannot be the target. |
| `Duration` | `float` | `10` | Seconds from the first node to the last (back to the first, when `Closed`). At least 0.01. |
| `Wrap` | `PathWrap` | `Once` | At the end: `Once` stops at the last node, `Loop` starts again from the first, `PingPong` goes back and forth. |
| `Closed` | `bool` | `false` | Joins the last node back to the first, so the path is a loop with no seam (needs at least 3 nodes). |
| `Orientation` | `PathOrientation` | `NodeRotation` | Which way the target faces: `NodeRotation` turns smoothly from each node's rotation to the next (aim each node, for a camera); `AlongPath` faces the way it is going (a platform, a patrol); `Keep` leaves its rotation alone. |
| `PlayOnStart` | `bool` | `true` | Starts moving the target when the game starts. Off: call `Play()`. |

### At run time (not saved)

| Property | Type | Description |
| --- | --- | --- |
| `Time` | `float` | Seconds into the path, 0 to `Duration`. |
| `Progress` | `float` | How far along the target is, 0 to 1. |
| `IsPlaying` | `bool` | Moving now. |
| `IsFinished` | `bool` | True once a `Once` path has reached its end (until it is played again). |
| `NodeCount` | `int` | The number of nodes (active children). |
| `Length` | `float` | The path's length in meters (0 with fewer than two nodes). |
| `BaseSpeed` | `float` | Meters per second where a node's `Speed` is 1 (the even speed when no node sets one). 0 with fewer than two nodes. |

## Methods and events

| Member | Description |
| --- | --- |
| `Play(float fromSeconds = 0)` | Starts (or restarts) from `fromSeconds`, and puts the target there at once. |
| `Stop()` | Stops where it is. |
| `Advance(float seconds)` | Moves the time on by `seconds` (wrapping as `Wrap` says) and puts the target there. `Update` calls it with the frame's delta time while playing; call it yourself to drive a stopped path at your own pace. |
| `Evaluate(float seconds)` | Where the path is at that time, as a `PathPose` (`Position`, `Rotation`, `FieldOfView`), without moving anything. `null` with no nodes. |
| `GetNodes(List<Transform> into)` | Fills the list with the nodes, in order. |
| `GetCurve(List<Vector3> into, int perSegment = 16)` | Points along the curve, for drawing it. |
| `GetCurve(List<Vector3> into, List<float>? speeds, int perSegment = 16)` | The same, and the `Speed` multiple at each point. |
| `event Action<MotionPath> Finished` | Raised when a `Once` path reaches its end. |

`PathPose.FieldOfView` is `NaN` when no node sets a field of view.

## Path Node

An optional component on a node (a child of the path object).

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `FieldOfView` | `float` | `0` | The target camera's field of view, in degrees, at this node; blended between nodes. 0 leaves it as it is. Nodes without one blend between the nearest nodes that have one. |
| `Speed` | `float` | `1` | How fast the target goes at this node, as a multiple of the path's even speed, from 0.05 to 20 (`PathNode.MinSpeed`, `PathNode.MaxSpeed`); blended smoothly to the next node's. Nodes without a Path Node count as 1. The path still takes `Duration` in all. |

When some nodes have a `Speed` other than 1, the Scene view tints the curve: orange where it is slower (fully orange
at a quarter speed), violet where it is faster (fully violet at four times).

## Examples

### Building a path from code

```csharp
using System.Numerics;
using Mantra.Engine;

// Builds a closed, looping patrol route around a square for a target, and starts it.
public class PatrolRoute : Component
{
    public GameObject? Guard { get; set; }
    public float Size { get; set; } = 8f;
    public float SecondsPerLap { get; set; } = 20f;

    protected override void Start()
    {
        GameObject pathObject = Scene.CreateGameObject("Patrol Path");
        pathObject.Transform.Position = Transform.Position;

        // Four corners as children: the nodes, in order.
        Vector3[] corners = [new(-1, 0, -1), new(1, 0, -1), new(1, 0, 1), new(-1, 0, 1)];
        foreach (Vector3 corner in corners)
        {
            GameObject node = Scene.CreateGameObject("Node", pathObject.Transform);
            node.Transform.LocalPosition = corner * (Size / 2f);
        }

        MotionPath path = pathObject.AddComponent<MotionPath>();
        path.Target = Guard;
        path.Closed = true;
        path.Wrap = PathWrap.Loop;
        path.Orientation = PathOrientation.AlongPath;   // face where it walks
        path.Duration = SecondsPerLap;
        // PlayOnStart is on: the path starts before its first update.
    }
}
```

### Reacting to the end of a path

```csharp
using Mantra.Engine;

// Plays a camera fly-through once at the start, then switches to the gameplay camera.
// Put it on the path object (a Motion Path with Play On Start on and Wrap set to Once).
public class IntroFlyThrough : Component
{
    public Camera? IntroCamera { get; set; }
    public Camera? GameplayCamera { get; set; }

    private MotionPath? _path;

    protected override void OnEnable()
    {
        _path = GameObject.GetComponent<MotionPath>();
        if (_path is not null)
            _path.Finished += OnFinished;

        if (IntroCamera is not null) IntroCamera.Enabled = true;
        if (GameplayCamera is not null) GameplayCamera.Enabled = false;
    }

    protected override void OnDisable()
    {
        if (_path is not null)
            _path.Finished -= OnFinished;   // unsubscribe what OnEnable subscribed
    }

    protected override void Update()
    {
        // Let the player skip it.
        if (_path is { IsPlaying: true } && Input.Action("Cancel").WasPressedThisFrame)
        {
            _path.Stop();
            OnFinished(_path);
        }
    }

    private void OnFinished(MotionPath path)
    {
        if (IntroCamera is not null) IntroCamera.Enabled = false;
        if (GameplayCamera is not null) GameplayCamera.Enabled = true;
    }
}
```

### Scrubbing a path yourself

A path does not have to run on its own clock. Turn **Play On Start** off and drive it with `Advance`, or read it with
`Evaluate` and move things yourself:

```csharp
using Mantra.Engine;

// A rail shooter: the Move action's up/down speeds the ride up or slows it down, and it can go backwards.
// Put it on the path object, with Play On Start off.
public class RailRide : Component
{
    public float NormalSpeed { get; set; } = 1f;     // path seconds per real second
    public float MaxSpeed { get; set; } = 3f;

    private MotionPath? _path;

    protected override void Awake() => _path = GameObject.GetComponent<MotionPath>();

    protected override void Update()
    {
        if (_path is null)
            return;

        float throttle = Input.Action("Move").ReadVec2().Y;          // -1 to 1
        float speed = NormalSpeed + throttle * (MaxSpeed - NormalSpeed);
        _path.Advance(speed * Time.DeltaTime);                       // negative goes back
    }
}
```

```csharp
using System.Numerics;
using Mantra.Engine;

// Places a row of posts evenly along a path, like a fence or lamps along a road.
// Put it on the path object, and pick a material for the posts.
public class PlaceAlongPath : Component
{
    public int Count { get; set; } = 10;
    [Asset(".mat")] public string Material { get; set; } = "";

    protected override void Start()
    {
        if (GameObject.GetComponent<MotionPath>() is not { } path)
            return;

        for (int i = 0; i < Count; i++)
        {
            // Even spacing along the length: with no node Speed set, the path is travelled at an even speed.
            float seconds = path.Duration * i / Math.Max(1, Count - 1);
            if (path.Evaluate(seconds) is not { } pose)
                return;

            GameObject post = Scene.CreateGameObject($"Post {i + 1}");
            post.Transform.Position = pose.Position;
            post.Transform.LocalScale = new Vector3(0.2f, 1.5f, 0.2f);
            MeshRenderer renderer = post.AddComponent<MeshRenderer>();
            renderer.Mesh = BuiltinMeshes.Cube;
            renderer.Material = Material;
        }
    }
}
```

`Evaluate` with `NodeRotation` gives the blended node rotations; with `AlongPath`, the direction of travel.

### A camera path with zoom

Give some nodes a **Path Node** with a field of view: the camera zooms between them, and nodes without one blend
between their neighbors.

```csharp
using System.Numerics;
using Mantra.Engine;

// Builds a three-node camera path that starts wide, zooms in on the middle node, and ends wide again.
public class ZoomPath : Component
{
    public Camera? Camera { get; set; }

    protected override void Start()
    {
        MotionPath path = GameObject.AddComponent<MotionPath>();
        path.PlayOnStart = false;
        path.Target = Camera?.GameObject;
        path.Duration = 6f;

        float[] fovs = [70f, 25f, 70f];
        for (int i = 0; i < fovs.Length; i++)
        {
            GameObject node = Scene.CreateGameObject($"Shot {i + 1}", Transform);
            node.Transform.LocalPosition = new Vector3((i - 1) * 4f, 2f, -6f);
            node.AddComponent<PathNode>().FieldOfView = fovs[i];
        }

        path.Play();
    }
}
```

The nodes keep their default rotation here, so the camera looks along +Z all the way; rotate the nodes to aim it.

### Slow over the good bits

Node speeds make one path linger where it matters and hurry elsewhere, in the same total time:

```csharp
using System.Collections.Generic;
using Mantra.Engine;

// Slows a path down to a quarter speed over the nodes named in Linger, and runs four times as fast everywhere else.
// Put it on the path object.
public class LingerAtShowcases : Component
{
    public string Linger { get; set; } = "Node 3,Node 4";

    protected override void Awake()
    {
        if (GameObject.GetComponent<MotionPath>() is not { } path)
            return;

        var slow = new HashSet<string>(Linger.Split(','));
        var nodes = new List<Transform>();
        path.GetNodes(nodes);
        foreach (Transform node in nodes)
        {
            PathNode settings = node.GameObject.GetComponent<PathNode>() ?? node.GameObject.AddComponent<PathNode>();
            settings.Speed = slow.Contains(node.GameObject.Name) ? 0.25f : 4f;
        }

        Debug.Log($"Slow stretches move at {path.BaseSpeed * 0.25f:0.0} m/s, the rest at {path.BaseSpeed * 4f:0.0} m/s");
    }
}
```
