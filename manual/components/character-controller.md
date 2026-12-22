# Character Controller

Moves a player or a creature through the world without physics knocking it over. It is an upright capsule that:

- walks up slopes up to `SlopeLimit` and stands still on them, and slides down steeper ones;
- climbs steps up to `StepHeight` without jumping, and stays on the ground going down steps and slopes;
- slides along walls instead of stopping dead;
- rides moving platforms;
- pushes loose Rigidbodies out of its way.

It is a collider (raycasts, overlaps and triggers see it, and its scripts get `OnCollisionEnter` and friends for what
it bumps into), but it has no Rigidbody: it goes where its script tells it to.

Drive it from `Update` or `FixedUpdate`: `Move` sets how it walks, `Jump` sets an upward speed, and gravity pulls it
down while it is in the air. The character moves at each fixed step, and its Transform is blended between steps like a
Rigidbody's. The capsule stays upright whatever the Transform's rotation, so turning the object never tips it over.

## Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Radius` | `float` | `0.4` | The capsule's radius, in meters. |
| `Height` | `float` | `1.8` | The capsule's height from tip to tip, in meters. |
| `Center` | `Vector3` | `(0, 0, 0)` | The capsule's center in local space. To put the feet at the object's origin, set Y to `Height / 2` (0.9). |
| `SlopeLimit` | `float` | `60` | The steepest slope it walks up and stands still on, in degrees. Steeper ground is a wall it slides down. |
| `StepHeight` | `float` | `0.3` | The tallest step it walks up without jumping, in meters (give or take 2 cm). A taller one stops it. |
| `UseGravity` | `bool` | `true` | Gravity (the scene's) pulls it down while it is in the air. |
| `AutoSimulate` | `bool` | `true` | The physics step moves it. Turn it off when a script moves it only with `Simulate`: then a step in which the script doesn't call it leaves the character still. Not saved: set it from a script. |
| `SkinWidth` | `float` | `0.02` | A thin gap kept between the capsule and what it touches, so it does not snag. *Advanced.* |
| `Mass` | `float` | `70` | Its mass in kilograms, for pushing things and being pushed. *Advanced.* |
| `PushStrength` | `float` | `100` | The most force it pushes loose objects with, in newtons. 0 never pushes. *Advanced.* |

A Character Controller is always solid and has no surface material: `IsTrigger` and `Material` do nothing on it. For a
trigger that moves with a character, put a trigger collider on a child object.

### At run time (not saved)

| Property | Type | Description |
| --- | --- | --- |
| `Velocity` | `Vector3` | Its velocity after the last step, in m/s. Setting it sets both how it walks (the horizontal part) and its vertical speed. |
| `IsGrounded` | `bool` | True when it stands on ground it can walk on. |
| `GroundNormal` | `Vector3` | The normal of what it stands or slides on, or `(0, 1, 0)` in the air. |
| `Ground` | `Collider?` | The collider it stands on, or `null` in the air. |
| `Position` | `Vector3` | Its position after the latest step (the Transform may show a blend of the last two). |

## Methods

| Method | Description |
| --- | --- |
| `Move(Vector3 velocity)` | How it walks from the next step on: a horizontal velocity in m/s, world space (Y is ignored). It **keeps walking** that way until told otherwise, so set it every frame, and `Move(Vector3.Zero)` stops it. On a moving platform, this is relative to the platform. |
| `Jump(float speed)` | Sets its upward speed (m/s) at the next step. Check `IsGrounded` first for a normal jump. |
| `Simulate(float deltaTime)` | Moves it one step now, by the same rules as a physics step, with what `Move` and `Jump` asked for. The next physics step then leaves it where it is, so calling it from `FixedUpdate` with `Time.FixedDeltaTime` still moves it once a step. It sees the world as the last physics step left it. |
| `SaveState()` | The character as it is now, as a `CharacterState`: its position, velocity, whether it's on the ground, and how it was told to walk and jump. |
| `LoadState(in CharacterState state)` | Puts it back as it was when the state was saved, standing on whatever is under it there, with its Transform moved there at once. Steps from there go the same way they did from the saved moment, as long as the world around it is the same. |

Setting the Transform's position teleports the character.

### Going back and replaying

`SaveState`, `LoadState` and `Simulate` let a script go back to an earlier moment and run the steps since again, such
as to rewind a move or to try one out. Calling `Simulate` several times in a row runs several steps at once.
Networking uses them to [predict](../scripting/networking-prediction.md) a player's own character: the player's game
runs its steps at once, and when the server disagrees, it loads the server's state and replays the steps since.

<!-- fragment -->
```csharp
CharacterState before = character.SaveState();
character.Move(new Vector3(0f, 0f, 5f));
for (int i = 0; i < 30; i++)
    character.Simulate(Time.FixedDeltaTime);   // half a second ahead: where would it end up?
Vector3 there = character.Position;
character.LoadState(before);                   // and back again
```

## Notes

- How high a jump goes: a jump speed `v` reaches `v² / (2 × 9.81)` meters under normal gravity, so 5 m/s is about
  1.3 m. To jump `h` meters, use `MathF.Sqrt(2f * 9.81f * h)`.
- `Move` takes a velocity, not a distance for this frame, and it is remembered. Do not multiply it by
  `Time.DeltaTime`.
- A camera for a first-person player goes on a child object at eye height, so it turns and moves with the player.

## Examples

### First-person player

This is the controller from the project's samples. Put it on the object with the Character Controller (Center Y
0.9), with the camera as a child at eye height (about 1.6).

```csharp
using System.Numerics;
using Mantra.Engine;

// A first-person style walker for a CharacterController: WASD / left stick to walk (relative to where the object
// faces), Shift to sprint, Space to jump, mouse / right stick to turn. Put it on the GameObject that has the
// CharacterController, with the camera as a child at eye height.
public sealed class PlayerController : Component
{
    public float WalkSpeed { get; set; } = 4f;
    public float SprintSpeed { get; set; } = 7f;
    public float JumpSpeed { get; set; } = 5f;
    public float TurnSpeed { get; set; } = 0.15f;   // degrees per pixel of mouse movement

    private float _yaw;

    protected override void Update()
    {
        if (GameObject.GetComponent<CharacterController>() is not { } controller)
            return;

        // Turn: the CharacterController's capsule stays upright whatever the rotation, so turning is just the Transform.
        _yaw += Input.Action("Look").ReadVec2().X * TurnSpeed;   // mouse right turns right
        Transform.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, _yaw * MathF.PI / 180f);

        // Walk: Move keeps that velocity until told otherwise, so set it every frame (zero when no key is held).
        Vector2 input = Input.Action("Move").ReadVec2();   // up = +Y, right = +X, at most 1 long

        Vector3 forward = Transform.Forward;   // +Z
        Vector3 right = Transform.Right;       // +X
        float speed = Input.Action("Sprint").IsPressed ? SprintSpeed : WalkSpeed;
        controller.Move((forward * input.Y + right * input.X) * speed);

        if (Input.Action("Jump").WasPressedThisFrame && controller.IsGrounded)
            controller.Jump(JumpSpeed);
    }
}
```

### Looking up and down too

The camera child pitches; the body only turns left and right, so the capsule stays upright.

```csharp
using System.Numerics;
using Mantra.Engine;

// Mouse look for a first-person camera: put it on the camera (a child of the player). It pitches the camera
// up and down, and turns the player's body left and right.
public class MouseLook : Component
{
    public float DegreesPerPixel { get; set; } = 0.15f;
    public float MaxPitch { get; set; } = 85f;

    private float _yaw, _pitch;

    protected override void Update()
    {
        Vector2 look = Input.Action("Look").ReadVec2();
        _yaw += look.X * DegreesPerPixel;
        _pitch = Math.Clamp(_pitch + look.Y * DegreesPerPixel, -MaxPitch, MaxPitch);   // mouse down looks down

        Transform.LocalEulerAngles = new Vector3(_pitch, 0f, 0f);
        if (Transform.Parent is { } body)
            body.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, _yaw * MathF.PI / 180f);
    }
}
```

### Third person, moving relative to the camera

```csharp
using System.Numerics;
using Mantra.Engine;

// Moves the character in the direction the camera looks (flattened onto the ground), and turns it to face where
// it walks. Pick the camera in the inspector.
public class ThirdPersonMover : Component
{
    public Transform? CameraTransform { get; set; }
    public float Speed { get; set; } = 5f;
    public float TurnSmoothing { get; set; } = 10f;
    public float JumpHeight { get; set; } = 1.2f;

    private CharacterController? _controller;

    protected override void Awake() => _controller = GameObject.GetComponent<CharacterController>();

    protected override void Update()
    {
        if (_controller is null)
            return;

        Vector3 forward = CameraTransform?.Forward ?? Vector3.UnitZ;
        forward = new Vector3(forward.X, 0f, forward.Z);
        forward = forward.LengthSquared() > 1e-6f ? Vector3.Normalize(forward) : Vector3.UnitZ;
        Vector3 right = Vector3.Cross(Vector3.UnitY, forward);   // left-handed: up × forward = right

        Vector2 input = Input.Action("Move").ReadVec2();
        Vector3 move = forward * input.Y + right * input.X;
        _controller.Move(move * Speed);

        // Face the way we walk, smoothly.
        if (move.LengthSquared() > 0.01f)
        {
            float heading = MathF.Atan2(move.X, move.Z);   // 0 = +Z, turning toward +X
            Quaternion goal = Quaternion.CreateFromAxisAngle(Vector3.UnitY, heading);
            float t = 1f - MathF.Exp(-TurnSmoothing * Time.DeltaTime);
            Transform.Rotation = Quaternion.Slerp(Transform.Rotation, goal, t);
        }

        if (Input.Action("Jump").WasPressedThisFrame && _controller.IsGrounded)
            _controller.Jump(MathF.Sqrt(2f * 9.81f * JumpHeight));
    }
}
```

### Knockback, bounce pads and teleporters

```csharp
using System.Numerics;
using Mantra.Engine;

// A bounce pad: a trigger that launches any character controller that steps on it.
// Put it on an object with a collider set to Is Trigger.
public class BouncePad : Component
{
    public float LaunchSpeed { get; set; } = 12f;

    protected override void OnTriggerEnter(Collider other)
    {
        if (other is CharacterController controller)
            controller.Jump(LaunchSpeed);
    }
}

// A teleporter: moves a character that enters it to a destination object.
public class Teleporter : Component
{
    public Transform? Destination { get; set; }

    protected override void OnTriggerEnter(Collider other)
    {
        if (other is CharacterController && Destination is not null)
            other.Transform.Position = Destination.Position;   // setting the Transform teleports it
    }
}
```
