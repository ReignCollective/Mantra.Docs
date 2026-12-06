# Transform

Position, rotation and scale of a GameObject, and its place in the parent/child hierarchy.

Every GameObject has exactly one Transform, from creation until it is destroyed. It cannot be added or removed. In a
script, `Transform` (or `GameObject.Transform`) gets it.

UI objects have a [RectTransform](ui.md#recttransform) instead: a Transform with a rectangle, anchors and a pivot. It
has everything on this page too.

Conventions: left-handed, +X right, +Y up, +Z forward, meters, rotations as quaternions, Euler angles in degrees.
See [Vectors and rotations](../scripting/math.md).

## Properties

### Local (relative to the parent)

These are what the inspector shows, and what is saved. For an object without a parent, local and world are the same.

| Property | Type | Description |
| --- | --- | --- |
| `LocalPosition` | `Vector3` | Position relative to the parent. |
| `LocalRotation` | `Quaternion` | Rotation relative to the parent. Always normalized: a zero or invalid quaternion becomes identity. |
| `LocalEulerAngles` | `Vector3` | `LocalRotation` as Euler angles in degrees. Reading back may give different but equivalent numbers. |
| `LocalScale` | `Vector3` | Scale relative to the parent. `(1, 1, 1)` by default. |

### World

| Property | Type | Description |
| --- | --- | --- |
| `Position` | `Vector3` | Position in the world. Settable: the local position is worked out for you. |
| `Rotation` | `Quaternion` | Rotation in the world. Settable. |
| `EulerAngles` | `Vector3` | `Rotation` as Euler angles in degrees. Settable. |
| `LossyScale` | `Vector3` | Scale in the world (read only). Approximate under rotated, unevenly scaled parents. |
| `Forward` | `Vector3` | The object's +Z axis in the world (read only). |
| `Right` | `Vector3` | The object's +X axis in the world (read only). |
| `Up` | `Vector3` | The object's +Y axis in the world (read only). |
| `LocalToWorldMatrix` | `Matrix4x4` | Local space to world space (row vectors: `Vector3.Transform(p, m)`). |
| `WorldToLocalMatrix` | `Matrix4x4` | World space to local space. |

### Hierarchy

| Property | Type | Description |
| --- | --- | --- |
| `Parent` | `Transform?` | The parent, or `null` for a root object. Setting it keeps the world position (like `SetParent(p, true)`). |
| `ChildCount` | `int` | Number of direct children. |
| `Root` | `Transform` | The topmost Transform above this one (itself if it has no parent). |

## Methods

| Method | Description |
| --- | --- |
| `TransformPoint(Vector3 localPoint)` | A point in this object's space, in world space. Includes scale. |
| `InverseTransformPoint(Vector3 worldPoint)` | A point in world space, in this object's space. |
| `GetChild(int index)` | The child at `index` (0 to `ChildCount - 1`), in hierarchy order. |
| `SetParent(Transform? newParent, bool worldPositionStays = true)` | Moves the object under `newParent` (`null`: to the root), as its last child. With `worldPositionStays` the object stays where it is in the world and its local values change; without it the local values are kept and the object moves with its new parent. |
| `IsChildOf(Transform ancestor)` | True if `ancestor` is above this Transform at any depth. |
| `GetSiblingIndex()` | Its position among its siblings (or among the scene's root objects). |
| `SetSiblingIndex(int index)` | Moves it to that position among its siblings. The order is the Hierarchy panel's order. |
| `LookAt(Vector3 worldPoint, Vector3? worldUp = null)` | Turns the object so its forward (+Z) points at the point, with its up as close to `worldUp` (world +Y if not given) as it can be. Also takes a `Transform`. |
| `Translate(Vector3 offset, bool local = false)` | Moves the object by `offset`: in world space, or along its own axes with `local: true`. |
| `Rotate(Vector3 axis, float degrees, bool local = true)` | Turns the object about one of its own axes (`Vector3.UnitY` is its up), or a world axis with `local: false`. |
| `Find(string name)` | The child with this name, or `null`. A path goes further down: `Find("Arm/Hand")`. |
| `FindDeep(string name)` | The first object with this name anywhere below this one, nearest first, or `null`. |

## Notes

- Moving a Transform is cheap: world matrices are only recomputed for what changed, once per frame or when you read a
  world value.
- Setting the position or rotation of an object with a [Rigidbody](rigidbody.md) teleports the body. To move physics
  objects smoothly, use the Rigidbody's velocity, forces or `MovePosition`.
- For turning at a limited speed, and other rotation helpers, see
  [Turning to face something](../scripting/math.md#turning-to-face-something). To move or turn smoothly over time, see
  [Tweens](../scripting/tweens.md).
- After its GameObject is destroyed, using a Transform throws.

## Examples

### Moving and turning

```csharp
using System.Numerics;
using Mantra.Engine;

// Tank-style controls: Move up/down drives forward and back, left/right turns.
public class TankControls : Component
{
    public float DriveSpeed { get; set; } = 4f;
    public float TurnDegreesPerSecond { get; set; } = 120f;

    protected override void Update()
    {
        Vector2 input = Input.Action("Move").ReadVec2();
        float dt = Time.DeltaTime;

        // Turn about the world's up axis.
        float turn = input.X * TurnDegreesPerSecond * MathF.PI / 180f * dt;
        Transform.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, turn) * Transform.Rotation;

        // Drive along where the object faces.
        Transform.Position += Transform.Forward * input.Y * DriveSpeed * dt;
    }
}
```

### Orbiting a point

```csharp
using System.Numerics;
using Mantra.Engine;

// Circles around a center object at a fixed radius and height, always facing the way it goes.
public class Orbit : Component
{
    public Transform? Center { get; set; }
    public float Radius { get; set; } = 4f;
    public float Height { get; set; } = 1f;
    public float DegreesPerSecond { get; set; } = 45f;

    private float _angle;

    protected override void Update()
    {
        Vector3 center = Center?.Position ?? Vector3.Zero;
        _angle += DegreesPerSecond * MathF.PI / 180f * Time.DeltaTime;

        Transform.Position = center + new Vector3(MathF.Sin(_angle) * Radius, Height, MathF.Cos(_angle) * Radius);

        // Facing along the circle: the heading is the angle plus a quarter turn.
        Transform.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, _angle + MathF.PI / 2f);
    }
}
```

### The hierarchy

```csharp
using System.Numerics;
using Mantra.Engine;

// Picks up the object it is pointed at by making it a child, and drops it again by unparenting it.
// Put it on the camera. Uses the Interact action (E).
public class Carry : Component
{
    public float Reach { get; set; } = 3f;
    public Vector3 HoldOffset { get; set; } = new(0f, -0.3f, 1.5f);

    private Transform? _held;
    private Rigidbody? _heldBody;

    protected override void Update()
    {
        if (!Input.Action("Interact").WasPressedThisFrame)
            return;

        if (_held is not null)
        {
            Drop();
            return;
        }

        if (Scene.Physics.Raycast(Transform.Position, Transform.Forward, out RaycastHit hit, Reach) && hit.Rigidbody is { } body)
        {
            _held = body.Transform;
            _heldBody = body;

            // A held object should not fall or be pushed: make it kinematic while carried.
            body.Type = RigidbodyType.Kinematic;

            // Become a child, then sit at the offset in our space.
            _held.SetParent(Transform, worldPositionStays: true);
            _held.LocalPosition = HoldOffset;
            _held.LocalRotation = Quaternion.Identity;
        }
    }

    private void Drop()
    {
        _held!.SetParent(null, worldPositionStays: true);   // back to the root, where it is now
        _heldBody!.Type = RigidbodyType.Dynamic;
        _held = null;
        _heldBody = null;
    }
}
```

### Walking the children

```csharp
using System.Numerics;
using Mantra.Engine;

// Lays its children out in a row, one meter apart, every frame (handy while arranging a scene in play mode).
public class RowLayout : Component
{
    public float Spacing { get; set; } = 1f;

    protected override void LateUpdate()
    {
        int count = Transform.ChildCount;
        float start = -(count - 1) * Spacing / 2f;

        for (int i = 0; i < count; i++)
            Transform.GetChild(i).LocalPosition = new Vector3(start + i * Spacing, 0f, 0f);
    }
}
```
