# Colliders

A collider gives an object a solid shape for physics. Mantra has five: **Box Collider**, **Sphere Collider**,
**Capsule Collider**, **Cylinder Collider** and **Mesh Collider**. They all derive from the abstract `Collider` class.
(The [Character Controller](character-controller.md) is a collider too.)

Which body a collider belongs to:

- A collider on a GameObject with a [Rigidbody](rigidbody.md), or on a child of one (with no Rigidbody of its own in
  between), is part of that Rigidbody. Several colliders on one Rigidbody make one compound body.
- A collider with no Rigidbody above it is **static**: it never moves by physics, and other bodies hit it. Floors,
  walls and terrain are static colliders.

The shape follows the GameObject's Transform, including scale. A sphere or a capsule cannot be stretched unevenly: it
takes the largest of the scales that apply to it.

The Scene view draws colliders as outlines, and **Edit Colliders** adds handles to resize them.

## Properties every collider has

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Center` | `Vector3` | `(0, 0, 0)` | The shape's center, in the GameObject's local space. |
| `IsTrigger` | `bool` | `false` | A trigger is not solid: things pass through it, and scripts get `OnTriggerEnter`/`Stay`/`Exit`. See [Triggers](../scripting/physics.md#triggers). |
| `Material` | `string` (asset, `.physmat`) | `""` | The surface's [physics material](#physics-materials) (friction and bounciness), or `""` for the project's default. |
| `AcousticMaterial` | `string` (asset, `.acmat`) | `""` | How the surface treats sound when [Acoustics](acoustics.md) is on: a `.acmat` file or a built-in preset such as `"Builtin:Concrete"`. `""` is Generic. |
| `BlocksSound` | `bool` | `true` | Under **Advanced**. With [Acoustics](acoustics.md) on, sound is muffled by this collider. Triggers never block sound. |
| `AttachedRigidbody` | `Rigidbody?` | | The Rigidbody this collider moves with (on its object or above it), or `null` for a static collider. Read only, while playing. |

Changing a shape value while playing rebuilds the body with the new shape before the next physics step.

## Box Collider

A box, `Size` across, centered on `Center`.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Size` | `Vector3` | `(1, 1, 1)` | The size along each local axis, before the Transform's scale. Fits the built-in cube. |

## Sphere Collider

A sphere around `Center`.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Radius` | `float` | `0.5` | Fits the built-in sphere. |

## Capsule Collider

A cylinder with half-sphere ends, `Height` tall from tip to tip, along `Direction`. The usual shape for characters.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Radius` | `float` | `0.5` | |
| `Height` | `float` | `2` | From tip to tip, including both rounded ends. Below twice the radius it is a sphere. |
| `Direction` | `Axis` | `Y` | The local axis it runs along: `X`, `Y` (standing) or `Z`. |

## Cylinder Collider

A cylinder with flat ends, `Height` tall, along `Direction`. Good for barrels, pillars and wheels.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Radius` | `float` | `0.5` | |
| `Height` | `float` | `1` | |
| `Direction` | `Axis` | `Y` | The local axis it runs along. |

## Mesh Collider

A collider shaped like a mesh: an imported model's mesh, or, when no model is set, whatever the
[Mesh Renderer](mesh-renderer.md) on the same object draws (so adding one to a visible object just fits it).

On static colliders and kinematic Rigidbodies it is the exact triangle surface. A dynamic Rigidbody cannot simulate a
hollow triangle surface, so there (and whenever `Convex` is on) it is the mesh's **convex hull**: the tightest convex
shape around it, as if shrink-wrapped.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Model` | `string` (asset, `.fbx`) | `""` | An imported model whose mesh to use, or `""` for the Mesh Renderer's mesh. |
| `ModelMesh` | `int` | `0` | Which of the model's meshes. |
| `Convex` | `bool` | `false` | Use the convex hull instead of the exact surface (always the case on a dynamic body). Faster, and solid inside. |
| `SourceMesh` | `MeshHandle` | | The mesh it takes its shape from. Read only. |
| `SourceVertices` | `ReadOnlyMemory<Vertex>` | | That mesh's vertices (a triangle list, local space), or empty. Read only. |

Prefer the primitive colliders where they fit: a few boxes and capsules are much cheaper than a mesh, and more
stable for things that move.

## Physics materials

A physics material is a `.physmat` file (Assets panel > right click > **Create > Physics Material**) with two
values:

| Property | Default | Description |
| --- | --- | --- |
| Friction | `0.6` | 0 is ice, 1 is rubber; more is allowed. |
| Bounciness | `0` | 0 does not bounce, 1 bounces back as fast as it came. 0 to 1. |

When two surfaces touch, their frictions are multiplied and the square root taken (ice on anything is slippery), and
the bouncier of the two wins. A Rigidbody with several colliders uses the first material among them. Colliders
without a material use the defaults in **Settings > Physics**. An edited `.physmat` applies to bodies built after the
change, such as at the next Play.

## Examples

### Building a physics object from code

```csharp
using System.Numerics;
using Mantra.Engine;

// Drops a crate with a box collider and a barrel with a cylinder collider every second while Fire is held.
public class Dropper : Component
{
    public float Interval { get; set; } = 1f;
    [Asset(".physmat")] public string BouncyMaterial { get; set; } = "";

    private float _timer;
    private int _count;

    protected override void Update()
    {
        _timer -= Time.DeltaTime;
        if (!Input.Action("Fire").IsPressed || _timer > 0f)
            return;

        _timer = Interval;
        _count++;

        GameObject crate = Scene.CreateGameObject($"Crate {_count}");
        crate.Transform.Position = Transform.Position + new Vector3(Random.Shared.NextSingle() - 0.5f, 0f, 0f);
        crate.Transform.LocalScale = new Vector3(0.8f);
        crate.AddComponent<MeshRenderer>().Mesh = BuiltinMeshes.Cube;
        crate.AddComponent<BoxCollider>();              // 1 x 1 x 1, scaled by the Transform to 0.8
        crate.AddComponent<Rigidbody>().Mass = 20f;

        // A ball that bounces: a sphere collider with a bouncy physics material.
        GameObject ball = Scene.CreateGameObject($"Ball {_count}");
        ball.Transform.Position = Transform.Position + new Vector3(0f, 1.5f, 0f);
        ball.AddComponent<MeshRenderer>().Mesh = BuiltinMeshes.Sphere;
        ball.AddComponent<SphereCollider>().Material = BouncyMaterial;
        ball.AddComponent<Rigidbody>().Mass = 0.5f;
    }
}
```

### A compound body

```csharp
using System.Numerics;
using Mantra.Engine;

// Builds a dumbbell: one Rigidbody, three colliders on children (a bar and two weights). It tumbles as one body.
public class DumbbellBuilder : Component
{
    protected override void Start()
    {
        GameObject dumbbell = Scene.CreateGameObject("Dumbbell");
        dumbbell.Transform.Position = Transform.Position;
        dumbbell.AddComponent<Rigidbody>().Mass = 10f;

        // The bar: a cylinder lying along X.
        GameObject bar = Scene.CreateGameObject("Bar", dumbbell.Transform);
        CylinderCollider barShape = bar.AddComponent<CylinderCollider>();
        barShape.Direction = Axis.X;
        barShape.Radius = 0.05f;
        barShape.Height = 1.2f;

        // The weights: spheres at each end, each with a visible sphere.
        foreach (float x in new[] { -0.6f, 0.6f })
        {
            GameObject weight = Scene.CreateGameObject("Weight", dumbbell.Transform);
            weight.Transform.LocalPosition = new Vector3(x, 0f, 0f);
            weight.Transform.LocalScale = new Vector3(0.4f);
            weight.AddComponent<MeshRenderer>().Mesh = BuiltinMeshes.Sphere;
            weight.AddComponent<SphereCollider>();
        }
    }
}
```

### Changing a shape while playing

```csharp
using System.Numerics;
using Mantra.Engine;

// Crouching: while Left Control is held, the capsule gets shorter, keeping its feet where they were.
// Put it on an object with a Capsule Collider whose feet are at the object's origin (Center Y = Height / 2).
public class Crouch : Component
{
    public float StandingHeight { get; set; } = 1.8f;
    public float CrouchingHeight { get; set; } = 1.0f;

    private CapsuleCollider? _capsule;

    protected override void Awake() => _capsule = GameObject.GetComponent<CapsuleCollider>();

    protected override void Update()
    {
        if (_capsule is null)
            return;

        float height = Input.IsKeyDown(KeyCode.LeftControl) ? CrouchingHeight : StandingHeight;
        if (height == _capsule.Height)
            return;   // only touch the shape when it changes: each change rebuilds the body

        _capsule.Height = height;
        _capsule.Center = new Vector3(0f, height / 2f, 0f);
    }
}
```
