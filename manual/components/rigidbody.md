# Rigidbody

Makes a GameObject a physics body: it falls, collides and responds to forces (**Dynamic**), or is moved by code and
pushes other bodies out of its way (**Kinematic**).

A Rigidbody's shape is made of the [colliders](colliders.md) on its GameObject and on its children that have no
Rigidbody of their own. A Rigidbody with no collider still falls, but hits nothing.

Physics runs at the fixed step (60 times a second by default): add forces in `FixedUpdate`. Each frame, the
Transform shows the body's pose, blended between the last two steps unless `Interpolation` is `None`. The runtime
values (velocities, sleeping, the simulation pose) only mean something while the game plays.

## Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Type` | `RigidbodyType` | `Dynamic` | `Dynamic`: moved by gravity, forces and collisions. `Kinematic`: moved only by code (its Transform or `MovePosition`), pushes dynamic bodies, is not pushed back. |
| `Mass` | `float` | `1` | In kilograms. |
| `LinearDamping` | `float` | `0.05` | How quickly it loses speed by itself (air resistance), per second. |
| `AngularDamping` | `float` | `0.05` | How quickly it stops spinning by itself, per second. |
| `GravityScale` | `float` | `1` | How strongly gravity pulls it: 1 normally, 0 for none, negative to float up. |
| `Interpolation` | `RigidbodyInterpolation` | `Interpolate` | `Interpolate`: the Transform blends between the last two steps, smooth at any frame rate, up to one step behind. `None`: it jumps to each step's pose. |
| `CollisionDetection` | `CollisionDetection` | `Discrete` | `Discrete`: checked at each step's pose (cheap; a fast, thin object can pass through another). `Continuous`: swept along its motion, so fast objects do not tunnel. |
| `CanSleep` | `bool` | `true` | Lets the body sleep (cost nothing) once it comes to rest. Anything touching it wakes it. *Advanced.* |
| `FreezePositionX/Y/Z` | `bool` | `false` | Stops it moving along that axis (for example Z, to keep a 2D game in its plane). Dynamic bodies only. *Advanced.* |
| `FreezeRotationX/Y/Z` | `bool` | `false` | Stops it turning around that axis (for example X and Z, so a body stays upright). Dynamic bodies only. *Advanced.* |

### At run time (not saved)

| Property | Type | Description |
| --- | --- | --- |
| `LinearVelocity` | `Vector3` | Meters per second, in world space. Settable. |
| `AngularVelocity` | `Vector3` | Radians per second around each world axis. Settable. |
| `Position` | `Vector3` | The body's position after the latest physics step (the Transform may show a blend of the last two). |
| `Rotation` | `Quaternion` | The body's rotation after the latest physics step. |
| `IsSleeping` | `bool` | True while it is at rest and not simulated. |

Velocities set before the body exists (in `Awake`, or right after `AddComponent`) are applied when it is created.

## Methods

| Method | Description |
| --- | --- |
| `AddForce(Vector3 force, ForceMode mode = ForceMode.Force)` | Pushes the body through its center of mass. |
| `AddForceAtPosition(Vector3 force, Vector3 position, ForceMode mode = ForceMode.Force)` | Pushes at a world point: it also spins the body, unless the point is its center of mass. |
| `AddTorque(Vector3 torque, ForceMode mode = ForceMode.Force)` | Twists the body around a world axis. |
| `MovePosition(Vector3 position)` | Kinematic: moves it there over the next step, pushing what is in the way. Dynamic: teleports it. |
| `MoveRotation(Quaternion rotation)` | Kinematic: turns it over the next step. Dynamic: turns it at once. |
| `WakeUp()` | Wakes a sleeping body. |
| `Sleep()` | Puts the body to sleep until something touches it. |

### ForceMode

| Mode | The value is | Depends on mass? |
| --- | --- | --- |
| `Force` | A force in newtons (torque in newton meters), applied over the next step. Use every step for continuous pushes. | Yes |
| `Acceleration` | An acceleration in m/s² (rad/s² for torque) over the next step. | No |
| `Impulse` | An instant kick in newton seconds. Use once, for a hit or a jump. | Yes |
| `VelocityChange` | An instant change of velocity in m/s (rad/s). | No |

## Notes

- **Setting the Transform teleports the body.** For a dynamic body that is a jump, not a move: other bodies do not get
  pushed along the way. Move kinematic bodies with `MovePosition`/`MoveRotation` (or by setting the Transform every
  step, which works the same for a kinematic body), and dynamic ones with velocities and forces.
- Changing `Type`, `Mass` or another setting while playing rebuilds the body before the next step.
- A collider's [physics material](colliders.md#physics-materials) sets friction and bounciness.
- Collisions are reported to scripts through `OnCollisionEnter` and friends. See
  [Collisions, triggers and raycasts](../scripting/physics.md).
- A body's scripts also hear about collisions on the colliders of its children.
- When a body falls asleep, its contacts end: `OnCollisionExit` runs, and `OnCollisionEnter` runs again when it
  wakes. Turn off `CanSleep` for a body whose scripts track what it touches.

## Examples

### Rolling a ball with forces

```csharp
using System.Numerics;
using Mantra.Engine;

// Rolls a ball with the Move action, relative to the camera's view, and jumps with Jump when it is on the ground.
// Put it on a sphere with a Sphere Collider and a Rigidbody. Pick the camera in the inspector.
public class BallController : Component
{
    public Transform? CameraTransform { get; set; }
    public float Torque { get; set; } = 8f;           // rad/s² of spin
    public float JumpSpeed { get; set; } = 5f;

    private Rigidbody? _body;
    private bool _jumpQueued;

    protected override void Awake() => _body = GameObject.GetComponent<Rigidbody>();

    protected override void Update()
    {
        if (Input.Action("Jump").WasPressedThisFrame)
            _jumpQueued = true;   // remembered until the next fixed step
    }

    protected override void FixedUpdate()
    {
        if (_body is null)
            return;

        // Flatten the camera's forward and right onto the ground.
        Vector3 forward = CameraTransform?.Forward ?? Vector3.UnitZ;
        Vector3 right = CameraTransform?.Right ?? Vector3.UnitX;
        forward = Vector3.Normalize(new Vector3(forward.X, 0f, forward.Z));
        right = Vector3.Normalize(new Vector3(right.X, 0f, right.Z));

        Vector2 input = Input.Action("Move").ReadVec2();
        Vector3 direction = forward * input.Y + right * input.X;

        // A ball rolls forward when it spins around the axis to its right.
        Vector3 spinAxis = Vector3.Cross(Vector3.UnitY, direction);
        _body.AddTorque(spinAxis * Torque, ForceMode.Acceleration);

        if (_jumpQueued)
        {
            _jumpQueued = false;
            bool grounded = Scene.Physics.Raycast(_body.Position, -Vector3.UnitY, 0.6f);   // radius 0.5, plus a bit
            if (grounded)
                _body.AddForce(new Vector3(0f, JumpSpeed, 0f), ForceMode.VelocityChange);
        }
    }
}
```

### A moving platform (kinematic)

```csharp
using System.Numerics;
using Mantra.Engine;

// Moves between its start and an offset and back, pushing and carrying what stands on it.
// Put it on an object with a collider and a Rigidbody set to Kinematic.
public class MovingPlatform : Component
{
    public Vector3 Offset { get; set; } = new(0f, 0f, 6f);
    public float SecondsEachWay { get; set; } = 3f;

    private Rigidbody? _body;
    private Vector3 _start;

    protected override void Awake()
    {
        _body = GameObject.GetComponent<Rigidbody>();
        _start = Transform.Position;
    }

    protected override void FixedUpdate()
    {
        if (_body is null)
            return;

        // 0 → 1 → 0 smoothly, using the fixed step's own clock.
        float t = (1f - MathF.Cos(Scene.FixedTime / SecondsEachWay * MathF.PI)) / 2f;
        _body.MovePosition(_start + Offset * t);
    }
}
```

A [Character Controller](character-controller.md) standing on a moving kinematic body is carried along.

### A hovercraft (force at a point)

```csharp
using System.Numerics;
using Mantra.Engine;

// Keeps a box hovering with four thrusters at its corners, each pushing harder the closer it is to the ground.
// Put it on a box with a Box Collider and a Rigidbody.
public class Hover : Component
{
    public float HoverHeight { get; set; } = 1.5f;
    public float Strength { get; set; } = 30f;          // newtons per meter below the hover height, per kg
    public float Damping { get; set; } = 3f;
    public Vector2 HalfSize { get; set; } = new(0.5f, 0.5f);

    private Rigidbody? _body;

    protected override void Awake() => _body = GameObject.GetComponent<Rigidbody>();

    protected override void FixedUpdate()
    {
        if (_body is null)
            return;

        Vector3[] corners =
        [
            new(-HalfSize.X, 0f, -HalfSize.Y), new(HalfSize.X, 0f, -HalfSize.Y),
            new(-HalfSize.X, 0f, HalfSize.Y), new(HalfSize.X, 0f, HalfSize.Y),
        ];

        Vector3 down = -Transform.Up;
        foreach (Vector3 corner in corners)
        {
            Vector3 point = Transform.TransformPoint(corner);
            if (!Scene.Physics.Raycast(point, down, out RaycastHit hit, HoverHeight))
                continue;

            float compression = HoverHeight - hit.Distance;
            float upSpeed = Vector3.Dot(_body.LinearVelocity, Transform.Up);
            float force = (compression * Strength - upSpeed * Damping) * _body.Mass / 4f;
            _body.AddForceAtPosition(Transform.Up * MathF.Max(0f, force), point);
        }
    }
}
```

The ray starts at each corner inside the box's own collider, and a ray that starts inside a collider does not hit
it, so the box never sees itself.

### Launching and stopping

```csharp
using System.Numerics;
using Mantra.Engine;

// Fire launches the object up and forward; Cancel stops it dead and puts it back where it started.
public class Launcher : Component
{
    public Vector3 LaunchVelocity { get; set; } = new(0f, 8f, 4f);

    private Rigidbody? _body;
    private Vector3 _home;
    private Quaternion _homeRotation;

    protected override void Awake()
    {
        _body = GameObject.GetComponent<Rigidbody>();
        _home = Transform.Position;
        _homeRotation = Transform.Rotation;
    }

    protected override void Update()
    {
        if (_body is null)
            return;

        if (Input.Action("Fire").WasPressedThisFrame)
            _body.AddForce(LaunchVelocity * _body.Mass, ForceMode.Impulse);   // the same as a VelocityChange of LaunchVelocity

        if (Input.Action("Cancel").WasPressedThisFrame)
        {
            _body.LinearVelocity = Vector3.Zero;
            _body.AngularVelocity = Vector3.Zero;
            Transform.Position = _home;           // a teleport
            Transform.Rotation = _homeRotation;
        }
    }
}
```

`Impulse` and `VelocityChange` are instant, so they are fine to use from `Update` for a one-off kick. Continuous
`Force` and `Acceleration` belong in `FixedUpdate`, once per step.
