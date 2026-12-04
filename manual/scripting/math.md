# Vectors and rotations

Mantra uses .NET's own math types from `System.Numerics`: `Vector2`, `Vector3`, `Vector4`, `Quaternion` and
`Matrix4x4`. They are fast (SIMD), well documented by Microsoft, and the same in every .NET library. Add
`using System.Numerics;` to any script that does math.

## Coordinates and units

Mantra's conventions are Unity's:

- **Left-handed, Y up**: +X is right, +Y is up, +Z is forward.
- **Meters** for distances, **seconds** for time, **kilograms** for mass.
- An object's **forward** is its +Z axis. Cameras look along +Z, and directional and spot lights shine along +Z.
- **Euler angles are in degrees**, applied in the order Z, then X, then Y. Positive X pitches the nose *down*,
  positive Y turns *right*.
- `System.Numerics` functions take **radians**. Multiply degrees by `MathF.PI / 180f` to convert.

## Vector3 essentials

<!-- fragment -->
```csharp
Vector3 a = new(1f, 2f, 3f);
Vector3 up = Vector3.UnitY;                    // (0, 1, 0); also UnitX, UnitZ, Zero, One
Vector3 sum = a + up, scaled = a * 2f;

float length = a.Length();                     // LengthSquared() is cheaper for comparisons
Vector3 direction = Vector3.Normalize(a);      // length 1 (NaN for a zero vector: check first)
float distance = Vector3.Distance(a, up);
float dot = Vector3.Dot(a, up);                // > 0: same general direction
Vector3 cross = Vector3.Cross(a, up);          // perpendicular to both
Vector3 between = Vector3.Lerp(a, up, 0.5f);   // halfway
Vector3 clamped = Vector3.Clamp(a, Vector3.Zero, Vector3.One);
```

`Vector3` is a struct, so `Transform.Position` returns a copy. To change one component, read it, change it, write it
back:

<!-- fragment -->
```csharp
Vector3 position = Transform.Position;
position.Y = 0f;
Transform.Position = position;
```

## Rotations are quaternions

A `Quaternion` is a rotation. You rarely read its four numbers; you build rotations and combine them:

<!-- fragment -->
```csharp
Quaternion turn = Quaternion.CreateFromAxisAngle(Vector3.UnitY, 90f * MathF.PI / 180f);  // 90° right
Quaternion fromAngles = Euler.ToQuaternion(new Vector3(30f, 45f, 0f));                     // degrees, Mantra's order
Vector3 angles = Euler.FromQuaternion(fromAngles);                                         // back to degrees
Vector3 rotated = Vector3.Transform(Vector3.UnitZ, turn);                                  // rotate a vector
Quaternion halfway = Quaternion.Slerp(Quaternion.Identity, turn, 0.5f);                     // 45°
Quaternion undo = Quaternion.Inverse(turn);
```

### Combining rotations: the order matters

`a * b` means **b first, then a**. In practice:

<!-- fragment -->
```csharp
// Turn about the object's OWN axes (yaw about its own up, like a plane): current, then the step.
Transform.Rotation = Transform.Rotation * step;

// Turn about the WORLD's axes (always about world up, like a turntable): the step after the current rotation.
Transform.Rotation = step * Transform.Rotation;
```

For an object without a parent, `Rotation` and `LocalRotation` are the same; under a parent, `LocalRotation * step`
turns about the object's own axes just the same.

### Euler angles

`Transform.EulerAngles` and `LocalEulerAngles` read and write rotations as degrees, which is how the inspector shows
them. Reading them back may give different numbers than you wrote (X comes back between -90 and 90, Y and Z between
-180 and 180), because many triples describe the same rotation. So do not do `EulerAngles += ...` every frame to
spin something; keep your own angles in fields and write them, as `FlyCamera` does on the [Input](input.md) page,
or multiply quaternions.

## Turning to face something

`System.Numerics` has no "look rotation" for Mantra's +Z-forward convention, so here is one to copy. It is what the
engine uses internally for Motion Paths:

```csharp
using System.Numerics;
using Mantra.Engine;

public static class Rotations
{
    /// <summary>A rotation whose forward (+Z) points along <paramref name="forward"/>, with its up (+Y) as close to <paramref name="up"/> as it can be.</summary>
    public static Quaternion LookRotation(Vector3 forward, Vector3 up)
    {
        Vector3 z = Vector3.Normalize(forward);
        if (MathF.Abs(Vector3.Dot(z, Vector3.Normalize(up))) > 0.9999f)
            up = MathF.Abs(z.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitZ;   // forward is straight along up: pick another up

        Vector3 x = Vector3.Normalize(Vector3.Cross(up, z));
        Vector3 y = Vector3.Cross(z, x);
        var m = new Matrix4x4(
            x.X, x.Y, x.Z, 0f,
            y.X, y.Y, y.Z, 0f,
            z.X, z.Y, z.Z, 0f,
            0f, 0f, 0f, 1f);
        return Quaternion.Normalize(Quaternion.CreateFromRotationMatrix(m));
    }

    /// <summary>Turns <paramref name="from"/> toward <paramref name="to"/> by at most <paramref name="maxDegrees"/>.</summary>
    public static Quaternion RotateTowards(Quaternion from, Quaternion to, float maxDegrees)
    {
        float dot = MathF.Min(MathF.Abs(Quaternion.Dot(from, to)), 1f);
        float angle = 2f * MathF.Acos(dot) * 180f / MathF.PI;
        if (angle <= maxDegrees || angle < 1e-4f)
            return to;

        return Quaternion.Slerp(from, to, maxDegrees / angle);
    }
}

// A turret that turns toward a target at a limited speed.
public class Turret : Component
{
    public Transform? Target { get; set; }
    public float DegreesPerSecond { get; set; } = 90f;

    protected override void Update()
    {
        if (Target is null)
            return;

        Vector3 toTarget = Target.Position - Transform.Position;
        if (toTarget.LengthSquared() < 1e-6f)
            return;

        Quaternion goal = Rotations.LookRotation(toTarget, Vector3.UnitY);
        Transform.Rotation = Rotations.RotateTowards(Transform.Rotation, goal, DegreesPerSecond * Scene.DeltaTime);
    }
}
```

To turn only around the vertical axis (a character that should not tip over), flatten the direction first:
`toTarget.Y = 0f`.

## Smoothing

A common way to follow something smoothly is to move a fraction of the way each frame. Written as
`Lerp(current, goal, 1 - exp(-speed * dt))`, it behaves the same at any frame rate:

```csharp
using System.Numerics;
using Mantra.Engine;

// A camera that follows a target from behind and above, smoothly. Put it on the camera, pick the target.
public class FollowCamera : Component
{
    public Transform? Target { get; set; }
    public Vector3 Offset { get; set; } = new(0f, 3f, -6f);   // in the target's space: up and behind
    public float Smoothing { get; set; } = 5f;                 // higher follows more tightly

    protected override void LateUpdate()   // after the target has moved this frame
    {
        if (Target is null)
            return;

        float t = 1f - MathF.Exp(-Smoothing * Scene.DeltaTime);

        Vector3 goalPosition = Target.TransformPoint(Offset);
        Transform.Position = Vector3.Lerp(Transform.Position, goalPosition, t);

        Quaternion goalRotation = Rotations.LookRotation(Target.Position - Transform.Position, Vector3.UnitY);
        Transform.Rotation = Quaternion.Slerp(Transform.Rotation, goalRotation, t);
    }
}

public static class Rotations
{
    public static Quaternion LookRotation(Vector3 forward, Vector3 up)
    {
        Vector3 z = Vector3.Normalize(forward);
        Vector3 x = Vector3.Normalize(Vector3.Cross(up, z));
        Vector3 y = Vector3.Cross(z, x);
        var m = new Matrix4x4(x.X, x.Y, x.Z, 0f, y.X, y.Y, y.Z, 0f, z.X, z.Y, z.Z, 0f, 0f, 0f, 0f, 1f);
        return Quaternion.Normalize(Quaternion.CreateFromRotationMatrix(m));
    }
}
```

## Local and world space

A Transform converts between its own space and the world:

<!-- fragment -->
```csharp
Vector3 worldPoint = Transform.TransformPoint(new Vector3(0f, 0f, 2f));   // 2 m in front of the object
Vector3 localPoint = Transform.InverseTransformPoint(worldPoint);          // back again: (0, 0, 2)
Vector3 worldDirection = Vector3.Transform(Vector3.UnitZ, Transform.Rotation);   // same as Transform.Forward
Vector3 localDirection = Vector3.Transform(worldDirection, Quaternion.Inverse(Transform.Rotation));
```

`TransformPoint` includes the object's scale; directions only need the rotation.

## Matrices

`Transform.LocalToWorldMatrix` and `WorldToLocalMatrix` are `Matrix4x4` values in `System.Numerics`' convention:
row vectors, so a point is transformed with `Vector3.Transform(point, matrix)`, and the translation is in `M41`,
`M42`, `M43`.

## Random numbers

Use .NET's `Random`. `Random.Shared` is fine for most things; give a component its own `new Random(seed)` when you
want the same sequence every time.

<!-- fragment -->
```csharp
float f = Random.Shared.NextSingle();                     // 0 to 1
int i = Random.Shared.Next(1, 7);                         // 1 to 6
Vector3 inBox = new(Random.Shared.NextSingle() * 2f - 1f, 0f, Random.Shared.NextSingle() * 2f - 1f);
```
