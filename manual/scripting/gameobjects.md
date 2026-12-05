# GameObjects and components

A scene is made of **GameObjects**. A GameObject is just a name, a [Transform](../components/transform.md) (its
position in the world and its place in the hierarchy) and a list of **components** that give it behavior: a Mesh
Renderer draws it, a Rigidbody makes it fall, your scripts make it do whatever they do.

From inside a script, these properties of `Component` get you to everything else:

| Property | What it is |
| --- | --- |
| `GameObject` | The GameObject this component is attached to. |
| `Transform` | That GameObject's Transform (the same as `GameObject.Transform`). |
| `Scene` | The scene it is in: time, physics, creating and destroying objects. |
| `Enabled` | Whether this component runs. See [The script lifecycle](lifecycle.md#enabling-and-disabling). |
| `IsActiveAndEnabled` | Enabled, not destroyed, and its GameObject is active in the hierarchy. |
| `IsDestroyed` | True once the component has been destroyed. |

## Getting other components

`GetComponent<T>()` returns the first component of type `T` (or of a type derived from it) on a GameObject, or `null`
if there is none.

```csharp
using System.Numerics;
using Mantra.Engine;

// Makes its object's light flicker like a candle. Put it next to a Light.
public class Flicker : Component
{
    public float Amount { get; set; } = 0.3f;

    private Light? _light;
    private float _baseIntensity;
    private readonly Random _random = new();

    protected override void Awake()
    {
        _light = GameObject.GetComponent<Light>();
        if (_light is not null)
            _baseIntensity = _light.Intensity;
    }

    protected override void Update()
    {
        if (_light is null)
            return;   // no Light on this object: nothing to do

        float noise = (_random.NextSingle() * 2f - 1f) * Amount;
        _light.Intensity = _baseIntensity * (1f + noise);
    }
}
```

Look components up once (in `Awake` or `Start`) and keep them in a field rather than calling `GetComponent` every
frame. `GetComponent` is quick, but a field is quicker and reads better.

Other ways to ask:

<!-- fragment -->
```csharp
// Pattern matching: get it and test it in one go.
if (GameObject.GetComponent<Rigidbody>() is { } body)
    body.WakeUp();

// TryGetComponent, if you prefer that shape.
if (GameObject.TryGetComponent(out Light? light))
    light.Intensity = 0f;

// Every collider on the object, into a list you keep and reuse (no allocation).
GameObject.GetComponents(_colliders);    // List<Collider> _colliders = new();

// Every component, in order (index 0 is always the Transform).
for (int i = 0; i < GameObject.ComponentCount; i++)
    Debug.Log(GameObject.GetComponentAt(i).GetType().Name);
```

To change that order, see [Changing the order](../components/index.md#changing-the-order).

`GetComponent` asks one GameObject. To look at another object, get hold of it first: the usual way is a reference
set in the inspector.

## Referencing other objects

Give your script a public property whose type is `GameObject` or a component type. The inspector shows a slot for
it: a list of the scene's objects (in hierarchy order) to pick from, plus **None**. The reference is saved with the
scene and survives renaming and reparenting the object.

```csharp
using System.Numerics;
using Mantra.Engine;

// Opens a door when the player comes close. Pick the door and the player in the inspector's slots.
public class DoorOpener : Component
{
    public GameObject? Door { get; set; }
    public Transform? Player { get; set; }
    public float OpenDistance { get; set; } = 3f;
    public float OpenHeight { get; set; } = 2.5f;
    public float Speed { get; set; } = 2f;

    private Vector3 _closedPosition;

    protected override void Start()
    {
        if (Door is not null)
            _closedPosition = Door.Transform.Position;
    }

    protected override void Update()
    {
        if (Door is null || Player is null)
            return;

        bool near = Vector3.Distance(Player.Position, _closedPosition) < OpenDistance;
        Vector3 goal = near ? _closedPosition + new Vector3(0f, OpenHeight, 0f) : _closedPosition;

        // Move a step toward the goal, never past it.
        Vector3 current = Door.Transform.Position;
        Vector3 toGoal = goal - current;
        float step = Speed * Time.DeltaTime;
        Door.Transform.Position = toGoal.Length() <= step ? goal : current + Vector3.Normalize(toGoal) * step;
    }
}
```

A slot typed as a component (like `Transform? Player` above) lists only the objects that have that component, and
hands you the component directly. The object the script is on is left out of the list: to use your own object, use
`GameObject` and `Transform` directly. See [Inspector fields](inspector-fields.md) for everything the inspector can
show.

## Finding objects in the scene

Mantra has no `Find("Name")` or tags yet; inspector references are the intended way to connect objects. When you do
need to search, walk the hierarchy: `Scene.RootCount` and `Scene.GetRoot(i)` give the top-level objects, and each
Transform's `ChildCount` and `GetChild(i)` give its children.

```csharp
using Mantra.Engine;

// Helpers for searching a scene by name or by component. Copy them into your project as they are.
public static class SceneSearch
{
    /// <summary>The first object with this name, searching the whole hierarchy top to bottom; null if none.</summary>
    public static GameObject? FindByName(Scene scene, string name)
    {
        for (int i = 0; i < scene.RootCount; i++)
        {
            if (FindByName(scene.GetRoot(i), name) is { } found)
                return found;
        }

        return null;
    }

    /// <summary>This object or one of its descendants with this name, or null.</summary>
    public static GameObject? FindByName(Transform root, string name)
    {
        if (root.GameObject.Name == name)
            return root.GameObject;

        for (int i = 0; i < root.ChildCount; i++)
        {
            if (FindByName(root.GetChild(i), name) is { } found)
                return found;
        }

        return null;
    }

    /// <summary>Every component of type T in the scene, on active and inactive objects alike, into a list you reuse.</summary>
    public static void FindAll<T>(Scene scene, List<T> results) where T : Component
    {
        results.Clear();
        var scratch = new List<T>();

        for (int i = 0; i < scene.RootCount; i++)
            Collect(scene.GetRoot(i), results, scratch);
    }

    /// <summary>The first component of type T on this object or below it, or null.</summary>
    public static T? FindInChildren<T>(Transform root) where T : Component
    {
        if (root.GameObject.GetComponent<T>() is { } here)
            return here;

        for (int i = 0; i < root.ChildCount; i++)
        {
            if (FindInChildren<T>(root.GetChild(i)) is { } found)
                return found;
        }

        return null;
    }

    private static void Collect<T>(Transform transform, List<T> results, List<T> scratch) where T : Component
    {
        transform.GameObject.GetComponents(scratch);
        results.AddRange(scratch);

        for (int i = 0; i < transform.ChildCount; i++)
            Collect(transform.GetChild(i), results, scratch);
    }
}

// Using it: find every light once at start, then switch them all off or on with the Interact action.
public class LightSwitch : Component
{
    private readonly List<Light> _lights = new();
    private bool _on = true;

    protected override void Start()
    {
        SceneSearch.FindAll(Scene, _lights);
    }

    protected override void Update()
    {
        if (!Input.Action("Interact").WasPressedThisFrame)
            return;

        _on = !_on;
        foreach (Light light in _lights)
            light.Enabled = _on;
    }
}
```

Searching walks every object, so do it once in `Start`, not every frame.

Every GameObject also has an `Id` (a `Guid`) that is saved with the scene and never changes, and
`Scene.FindById(id)` finds an object by it instantly.

## Creating objects

`Scene.CreateGameObject(name, parent)` makes a new, active GameObject with a Transform and nothing else. Add
components to it with `AddComponent<T>()`. While the game is playing, the new components get `Awake` and `OnEnable`
right away, and `Start` before their first update.

```csharp
using System.Numerics;
using Mantra.Engine;

// Fires a ball forward each time Fire is pressed. Attach it to the camera, or to anything that faces forward.
public class BallLauncher : Component
{
    public float Speed { get; set; } = 15f;
    public float Lifetime { get; set; } = 5f;

    protected override void Update()
    {
        if (!Input.Action("Fire").WasPressedThisFrame)
            return;

        GameObject ball = Scene.CreateGameObject("Ball");
        ball.Transform.Position = Transform.Position + Transform.Forward;   // a meter in front
        ball.Transform.LocalScale = new Vector3(0.3f);

        ball.AddComponent<MeshRenderer>().Mesh = BuiltinMeshes.Sphere;
        ball.AddComponent<SphereCollider>();     // radius 0.5 fits the unit sphere; it scales with the Transform

        Rigidbody body = ball.AddComponent<Rigidbody>();
        body.Mass = 0.5f;
        body.CollisionDetection = CollisionDetection.Continuous;   // fast and small: do not tunnel through walls
        body.LinearVelocity = Transform.Forward * Speed;

        ball.AddComponent<DestroyAfter>().Seconds = Lifetime;
    }
}

// Destroys its object after a while.
public class DestroyAfter : Component
{
    public float Seconds { get; set; } = 3f;

    private float _age;

    protected override void Update()
    {
        _age += Time.DeltaTime;
        if (_age >= Seconds)
            GameObject.Destroy();
    }
}
```

Building an object in code suits simple things. For anything you would rather set up in the editor, make it a
prefab and copy it with `Scene.Instantiate`, which also copies any object of the scene: see
[Prefabs](prefabs.md#spawning-prefabs-from-a-script).

## Destroying objects and components

`GameObject.Destroy()` (the same as `Scene.Destroy(gameObject)`) destroys the object **and all its children**.
`Scene.Destroy(component)` removes one component. Neither happens at once: destruction is carried out at the end of
the frame, after every `LateUpdate`, so the object is still usable for the rest of this frame. Asking twice is
harmless. The destroyed components get `OnDisable`, then `OnDestroy`.

<!-- fragment -->
```csharp
GameObject.Destroy();                         // this object, at the end of the frame
Scene.Destroy(this);                          // just this component
if (GameObject.GetComponent<Light>() is { } light)
    Scene.Destroy(light);                     // another component
```

A Transform cannot be removed on its own: destroy its GameObject instead.

**A destroyed object is not `null`.** A reference to a destroyed object stays a normal reference. Check `IsDestroyed`
(on the GameObject or the component) when you hold references to objects that might go away:

```csharp
using System.Numerics;
using Mantra.Engine;

// Follows a target, and forgets it once it is destroyed.
public class Follower : Component
{
    public GameObject? Target { get; set; }
    public float Speed { get; set; } = 3f;

    protected override void Update()
    {
        if (Target is null)
            return;

        if (Target.IsDestroyed)
        {
            Target = null;   // it is gone; stop following
            return;
        }

        Vector3 toTarget = Target.Transform.Position - Transform.Position;
        if (toTarget.Length() > 0.1f)
            Transform.Position += Vector3.Normalize(toTarget) * Speed * Time.DeltaTime;
    }
}
```

## Active and inactive objects

`SetActive(false)` switches a GameObject off: its components stop running (they get `OnDisable`) and so do all of
its children's, though the children keep their own setting. `SetActive(true)` switches it back on.

| Property | Meaning |
| --- | --- |
| `ActiveSelf` | The object's own switch, as set by `SetActive`. |
| `ActiveInHierarchy` | Active itself and every parent is active. Only then do its components run. |

```csharp
using Mantra.Engine;

// Shows and hides a group of objects (a menu, a set of hints) with the Interact action (E, or the gamepad's left face button).
public class ToggleGroup : Component
{
    public GameObject? Group { get; set; }

    protected override void Update()
    {
        if (Group is not null && Input.Action("Interact").WasPressedThisFrame)
            Group.SetActive(!Group.ActiveSelf);
    }
}
```

An inactive object is not drawn, and its colliders and Rigidbody leave the physics world until it is active again.

## Parents and children

Every Transform can have a parent and children: move the parent and the children come along. See
[Transform](../components/transform.md#the-hierarchy) for `Parent`, `SetParent`, `GetChild` and the rest.

## Other GameObject properties

| Property | What it is |
| --- | --- |
| `Name` | The name shown in the Hierarchy. Settable. |
| `Layer` | 0 to 31. Physics uses layers to decide what collides with what and to filter raycasts. See [Collisions, triggers and raycasts](physics.md#layers). |
| `IsStatic` | Marks an object that never moves (the **Static** checkbox in the Properties panel). Only static objects are seen by the light bake ([Probe Volume and Reflection Probe](../components/probes.md)). |
| `Id` | A `Guid` saved with the scene; stays the same across saves, loads and Play. |
| `InstanceId` | A small number, unique in the scene for this session only. |
| `Scene` | The scene the object is in. |
