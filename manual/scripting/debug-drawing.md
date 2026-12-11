# Drawing debug shapes

While the game plays, scripts can draw lines, rays, planes, boxes and spheres straight into the **Scene** and **Game**
views: where a ray went, how far an enemy can hear, which way a surface faces. They are for seeing what your code does,
not for the game's look: they are never lit, cast no shadows and are not in reflections.

```csharp
using System.Numerics;
using Mantra.Engine;

// Shows what the object sees ahead: a green ray when the way is clear, red up to what is in the way, with the hit
// surface's direction and a ball marking the hit.
public class LookAhead : Component
{
    public float Range { get; set; } = 10f;

    private static readonly Vector4 Green = new(0.3f, 1f, 0.3f, 1f);
    private static readonly Vector4 Red = new(1f, 0.25f, 0.2f, 1f);
    private static readonly Vector4 Yellow = new(1f, 0.9f, 0.2f, 1f);

    protected override void Update()
    {
        Vector3 eye = Transform.Position;
        Vector3 ahead = Transform.Forward;

        if (Scene.Physics.Raycast(eye, ahead, out RaycastHit hit, Range))
        {
            Debug.DrawLine(eye, hit.Point, Red);
            Debug.DrawRay(hit.Point, hit.Normal * 0.5f, Yellow);
            Debug.DrawSphere(hit.Point, 0.1f, Red);
        }
        else
        {
            Debug.DrawRay(eye, ahead * Range, Green);
        }
    }
}
```

## The calls

| Call | What it draws |
| --- | --- |
| `Debug.DrawLine(start, end)` | A line between two points. |
| `Debug.DrawRay(start, direction)` | A line from `start` to `start + direction`: the direction's length is the line's. |
| `Debug.DrawRay(ray, distance)` | The first `distance` meters of a `Ray`. |
| `Debug.DrawPlane(center, normal, size)` | A rectangle facing `normal`, `size.X` by `size.Y` meters, with a short line along the normal. |
| `Debug.DrawPlane(center, rotation, size)` | The same, turned by a rotation. Unrotated it lies flat and faces up, like a floor (`size.X` along X, `size.Y` along Z). |
| `Debug.DrawCube(center, size)` | A box, `size` meters along X, Y and Z, as its 12 edges. |
| `Debug.DrawCube(center, size, rotation)` | A box turned by a rotation, `size` along its own axes. |
| `Debug.DrawCube(bounds)` | A box around a `Bounds`. |
| `Debug.DrawSphere(center, radius)` | A sphere as three circles, one around each axis. |
| `Debug.ClearDrawings()` | Removes every shape, including those whose duration has not run out. |

Every Draw call also takes these, all optional; name the ones you pass, as in `color: Red, duration: 2f`:

| Parameter | Default | What it does |
| --- | --- | --- |
| `color` | white | Red, green, blue and alpha, each from 0 to 1, as a `Vector4`. An alpha below 1 makes the shape see-through. |
| `duration` | `0` | Seconds of game time the shape stays. `0` is one frame (see below). |
| `depthTest` | `true` | Hides the parts of the shape that are behind the scene's objects. `false` draws it on top of everything. |
| `filled` | `false` | Planes, cubes and spheres only: solid instead of wireframe. Solid shapes are one flat color, a little darker on the sides that face away from above, so their form reads. |

```csharp
using System.Numerics;
using Mantra.Engine;

// Outlines how far this object can hear, a solid marker over it that shows through walls, and the box it patrols.
public class Hearing : Component
{
    public float HearingRange { get; set; } = 6f;
    public Vector3 PatrolCenter { get; set; } = new(0f, 1f, 0f);
    public Vector3 PatrolSize { get; set; } = new(8f, 2f, 8f);

    protected override void Update()
    {
        Debug.DrawSphere(Transform.Position, HearingRange, new Vector4(0f, 1f, 1f, 1f));
        Debug.DrawCube(Transform.Position + new Vector3(0f, 2.2f, 0f), new Vector3(0.3f), Transform.Rotation,
            new Vector4(1f, 0.5f, 0f, 1f), depthTest: false, filled: true);
        Debug.DrawCube(PatrolCenter, PatrolSize, new Vector4(1f, 1f, 1f, 0.5f));
    }
}
```

## How long shapes stay

A shape drawn with no duration is shown for **one frame**: draw it again every frame (in `Update`, say) for as long as
you want to see it. That way a shape follows what it shows, and nothing piles up.

- Drawn in `Update`, `LateUpdate`, `Start` or a coroutine, it goes when the next frame starts.
- Drawn in `FixedUpdate`, it stays until the next fixed step starts. At frame rates above the fixed rate, frames without
  a fixed step still show it, so it does not flicker.
- With a `duration`, it stays that many seconds of game time. That suits one-off events: where a bullet hit, the path a
  jump took.
- While the game is paused, nothing goes: the last frame's shapes stay on show, so you can look around them in the
  Scene view.
- **Stop** removes them all.

```csharp
using System.Numerics;
using Mantra.Engine;

// Leaves a trail of where the object has been: a short line every fixed step, each one gone after 3 seconds.
public class Trail : Component
{
    private Vector3 _last;

    protected override void Start() => _last = Transform.Position;

    protected override void FixedUpdate()
    {
        Vector3 now = Transform.Position;
        Debug.DrawLine(_last, now, new Vector4(1f, 0.8f, 0.2f, 1f), duration: 3f);
        _last = now;
    }
}
```

## Where they show

- **In the editor**, in both the Scene view and the Game view, while the game plays (including while it is paused).
  Lines are 2 pixels wide, wider on a high-DPI display, and drawn after the picture's tonemapping, so their colors are
  exactly the ones you pass, whatever the lighting and exposure.
- **In a development build** (Build panel, **Development** on), in the game's window too.
- **In a release build**, never: every Draw call returns at once and costs next to nothing, so you can leave them in
  your scripts.

They are drawn under the game's own UI (screen canvases), so menus stay on top of them.

Shapes are only taken from the main thread, from code the playing game runs. A call from a background thread or from
`Task.Run` is ignored.

## Performance

Shapes are drawn in batches: all of a frame's shapes cost one upload and at most two draw calls per view, however many
there are. A line is 6 vertices (216 bytes). As a measure, 10,000 rays and 200 spheres a frame (29,000 lines) took
about 4.5 ms of script time to draw and 1 ms to upload in a Debug build of the editor. A few hundred shapes a frame
cost nothing you would notice.

A wire sphere is 96 lines and a box 12. A solid sphere is 528 triangles.

At most about 175,000 lines are kept at once. Past that, new shapes are skipped and the Console says so once: that
usually means a long `duration` on a shape drawn every frame.
