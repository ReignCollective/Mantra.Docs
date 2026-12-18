# Inspector fields

Some of a script's values are **saved with the scene** and **shown in the Properties panel**, where you can edit them.
The two always go together: a value is shown exactly when it is saved. This page covers which values those are, what
types work, and the attributes that change how they look.

## What is saved and shown

| Member | Saved and shown? |
| --- | --- |
| A public property with a public getter and a public setter: `public float Speed { get; set; }` | Yes |
| A public field: `public float Speed;` | Yes |
| A private or protected field marked `[SerializeField]` | Yes |
| A property without a public setter, a computed property, a `readonly` field, a `const` | No |
| A private field without `[SerializeField]` | No |
| Anything marked `[DontSerialize]` (or `[NonSerialized]` on a field) | No |
| Anything marked `[Hidden]` | Saved, but not shown |
| A member whose type is not in the table below | No |

Properties are the usual choice: they are what the built-in components use, and they let you check a value when it is
set. The default value comes from the initializer.

```csharp
using System.Numerics;
using Mantra.Engine;

public class Enemy : Component
{
    // Shown and saved.
    public float Health { get; set; } = 100f;
    public float MoveSpeed;                       // public fields work too
    [SerializeField] private int _scoreValue = 10;

    // A property that keeps its value in range.
    private float _attackRange = 2f;
    public float AttackRange
    {
        get => _attackRange;
        set => _attackRange = Math.Clamp(value, 0.5f, 20f);
    }

    // Not shown, not saved.
    public bool IsDead => Health <= 0f;           // no setter
    public Vector3 LastSeenPlayerAt { get; private set; }   // the setter is private
    [DontSerialize] public float DebugTimer { get; set; }   // opted out

    public int ScoreValue => _scoreValue;
}
```

A number field shows what the component actually keeps. If a setter clamps or rounds, as `AttackRange` does above,
dragging the label, typing or pressing Up and Down stops at the setter's limits, and the field never shows a value the
property refused. Typed text is left alone while you type, and turns into the kept value when you press Enter or click
elsewhere.

The label is the member's name with spaces before capitals: `MoveSpeed` shows as **Move Speed**. A field named
`_scoreValue` shows as **_score Value**, so prefer properties, or give the field a clean saved name with
`[SerializeField(Name = "ScoreValue")]`.

## Supported types

| Type | How the inspector shows it |
| --- | --- |
| `bool` | A checkbox |
| `int`, `long`, `byte`, `float`, `double` | A number field (drag its label to scrub) |
| `string` | A text field |
| `string` marked `[TextArea]` | A taller box where Enter starts a new line |
| An `enum` | A dropdown of its values |
| `Vector2`, `Vector3` | Two or three number fields |
| `Vector3` marked `[Color]` | A color swatch and picker (linear RGB) |
| `Vector4` marked `[Color]` | A color swatch and picker with alpha (linear RGB, alpha in W) |
| A number marked `[Range(min, max)]` | A slider with a number field, both kept between min and max |
| An `int` marked `[Choices(...)]` | A dropdown of just those values |
| `string` marked `[Asset(".ext")]` | A list of the project's files with that extension |
| `SceneReference` | A slot for a scene file: drag one from the Assets panel, or pick it from a list. See [Scenes and the world](scenes.md#scene-fields) |
| `GameObject` | A list of the scene's objects, then the project's prefabs, to pick from |
| A component type (`Light`, `Rigidbody`, one of your scripts) | A list of the objects that have one |
| A data asset type (one of your `DataAsset` classes) | A slot for data asset files of that type. See [Data assets](data-assets.md) |
| `UIEvent`, `UIEvent<T>` | A list of calls, like a button's On Click: each picks an object and a method or property on it. See [UI controls](../components/ui-controls.md#making-something-happen-on-click) |
| An array (`T[]`) or list (`List<T>`) of the types above | A count with - and + buttons, then one row per element. See [Lists and arrays](#lists-and-arrays) |
| `Quaternion`, `MeshHandle`, and lists of `UIEvent`, `Quaternion` or `MeshHandle` | Saved, and listed read-only: set them from code |

`[Flags]` enums are saved but shown read-only.

## Lists and arrays

A property that is an array (`T[]`) or a list (`List<T>`) shows its element count, then one row per element. Each
row gets the same control a single property of that type would: a text field for a `string`, a swatch for a
`[Color]` `Vector3`, an object slot for a `GameObject`, and so on.

- **+** adds an element at the end, a copy of the last one (or the type's default value when the list is empty).
- **-** removes the last element.
- Typing a new count grows or shrinks the list the same way.

Attributes on the property apply to every element: `[Color]` makes each `Vector3` a swatch, `[Range]` gives each
number a slider, and `[Asset(".ext")]` makes each `string` a file picker. Each change is one step for undo, and a
prefab copy records it as one override of the whole list.

```csharp
using System.Collections.Generic;
using System.Numerics;
using Mantra.Engine;

// Lights up the next spawn point every few seconds, in the colors set in the inspector.
public class SpawnCycle : Component
{
    public List<GameObject> SpawnPoints { get; set; } = new();
    [Color] public List<Vector3> Colors { get; set; } = new() { new Vector3(1f, 0.3f, 0.3f) };
    [Range(0.5f, 10f)] public float[] Delays { get; set; } = { 2f };

    private int _next;
    private float _timer;

    protected override void Update()
    {
        if (SpawnPoints.Count == 0)
            return;

        _timer += Time.DeltaTime;
        float delay = Delays.Length > 0 ? Delays[_next % Delays.Length] : 2f;
        if (_timer < delay)
            return;

        _timer = 0f;
        GameObject point = SpawnPoints[_next % SpawnPoints.Count];
        if (point.GetComponent<MeshRenderer>() is { } renderer && Colors.Count > 0)
            renderer.Tint = Colors[_next % Colors.Count];
        _next++;
    }
}
```

The inspector shows up to 200 rows; a longer list says how many more there are, and you set those from code.

## References to objects and components

A `GameObject` or component property holds a reference to something else in the same scene. In the inspector, pick
the object from the slot's list (it lists only objects that have the right component, and leaves out the script's own
object). The reference is saved by the object's ID, so renaming or moving the object does not break it, and when the
game plays it points at the play copy of that object.

You can also drag an object from the Hierarchy onto a slot. A `GameObject` slot also takes a **prefab**, dragged from
the Assets panel or picked from the list; it is saved by the prefab's ID, and a script copies it into the scene with
`Scene.Instantiate`. See [Prefabs](prefabs.md#spawning-prefabs-from-a-script).

Right-click a slot to see what it holds in the Properties panel, or to find it in the Hierarchy or the Assets panel.
See [Reference slots](../editor/reference-slots.md).

```csharp
using Mantra.Engine;

// Turns on a light when a switch object is close to the player. Pick all three in the inspector.
public class ProximitySwitch : Component
{
    public Transform? Player { get; set; }
    public Light? Lamp { get; set; }
    public float Distance { get; set; } = 2f;

    protected override void Update()
    {
        if (Player is null || Lamp is null)
            return;

        float distance = System.Numerics.Vector3.Distance(Player.Position, Transform.Position);
        Lamp.Enabled = distance < Distance;
    }
}
```

A reference to an object that is later destroyed is not `null`: check `IsDestroyed`. See
[GameObjects and components](gameobjects.md#destroying-objects-and-components).

## Attributes

All of these live in `Mantra.Engine`. Apart from `[SerializeField]` and `[DontSerialize]`, they change only how the
inspector shows a value, never how it is saved.

| Attribute | Use it on | What it does |
| --- | --- | --- |
| `[SerializeField]` | A private or protected field | Saves and shows it. `Name = "..."` saves (and labels) it under another name. |
| `[DontSerialize]` | A public field or property | Keeps it out of the scene file, and so out of the inspector: it starts at its default each time the scene loads. |
| `[Hidden]` | Any saved member | Keeps it out of the inspector only: it is still saved and loaded. |
| `[Color]` | A `Vector3` or `Vector4` | Edits it with a color picker. The value is linear RGB, 0 to 1 per channel (a `Vector4` has alpha in W). |
| `[Range(0f, 1f)]` | A number | Edits it with a slider between the two values. Scripts can still set any value. |
| `[Choices(0, 128, 256)]` | An `int` | Edits it with a dropdown of only these values. Add `[ChoiceLabel(0, "Auto")]` to show a value as text instead of the number. Scripts can still set any value: snap it in the setter if only these are valid. |
| `[Asset(".mat")]` | A `string` | Picks a file of the project with that extension (`.mat`, `.physmat`, `.fbx`, `.png`, `.hdr`, `.scene`...). |
| `[Advanced]` | Any shown member | Moves it under a collapsed **Advanced** foldout at the end of the component, or at the end of its group. |
| `[Label("Text")]` | Any shown member | Shows it under this label instead of its name split into words. Scripts still use the name. |
| `[Group("Name")]` | Any shown member | Puts it under a foldout called **Name**, with the other members of that group, where the group's first member is. `"Outer/Inner"` nests one foldout in another. `Closed = true` makes the group start closed. The rows inside a foldout are indented one step from its header. |
| `[ShowWhen("Other", value)]` | Any shown member | Shows it only while the member named `Other` equals `value`. Give several values (`[ShowWhen("Other", a, b)]`) to show it for any of them, and several `[ShowWhen]` to need all of them. A group whose members are all hidden this way hides too. The row is indented one step, under the member it depends on. |
| `[Indent]` | Any shown member | Indents its row one step (`[Indent(2)]` for two) under the row above, for a setting that belongs to another one. It adds to the indent a foldout or `[ShowWhen]` already gives. |
| `[ToolTip("Text")]` | Any shown member | Shows the text when the pointer rests on the member's row: what it does, or the unit it is measured in. `\n` starts a new line. `[ToolTip("Text", "Other", a, b)]` shows it only while the member named `Other` equals `a` or `b`; give several and the first that holds is shown, with a plain `[ToolTip("Text")]` as the fallback (also used while several selected objects disagree on `Other`). |

The inspector remembers which foldouts are open, per component type.

An indented row moves only its label in: the label column gets narrower, so every control still starts at the same
place and the values line up down the component.

```csharp
using System.Numerics;
using Mantra.Engine;

public enum PatrolMode { PingPong, Loop, Random }

// A patrol that uses every inspector attribute.
public class Guard : Component
{
    public PatrolMode Mode { get; set; } = PatrolMode.PingPong;

    // Only meaningful for Random, so only shown then.
    [ShowWhen(nameof(Mode), PatrolMode.Random)]
    public int RandomSeed { get; set; } = 1;

    // Only for the modes that turn around at the ends, with a tooltip that follows the mode (the way a
    // light's Intensity names its unit for the light's type).
    [ShowWhen(nameof(Mode), PatrolMode.PingPong, PatrolMode.Random)]
    [ToolTip("Seconds to wait at each end before turning back.", nameof(Mode), PatrolMode.PingPong)]
    [ToolTip("Seconds to wait at each end before picking the next waypoint.", nameof(Mode), PatrolMode.Random)]
    public float PauseAtEnds { get; set; } = 1f;

    // Grouped under a "Hearing" foldout; the range only while hearing is on.
    [Group("Hearing")]
    public bool CanHear { get; set; } = true;

    [Group("Hearing"), ShowWhen(nameof(CanHear), true), Label("Range")]
    [ToolTip("How far away the guard hears footsteps, in meters.")]
    public float HearingRange { get; set; } = 12f;

    // A color picker; the value is linear RGB.
    [Color]
    public Vector3 AlertColor { get; set; } = new(1f, 0.2f, 0.1f);

    // A material file from the project, used when the guard is alerted.
    [Asset(".mat")]
    public string AlertMaterial { get; set; } = "";

    // Rarely changed: tucked under Advanced.
    [Advanced]
    public float ReactionTime { get; set; } = 0.3f;

    [Advanced]
    public bool DrawDebugPath { get; set; }

    // Belongs to the toggle above, so its row is indented under it.
    [Advanced, Indent, Color]
    public Vector3 DebugPathColor { get; set; } = new(0f, 1f, 0f);

    // A dropdown of fixed values: Off, 2, 4 or 8. The setter snaps anything else a script sets.
    private int _waypointCount = 4;
    [Choices(0, 2, 4, 8), ChoiceLabel(0, "Off")]
    public int WaypointCount
    {
        get => _waypointCount;
        set => _waypointCount = value <= 0 ? 0 : value <= 2 ? 2 : value <= 4 ? 4 : 8;
    }
}
```

## Asset references

A `string` marked `[Asset(".ext")]` holds a reference to a file in the project's `Assets` folder. The inspector lists
the files with that extension. The value it stores is the asset's ID (from the file's `.meta`), so renaming or moving
the file keeps the reference working. You can also set a path relative to `Assets`, with `/` separators, from code:
`"Materials/Gold.mat"`.

The built-in components take references the same way: `MeshRenderer.Material`, `MeshRenderer.Model`,
`Collider.Material`. So a script can swap a material by copying one reference into another:

```csharp
using Mantra.Engine;

// Swaps its object's material while the Fire action is held. Pick both materials in the inspector.
public class MaterialSwap : Component
{
    [Asset(".mat")] public string Normal { get; set; } = "";
    [Asset(".mat")] public string Highlighted { get; set; } = "";

    private MeshRenderer? _renderer;

    protected override void Awake() => _renderer = GameObject.GetComponent<MeshRenderer>();

    protected override void Update()
    {
        if (_renderer is not null)
            _renderer.Material = Input.Action("Fire").IsPressed ? Highlighted : Normal;
    }
}
```

### Hidden or not saved?

Both `[Hidden]` and `[DontSerialize]` keep a member out of the inspector. The difference is whether it is saved:

- Use **`[DontSerialize]`** for state that only matters while the game runs: a timer, a cached lookup, the current
  target. It starts from its initializer every time the scene loads, and in each Play.
- Use **`[Hidden]`** for a value that must be kept with the scene but that nobody should edit by hand, such as a seed
  or an ID a script generated once.

```csharp
using Mantra.Engine;

public class Spawner : Component
{
    [Hidden] public int Seed { get; set; }               // saved; a script picks it once
    [DontSerialize] public float Cooldown { get; set; }  // not saved: starts at 0 on every load

    protected override void Start()
    {
        if (Seed == 0)
            Seed = System.Random.Shared.Next(1, int.MaxValue);
    }

    protected override void Update()
    {
        Cooldown -= Time.DeltaTime;
    }
}
```

## Values while playing

When you press Play, the editor copies the scene by saving it to data and loading the copy. So in play mode **only
saved values are copied**: a private field without `[SerializeField]`, or a `[DontSerialize]` property, starts at its
initializer's value in the play copy, whatever it was in the edit scene. Set such values in `Awake` or `Start`.

Changes made while playing, in the inspector or by scripts, are thrown away at Stop.

The inspector follows values that scripts change while playing, so a public property doubles as a way to watch a
value: set it from code and watch it in the Properties panel.
