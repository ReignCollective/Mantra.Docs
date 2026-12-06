# Data assets

A **data asset** is a file of your own values, shaped by a script. Use one for anything a game reads but no single
object owns: an enemy's stats, a table of stages, the names of places, difficulty settings that several objects
share. You edit it in the Properties panel like a component, and components point at it with a field.

## Making a data asset type

Write a class that extends `DataAsset` and give it fields, like a component:

```csharp
using System.Collections.Generic;
using System.Numerics;
using Mantra.Engine;

public class EnemyStats : DataAsset
{
    public float Speed { get; set; } = 3f;
    public int Health { get; set; } = 10;
    [Color] public Vector3 Tint { get; set; } = new(0.4f, 0.8f, 0.3f);
    public List<string> Drops { get; set; } = new() { "Coin" };
}
```

Once the script compiles, right-click a folder in the Assets panel and choose **Create > Data Asset > Enemy Stats**.
The new file (`.data`) starts with the values your class sets. Click it to edit it in the Properties panel: every
change is saved to the file at once, and Edit > Undo takes it back.

The same rules as for components decide which members are saved and shown (see
[Inspector fields](inspector-fields.md)): public fields and properties, `[SerializeField]` private fields, lists and
arrays, and attributes such as `[Color]`, `[Range]` and `[Asset]`. A data asset belongs to no scene, so it cannot
hold references to objects or components; fields of those types are left out. It can point at other data assets.

A data asset class needs a constructor without parameters (a class with no constructor has one).

## Using one from a component

A field whose type is your data asset class shows a slot in the inspector. Pick a file from its list, or drag one
from the Assets panel onto it. The slot lists only files of that type.

```csharp
using Mantra.Engine;

public class Enemy : Component
{
    public EnemyStats? Stats { get; set; }

    private int _health;

    protected override void Start()
    {
        _health = Stats?.Health ?? 1;
        if (Stats is not null && GameObject.GetComponent<MeshRenderer>() is { } renderer)
            renderer.Tint = Stats.Tint;
    }

    protected override void Update()
    {
        if (Stats is not null)
            Transform.Translate(new System.Numerics.Vector3(0f, 0f, Stats.Speed * Time.DeltaTime));
    }

    public void Hit(int damage)
    {
        _health -= damage;
        if (_health <= 0)
            GameObject.Destroy();
    }
}

public class EnemyStats : DataAsset
{
    public float Speed { get; set; } = 3f;
    public int Health { get; set; } = 10;
    [Color] public System.Numerics.Vector3 Tint { get; set; } = new(0.4f, 0.8f, 0.3f);
}
```

A list of them works too: `public List<EnemyStats> Waves { get; set; } = new();`.

## Loading one from code

`DataAsset.Load<T>` takes a path from the Assets folder:

```csharp
using Mantra.Engine;

public class Difficulty : Component
{
    protected override void Start()
    {
        Settings? settings = DataAsset.Load<Settings>("Data/Hard.data");
        if (settings is null)
            return;   // missing, or not a Settings: a warning is in the Console

        Debug.Log($"{settings.Name}: enemies x{settings.EnemyCount}");
    }
}

public class Settings : DataAsset
{
    public int EnemyCount { get; set; } = 5;
}
```

`Name` is the file's name without its extension.

A built game ships only the files its scenes use. A data asset that only code loads by its path is not among them:
add it, or its folder, to **Always Include** in the Build panel (see
[Building your game](../editor/building.md#always-include)).

## Shared while the game runs

Every reference to one file gets the **same object**. If a script changes a value while the game runs, every other
user of that data asset sees the change. Changes made while playing are not saved: each Play starts again from the
file. If you want per-object values, copy them out of the data asset in `Start`, as `Enemy` does with its health.

Editing a data asset in the Properties panel while the game plays updates the running game at once, which is handy for
tuning.
