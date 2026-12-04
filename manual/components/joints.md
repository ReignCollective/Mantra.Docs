# Joints

A joint ties its object's [Rigidbody](rigidbody.md) to another Rigidbody (`ConnectedBody`), or to a fixed point in
the world when `ConnectedBody` is empty. It needs a Rigidbody on the same object.

| Joint | What it does | Use it for |
| --- | --- | --- |
| **Fixed Joint** | Glues the two bodies together: they move as one, until it breaks. | Breakable connections, welding things together |
| **Ball Joint** | The bodies turn freely about each other around the anchor. | Chains, ragdoll shoulders and hips, a wrecking ball |
| **Hinge Joint** | The bodies turn about each other around one axis, and nothing else. Limits, a motor or a spring optional. | Doors, wheels, levers, flaps |
| **Slider Joint** | The bodies slide along one axis, and nothing else. Limits, a motor or a spring optional. | Drawers, pistons, elevators |
| **Distance Joint** | Keeps the anchors between a minimum and a maximum distance; the bodies turn freely. Stiff or springy. | Ropes, springs, tethers |

## Properties every joint has

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ConnectedBody` | `Rigidbody?` | none | The Rigidbody at the other end, or `null` to tie this one to the world. |
| `Anchor` | `Vector3` | `(0, 0, 0)` | Where the joint is, in this object's local space. |
| `AutoConnectedAnchor` | `bool` | `true` | Work out `ConnectedAnchor` from where the bodies are when the joint is made (at Play, or when it is enabled): the same world point as `Anchor`. For a Distance Joint it is the connected body's origin instead (or `ConnectedAnchor`, in world space, with no connected body). |
| `ConnectedAnchor` | `Vector3` | `(0, 0, 0)` | Where the joint is on the connected body, in its local space (in world space with no connected body). Used when `AutoConnectedAnchor` is off. |
| `BreakForce` | `float` | `0` | The pull, in newtons, that breaks the joint. 0 never breaks. |
| `BreakTorque` | `float` | `0` | The twist, in newton meters, that breaks it. 0 never breaks. |
| `EnableCollision` | `bool` | `false` | Let the two joined bodies collide with each other. Off by default (they usually overlap where they join). |
| `CurrentForce` | `Vector3` | | The force the joint held its bodies together with in the last step, in newtons. Read only. |
| `CurrentTorque` | `Vector3` | | The torque it held them with in the last step, in newton meters. Read only. |

When a joint breaks, the components on its object get `OnJointBreak(Joint joint)`, then the joint is destroyed.

Changing a joint's settings while playing rebuilds it before the next step, except the motor and spring targets
(`UseMotor`, `MotorSpeed`, `UseSpring`, `SpringAngle`, `SpringPosition`), which apply at once and wake the bodies.

## Fixed Joint and Ball Joint

No settings beyond the common ones. A Ball Joint at `Anchor` lets the bodies swing and twist freely around it.

## Hinge Joint

Angles are in degrees, 0 being how the bodies were when the joint was made.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Axis` | `Vector3` | `(1, 0, 0)` | The axis it turns around, in this object's local space. |
| `UseLimits` | `bool` | `false` | Keep the angle between `MinAngle` and `MaxAngle`. |
| `MinAngle` | `float` | `-90` | Degrees, -180 to 0. |
| `MaxAngle` | `float` | `90` | Degrees, 0 to 180. |
| `UseMotor` | `bool` | `false` | Turn it at `MotorSpeed`, with at most `MotorTorque`. |
| `MotorSpeed` | `float` | `0` | Degrees per second; positive turns the way `Quaternion.CreateFromAxisAngle(Axis, +angle)` does. |
| `MotorTorque` | `float` | `100` | The motor's strongest twist, in newton meters. |
| `UseSpring` | `bool` | `false` | Pull it toward `SpringAngle` like a spring (ignored while the motor runs). |
| `SpringAngle` | `float` | `0` | The angle the spring pulls toward, in degrees. |
| `SpringFrequency` | `float` | `2` | How fast the spring swings, in oscillations per second. |
| `SpringDamping` | `float` | `0.5` | 0 swings forever, 1 settles without overshooting. |
| `Friction` | `float` | `0` | Torque in newton meters it takes to turn it at all (a stiff hinge). |
| `Angle` | `float` | | The angle now, in degrees (0 while not playing). Read only. |

## Slider Joint

Positions are in meters, 0 being where the joint was made.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Axis` | `Vector3` | `(1, 0, 0)` | The direction it slides along, in this object's local space. |
| `UseLimits` | `bool` | `false` | Keep it between `MinDistance` and `MaxDistance`. |
| `MinDistance` | `float` | `-1` | Meters, 0 or less. |
| `MaxDistance` | `float` | `1` | Meters, 0 or more. |
| `UseMotor` | `bool` | `false` | Drive it at `MotorSpeed`, with at most `MotorForce`. |
| `MotorSpeed` | `float` | `0` | Meters per second along the axis. |
| `MotorForce` | `float` | `1000` | The motor's strongest push, in newtons. |
| `UseSpring` | `bool` | `false` | Pull it toward `SpringPosition` like a spring (ignored while the motor runs). |
| `SpringPosition` | `float` | `0` | The position the spring pulls toward, in meters. |
| `SpringFrequency` | `float` | `2` | Oscillations per second. |
| `SpringDamping` | `float` | `0.5` | 0 bounces forever, 1 settles without overshooting. |
| `Friction` | `float` | `0` | Force in newtons it takes to slide it at all. |
| `Position` | `float` | | The position now, in meters (0 while not playing). Read only. |

## Distance Joint

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `MinDistance` | `float` | `-1` | Meters. Below 0: the distance when the joint is made. 0 lets the anchors meet (a slack rope). |
| `MaxDistance` | `float` | `-1` | Meters. Below 0: the distance when the joint is made. |
| `SpringFrequency` | `float` | `0` | 0 is stiff; above 0 the limits act as a spring of this many oscillations per second. |
| `SpringDamping` | `float` | `0.5` | 0 bounces forever, 1 settles without overshooting. |
| `Distance` | `float` | | The distance between the anchors now, in meters (0 while not playing). Read only. |

## Examples

### A door that swings open and springs shut

```csharp
using Mantra.Engine;

// Set up a hinge for a door when the game starts: hinged on its left edge, opening up to 110 degrees,
// with a spring that closes it. Put it on the door (a Rigidbody with a Box Collider, 1 m wide, its origin in the middle).
public class SpringDoor : Component
{
    public float MaxOpenDegrees { get; set; } = 110f;

    protected override void Awake()
    {
        HingeJoint hinge = GameObject.GetComponent<HingeJoint>() ?? GameObject.AddComponent<HingeJoint>();
        hinge.ConnectedBody = null;                                  // hinged to the world
        hinge.Anchor = new System.Numerics.Vector3(-0.5f, 0f, 0f);   // the left edge
        hinge.Axis = System.Numerics.Vector3.UnitY;                  // turns around vertical
        hinge.UseLimits = true;
        hinge.MinAngle = 0f;
        hinge.MaxAngle = MaxOpenDegrees;
        hinge.UseSpring = true;
        hinge.SpringAngle = 0f;                                      // closed
        hinge.SpringFrequency = 1f;
        hinge.SpringDamping = 0.7f;
    }
}
```

Joints added in `Awake` (or any time while playing) are built right away; a joint set up in the inspector is built at
Play.

### A motorized wheel

```csharp
using Mantra.Engine;

// Drives a wheel's hinge motor from the Move action: up spins forward, down backward.
// Put it on the wheel, which has a Rigidbody, a Cylinder Collider (Direction X) and a Hinge Joint (Axis X)
// connected to the car body.
public class WheelMotor : Component
{
    public float MaxDegreesPerSecond { get; set; } = 720f;
    public float Torque { get; set; } = 200f;

    private HingeJoint? _hinge;

    protected override void Awake()
    {
        _hinge = GameObject.GetComponent<HingeJoint>();
        if (_hinge is null)
            return;

        _hinge.UseMotor = true;
        _hinge.MotorTorque = Torque;
    }

    protected override void Update()
    {
        if (_hinge is not null)
            _hinge.MotorSpeed = Input.Action("Move").ReadVec2().Y * MaxDegreesPerSecond;   // applies at once
    }
}
```

### A breakable chain

```csharp
using System.Numerics;
using Mantra.Engine;

// Builds a hanging chain of links from this object down, each tied to the one above with a Ball Joint
// that breaks under too much pull.
public class ChainBuilder : Component
{
    public int Links { get; set; } = 10;
    public float LinkLength { get; set; } = 0.3f;
    public float BreakForce { get; set; } = 400f;

    protected override void Start()
    {
        Rigidbody? above = null;   // the first link hangs from the world

        for (int i = 0; i < Links; i++)
        {
            GameObject link = Scene.CreateGameObject($"Link {i + 1}");
            link.Transform.Position = Transform.Position - new Vector3(0f, (i + 0.5f) * LinkLength, 0f);
            link.Transform.LocalScale = new Vector3(0.1f, LinkLength, 0.1f);
            link.AddComponent<MeshRenderer>().Mesh = BuiltinMeshes.Cube;
            link.AddComponent<BoxCollider>();

            Rigidbody body = link.AddComponent<Rigidbody>();
            body.Mass = 0.5f;

            BallJoint joint = link.AddComponent<BallJoint>();
            joint.ConnectedBody = above;
            joint.Anchor = new Vector3(0f, 0.5f, 0f);   // the top of the link, in its local space (before scale)
            joint.BreakForce = BreakForce;

            link.AddComponent<LinkBreakReporter>();
            above = body;
        }
    }
}

// Notes that its link's joint broke (watch Broken in the inspector while playing).
public class LinkBreakReporter : Component
{
    public bool Broken { get; set; }   // visible in the inspector while playing

    protected override void OnJointBreak(Joint joint)
    {
        Broken = true;
    }
}
```

`Anchor` is in the object's local space, scale included, so `(0, 0.5, 0)` is the middle of the top face of a unit
cube however the Transform scales it.

### A rope swing

```csharp
using System.Numerics;
using Mantra.Engine;

// Ties this object to a point above it with a rope (a Distance Joint that can go slack but not stretch).
// Put it on an object with a Rigidbody.
public class RopeSwing : Component
{
    public float RopeLength { get; set; } = 4f;

    protected override void Awake()
    {
        DistanceJoint rope = GameObject.AddComponent<DistanceJoint>();
        rope.ConnectedBody = null;                       // tied to the world
        rope.AutoConnectedAnchor = false;
        rope.ConnectedAnchor = Transform.Position + new Vector3(0f, RopeLength, 0f);   // world space: no body
        rope.MinDistance = 0f;                           // slack allowed
        rope.MaxDistance = RopeLength;                   // but no longer than this
    }
}
```

### An elevator on a slider

```csharp
using System.Numerics;
using Mantra.Engine;

// An elevator platform on a vertical Slider Joint: Interact sends it to the other end.
// Put it on the platform (a Rigidbody with a Box Collider), at the bottom of its run.
public class Elevator : Component
{
    public float Travel { get; set; } = 6f;
    public float Speed { get; set; } = 2f;

    private SliderJoint? _slider;
    private bool _goingUp;

    protected override void Awake()
    {
        _slider = GameObject.AddComponent<SliderJoint>();
        _slider.Axis = Vector3.UnitY;
        _slider.UseLimits = true;
        _slider.MinDistance = 0f;
        _slider.MaxDistance = Travel;
        _slider.UseMotor = true;
        _slider.MotorForce = 20_000f;    // strong enough to lift a few crates and a player
        _slider.MotorSpeed = -Speed;     // rest at the bottom
    }

    protected override void Update()
    {
        if (_slider is null || !Input.Action("Interact").WasPressedThisFrame)
            return;

        _goingUp = !_goingUp;
        _slider.MotorSpeed = _goingUp ? Speed : -Speed;
    }
}
```
