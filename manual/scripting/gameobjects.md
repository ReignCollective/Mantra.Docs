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

Inspector references are the best way to connect objects: they survive renames and show up in the inspector. When
you do need to search, scripts can find objects by name and components by type.

| Call | What it finds |
| --- | --- |
| `Scene.Find("Board/Tiles/Tile 3")` | An object by its Hierarchy path, starting at a root object. |
| `Transform.Find("Arm/Hand")` | A child (or a child's child, with slashes) by name. |
| `Transform.FindDeep("Hand")` | The first object with that name anywhere below, nearest first. |
| `GameObject.GetComponentInChildren<T>()` | The first `T` on the object or anything below it. |
| `GameObject.GetComponentsInChildren<T>()` | Every `T` on the object and below it, in Hierarchy order. |
| `GameObject.GetComponentInParent<T>()` | The first `T` on the object or above it, nearest first. |
| `Scene.FindComponent<T>()` | The first `T` in the scene. |
| `Scene.FindComponents<T>()` | Every `T` in the scene. |
| `Scene.World.Find(...)`, `Scene.World.FindComponent<T>()`, `Scene.World.FindComponents<T>()` | The same, across every loaded scene (see [Scenes and the world](scenes.md)). |

The component searches skip inactive objects unless you pass `includeInactive: true`. Each list-returning call also
has a version that fills a list you pass in (cleared first), so a search that repeats does not allocate:
`GetComponentsInChildren(list)`, `Scene.FindComponents(list)`.

```csharp
using Mantra.Engine;

// Finds every light once at start, then switches them all off or on with the Interact action.
public class LightSwitch : Component
{
    private readonly List<Light> _lights = new();
    private bool _on = true;

    protected override void Start()
    {
        Scene.FindComponents(_lights, includeInactive: true);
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

Looking things up by name keeps a script short when an object has many parts:

```csharp
using Mantra.Engine;

// A door built from parts: it finds its hinge and handle by name instead of needing a slot for each.
public class Door : Component
{
    private Transform? _hinge;
    private Light? _handleGlow;

    protected override void Start()
    {
        _hinge = Transform.Find("Hinge");
        _handleGlow = Transform.Find("Hinge/Handle")?.GameObject.GetComponentInChildren<Light>();

        if (_hinge is null)
            Debug.LogWarning("The door has no child called Hinge.", this);
    }

    public void Open()
    {
        if (_hinge is not null)
            Tween.RotateLocal(_hinge, Rotations.AngleAxis(-100f, System.Numerics.Vector3.UnitY), 0.6f, Ease.OutBack);
        if (_handleGlow is not null)
            _handleGlow.Enabled = false;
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
| `IsStatic` | Marks an object that never moves (the **Static** checkbox in the Properties panel). Only static objects are seen by the light bake ([Probe Volume and Reflection Probe](../components/probes.md)), and the renderer keeps them in a tree so big scenes draw faster. A static object can still be moved, but each move while playing costs extra and the Console warns once per object. Changing `IsStatic` makes every view rebuild its list of draws, so don't change it every frame. See [Big scenes and performance](../editor/big-scenes.md#static). |
| `DontSave` | Leaves the object and everything under it out when the scene or a prefab is saved (see below). Not saved itself. |
| `Id` | A `Guid` saved with the scene; stays the same across saves, loads and Play. |
| `InstanceId` | A small number, unique in the scene for this session only. |
| `Scene` | The scene the object is in. |

### Objects a script makes: DontSave

A component that builds objects as it runs, such as a generator that makes a tree's branches in `Start`, should mark
them `DontSave`. Otherwise saving the scene in the editor writes them into the file, without the meshes the script
made for them, and every Play and save adds more. A mesh a script made (`MeshData`) only lasts until the editor or
game closes, so a scene or prefab file never keeps it: it's saved as None, and the Console says how many were left
out. To show such objects in the editor as soon as the scene opens, a plugin builds them in its Editor part's
[`SceneOpened`](writing-plugins.md#objects-a-component-builds-in-the-editor). Marked objects show in grey in the Hierarchy. Pressing **Play**
starts from the scene as it would be saved, so the script makes them again there.

```csharp
using Mantra.Engine;

public class BranchMaker : Component
{
    public int Branches { get; set; } = 6;

    protected override void Start()
    {
        for (int i = 0; i < Branches; i++)
        {
            GameObject branch = Scene.CreateGameObject("Branch " + (i + 1), Transform);
            branch.DontSave = true;   // made again every time the scene starts
        }
    }
}
```

Everything else treats them like any other object: Duplicate, `Instantiate` and undo copy them.
