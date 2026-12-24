# Collisions, triggers and raycasts

Mantra simulates physics with [Jolt](https://github.com/jrouwe/JoltPhysics) at a fixed 60 steps per second. The
components that take part are [Rigidbody](../components/rigidbody.md), the [colliders](../components/colliders.md),
the [Character Controller](../components/character-controller.md) and the [joints](../components/joints.md). This page
is about what scripts do with them: react to collisions and triggers, and ask the world questions with raycasts and
overlaps.

Physics only exists while the game plays. In edit mode nothing collides and every query finds nothing.

## Collision messages

When colliders start touching, keep touching or stop touching, the engine calls these methods on the components of
**both** objects involved:

| Method | When |
| --- | --- |
| `OnCollisionEnter(Collision collision)` | Two solid colliders started touching in the last physics step. |
| `OnCollisionStay(Collision collision)` | Each physics step while they keep touching. |
| `OnCollisionExit(Collision collision)` | They stopped touching (or one was disabled or destroyed). |

Override them like any lifecycle method. They run right after the physics step, on the main thread, and only on
enabled components of active objects.

**Sleeping ends contact.** When a Rigidbody comes to rest and falls asleep, its contacts are dropped:
`OnCollisionExit` runs for what it was resting on, and `OnCollisionStay` stops, even though nothing moved. When it
wakes, `OnCollisionEnter` runs again. If a script needs to know what a body is touching at all times, turn off
**Can Sleep** on its Rigidbody.

Which objects hear about a collision: the GameObject that has the collider that was touched, and, if that collider is
carried by a Rigidbody on a parent object, the Rigidbody's GameObject too. So a script next to a Rigidbody hears about
hits on any of the colliders of its children.

```csharp
using System.Numerics;
using Mantra.Engine;

// Takes damage from hard hits. Put it on an object with a Rigidbody and a collider.
public class Breakable : Component
{
    public float Health { get; set; } = 100f;
    public float MinimumImpactSpeed { get; set; } = 3f;   // softer bumps do nothing
    public float DamagePerMeterPerSecond { get; set; } = 10f;

    protected override void OnCollisionEnter(Collision collision)
    {
        // How fast the two met, along the contact normal.
        float impactSpeed = MathF.Abs(Vector3.Dot(collision.RelativeVelocity, collision.Normal));
        if (impactSpeed < MinimumImpactSpeed)
            return;

        Health -= (impactSpeed - MinimumImpactSpeed) * DamagePerMeterPerSecond;
        if (Health <= 0f)
            GameObject.Destroy();
    }
}
```

### The Collision object

| Member | What it is |
| --- | --- |
| `Collider` | The other collider. |
| `GameObject`, `Transform` | The other collider's GameObject and Transform. |
| `Rigidbody` | The other object's Rigidbody, or `null` if it is static. |
| `ThisCollider` | Which of *this* object's colliders was touched (useful when a Rigidbody has several). |
| `Normal` | The contact normal, pointing from the other object toward this one (up, for something landing on a floor). |
| `RelativeVelocity` | The other object's velocity minus this one's where they touch, in m/s. |
| `Depth` | How far the two overlap, in meters. |
| `Contacts`, `ContactCount` | The contact points in world space (up to 4). None on Exit. |
| `Point` | The middle of the contact points (`Vector3.Zero` on Exit). |

```csharp
using System.Numerics;
using Mantra.Engine;

// Knows whether it is standing on something: tracks the floor-like surfaces it touches.
// Put it on an object with a Rigidbody.
public class GroundCheck : Component
{
    public float MaxSlopeDegrees { get; set; } = 45f;

    public bool IsGrounded => _floors.Count > 0;

    private readonly HashSet<Collider> _floors = new();

    protected override void Awake()
    {
        // A sleeping body's contacts end (OnCollisionExit), which would read as "in the air". Keep it awake.
        if (GameObject.GetComponent<Rigidbody>() is { } body)
            body.CanSleep = false;
    }

    protected override void OnCollisionEnter(Collision collision)
    {
        // The normal points toward us: straight up for a flat floor under us.
        float cos = Vector3.Dot(collision.Normal, Vector3.UnitY);
        float slope = MathF.Acos(Math.Clamp(cos, -1f, 1f)) * 180f / MathF.PI;

        if (slope <= MaxSlopeDegrees)
            _floors.Add(collision.Collider);
    }

    protected override void OnCollisionExit(Collision collision)
    {
        // Exit has no contact normal, so forget the collider whatever it was.
        _floors.Remove(collision.Collider);
    }
}
```

## Triggers

A collider with **Is Trigger** on is not solid: things pass through it, and scripts hear what is inside.

| Method | When |
| --- | --- |
| `OnTriggerEnter(Collider other)` | A collider entered a trigger. |
| `OnTriggerStay(Collider other)` | Each physics step while it stays inside. |
| `OnTriggerExit(Collider other)` | It left (or one of them was disabled or destroyed). |

Both sides get the call: the trigger's object (with `other` being what came in) and the object that came in (with
`other` being the trigger). A static trigger (no Rigidbody) notices moving bodies and character controllers; a trigger
on a Rigidbody also notices static colliders.

```csharp
using Mantra.Engine;

// A pickup: when the player walks into its trigger, it adds to their score and disappears.
// Put it on an object with a collider that has Is Trigger on. Pick the player in the inspector.
public class Coin : Component
{
    public GameObject? Player { get; set; }
    public int Value { get; set; } = 1;

    protected override void OnTriggerEnter(Collider other)
    {
        // The player may be made of several objects: compare against the Rigidbody's object too.
        GameObject who = other.AttachedRigidbody?.GameObject ?? other.GameObject;
        if (Player is null || who != Player)
            return;

        if (Player.GetComponent<Score>() is { } score)
            score.Points += Value;

        GameObject.Destroy();
    }
}

public class Score : Component
{
    public int Points { get; set; }
}
```

```csharp
using System.Numerics;
using Mantra.Engine;

// A zone that pushes every Rigidbody inside it upward, like a fan or an updraft.
public class Updraft : Component
{
    public float Strength { get; set; } = 15f;   // m/s² of upward acceleration

    protected override void OnTriggerStay(Collider other)
    {
        other.AttachedRigidbody?.AddForce(new Vector3(0f, Strength, 0f), ForceMode.Acceleration);
    }
}
```

`OnTriggerStay` and `OnCollisionStay` run every physics step for every pair touching, so keep them light. A
component that does not override the Stay methods costs nothing for them.

## Joint breaks

`OnJointBreak(Joint joint)` runs on the components of an object whose [joint](../components/joints.md) broke (it was
pulled harder than its Break Force or Break Torque). The joint is destroyed right after.

## Raycasts and other queries

`Scene.Physics` answers questions about the world as of the last physics step:

<!-- fragment -->
```csharp
// The nearest thing straight down from 1 m above us, at most 5 m away.
if (Scene.Physics.Raycast(Transform.Position + Vector3.UnitY, -Vector3.UnitY, out RaycastHit hit, 5f))
{
    Vector3 point = hit.Point;          // where it hit, in world space
    Vector3 normal = hit.Normal;        // the surface's normal there
    float distance = hit.Distance;      // how far along the ray
    GameObject what = hit.GameObject;   // also hit.Collider, hit.Rigidbody, hit.Transform
}
```

`hit.TextureCoord` is the texture coordinate of the hit object's own mesh there ((0, 0) is a texture's top-left,
(1, 1) its bottom-right), worked out from its Mesh Renderer's triangles when you ask for it, or `null` when the object
has no Mesh Renderer or the ray misses its mesh. Use it to paint on a surface, place a decal, or find the pixel of a
screen that was hit. Clicks on [UI drawn onto a screen](../components/render-textures.md#ui-on-a-screen) use it.

| Method | What it answers |
| --- | --- |
| `Raycast(origin, direction, out hit, maxDistance, layers, triggers)` | The nearest collider along a ray. |
| `Raycast(origin, direction, maxDistance, layers, triggers)` | Whether the ray hits anything at all. |
| `RaycastAll(origin, direction, ...)` | Every collider along the ray, nearest first. |
| `SphereCast(origin, radius, direction, out hit, ...)` | The first thing a sphere moving along a line would touch. |
| `BoxCast(center, halfExtents, orientation, direction, out hit, ...)` | The same for a box. |
| `CapsuleCast(point1, point2, radius, direction, out hit, ...)` | The same for a capsule (the centers of its end spheres, and its radius). |
| `SphereCastAll`, `BoxCastAll`, `CapsuleCastAll` | Every collider the moving shape touches, each once, nearest first. |
| `OverlapSphere(center, radius, ...)` | Every collider touching a sphere. |
| `OverlapBox(center, halfExtents, orientation, ...)` | Every collider touching a box. |
| `OverlapCapsule(point1, point2, radius, results, ...)` | Every collider touching a capsule. |
| `CheckSphere(center, radius, ...)` | Whether anything touches the sphere ("is there room here?"). |

Every query takes the same optional last arguments:

- `layers`: a `LayerMask` of the layers to hit. By default every layer but **Ignore Raycast**.
- `triggers`: `QueryTriggers.Ignore` (the default) skips trigger colliders, `QueryTriggers.Collide` hits them.
- `ignore`: a GameObject to pass through, with all its children. See [below](#queries-that-start-at-an-object).

A ray that starts inside a collider does not hit that collider. The `direction` does not need to be normalized.

```csharp
using System.Numerics;
using Mantra.Engine;

// A laser sight: finds what the object is pointing at, and moves a marker object there.
public class LaserSight : Component
{
    public float Range { get; set; } = 50f;
    public Transform? Marker { get; set; }

    public string PointingAt { get; set; } = "";   // shown in the inspector while playing

    protected override void Update()
    {
        if (Scene.Physics.Raycast(Transform.Position, Transform.Forward, out RaycastHit hit, Range))
        {
            PointingAt = hit.GameObject.Name;
            if (Marker is not null)
                Marker.Position = hit.Point + hit.Normal * 0.01f;   // just off the surface
        }
        else
        {
            PointingAt = "";
            if (Marker is not null)
                Marker.Position = Transform.Position + Transform.Forward * Range;
        }
    }
}
```

### Queries that start at an object

A sphere, box or capsule that starts out touching a collider can hit it right away, at distance 0. So when a character
feels for the ground from its own middle, the first thing in the way is often the character itself. Pass the character
as `ignore`, and the query goes through it and everything under it (hands, a carried item) as if they weren't there:

```csharp
using System.Numerics;
using Mantra.Engine;

// Feels how far the ground is under four points of a body. Put it on the character.
public class GroundFeeler : Component
{
    public float Radius { get; set; } = 0.1f;
    public float Reach { get; set; } = 2f;
    public Vector2 HalfSize { get; set; } = new(0.2f, 0.6f);   // how far the points are to the side and ahead

    public float Nearest { get; set; }   // shown in the inspector while playing

    protected override void FixedUpdate()
    {
        Nearest = Reach;
        for (int i = 0; i < 4; i++)
        {
            float side = i % 2 == 0 ? -HalfSize.X : HalfSize.X;
            float ahead = i < 2 ? -HalfSize.Y : HalfSize.Y;
            Vector3 from = Transform.Position + Transform.Right * side + Transform.Forward * ahead;

            if (Scene.Physics.SphereCast(from, Radius, -Vector3.UnitY, out RaycastHit hit, Reach, ignore: GameObject))
                Nearest = MathF.Min(Nearest, hit.Distance);
        }
    }
}
```

This is also cheaper than collecting every hit and skipping the character's own. To leave out many objects at once, put
them on a [layer](#layers) and use `layers`.

### Queries without garbage

The forms that return one hit allocate nothing. The shapes they cast are kept and used again, so casting the same few
sizes over and over, hundreds of times a frame, is fine.

The forms that return arrays (`RaycastAll`, `SphereCastAll`, `OverlapSphere` and the like without a `results` argument)
allocate a new array each call. For queries every frame, pass a `Span` you keep instead, and use the count it returns:

```csharp
using System.Numerics;
using Mantra.Engine;

// An explosion: when Fire is pressed, pushes away every Rigidbody within its radius, harder up close.
public class Explosion : Component
{
    public float Radius { get; set; } = 5f;
    public float Force { get; set; } = 20f;    // m/s at the center

    private readonly Collider[] _hits = new Collider[64];
    private readonly HashSet<Rigidbody> _pushed = new();

    protected override void Update()
    {
        if (!Input.Action("Fire").WasPressedThisFrame)
            return;

        Vector3 center = Transform.Position;
        int count = Scene.Physics.OverlapSphere(center, Radius, _hits);

        _pushed.Clear();
        for (int i = 0; i < count; i++)
        {
            // A Rigidbody with several colliders shows up once per collider: push it once.
            if (_hits[i].AttachedRigidbody is not { } body || !_pushed.Add(body))
                continue;

            Vector3 away = body.Position - center;
            float distance = away.Length();
            float falloff = 1f - Math.Clamp(distance / Radius, 0f, 1f);
            Vector3 direction = distance > 1e-4f ? away / distance : Vector3.UnitY;

            body.AddForce((direction + Vector3.UnitY * 0.5f) * Force * falloff, ForceMode.VelocityChange);
        }

        Array.Clear(_hits, 0, count);   // do not keep colliders alive through the array
    }
}
```

## Layers

Every GameObject has a `Layer`, 0 to 31. The project's **Settings > Physics** names the layers and sets which pairs of
layers collide (the collision matrix). Layer 0 is **Default** and layer 1 is **Ignore Raycast**, which queries skip unless
asked.

`LayerMask` picks layers for queries:

<!-- fragment -->
```csharp
LayerMask enemies = LayerMask.GetMask("Enemies");                    // by name, from the project's settings
LayerMask solid = LayerMask.GetMask("Default", "Walls");
LayerMask all = LayerMask.Everything;
LayerMask none = LayerMask.Nothing;
LayerMask notPlayer = new(~(1u << LayerMask.NameToLayer("Player"))); // every layer but one
bool hasWalls = solid.Contains(LayerMask.NameToLayer("Walls"));

GameObject.Layer = LayerMask.NameToLayer("Enemies");                  // move an object to a layer
string name = LayerMask.LayerToName(GameObject.Layer);
```

```csharp
using System.Numerics;
using Mantra.Engine;

// Can this enemy see the player? Walls block the view; other enemies do not.
public class LineOfSight : Component
{
    public Transform? Player { get; set; }
    public float ViewDistance { get; set; } = 20f;

    public bool CanSeePlayer { get; set; }

    protected override void Update()
    {
        if (Player is null)
            return;

        Vector3 eye = Transform.Position + new Vector3(0f, 1.6f, 0f);
        Vector3 toPlayer = Player.Position - eye;
        float distance = toPlayer.Length();

        if (distance > ViewDistance)
        {
            CanSeePlayer = false;
            return;
        }

        // Only walls (the Default layer here) can block the view.
        LayerMask blockers = LayerMask.GetMask("Default");
        CanSeePlayer = !Scene.Physics.Raycast(eye, toPlayer, distance, blockers);
    }
}
```

## Gravity and settings

`Scene.Physics.Gravity` is the acceleration on every dynamic body (times its Rigidbody's `GravityScale`), in m/s²;
`(0, -9.81, 0)` by default. Scripts can change it while playing:

<!-- fragment -->
```csharp
Scene.Physics.Gravity = new Vector3(0f, -1.62f, 0f);   // the Moon
```

The project's default gravity, default friction and bounciness, solver accuracy, layer names and collision matrix are
in **Settings > Physics** (`ProjectSettings/Physics.json`), applied at each Play. `Scene.Physics.BodyCount` and
`ActiveBodyCount` tell how many bodies are in the simulation, and how many are awake.
