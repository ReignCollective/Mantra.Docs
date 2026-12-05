# Scripting overview

Everything that happens in a Mantra game, beyond what the built-in components already do, is written as C# scripts.
A script is a class that derives from `Component`. You attach it to a GameObject in a scene, exactly like the built-in
components (a Light, a Rigidbody), and the engine calls its methods while the game plays.

```csharp
using System.Numerics;
using Mantra.Engine;

// Bobs its object up and down. Attach it to anything.
public class Bobber : Component
{
    public float Height { get; set; } = 0.25f;    // shown in the inspector
    public float Speed { get; set; } = 2f;

    private Vector3 _start;

    protected override void Start()
    {
        _start = Transform.Position;
    }

    protected override void Update()
    {
        float offset = MathF.Sin(Time.ElapsedTime * Speed) * Height;
        Transform.Position = _start + new Vector3(0f, offset, 0f);
    }
}
```

## Where scripts live

A game project is a folder:

```
MyGame/
    Assets/           scenes, scripts, materials, textures, models
    ProjectSettings/  input actions, time, physics and display settings
    Library/          caches the editor makes for itself (safe to delete)
    Builds/           games you build (see Building your game)
    MyGame.csproj     written by the editor, so code editors understand the scripts
    MyGame.sln        written by the editor, for code editors that open solutions
```

Every `.cs` file anywhere under `Assets/` is a script. Make one from the Assets panel with right click >
**Create > Script**: the name you give is the class name, and the file starts as an empty component. Double-click a
script to open it in your code editor (which one: see [Logging and the Console](logging.md#which-code-editor-opens)).

**The class must have the same name as its file.** `Assets/Scripts/Bobber.cs` holds `public class Bobber : Component`.
A file may hold other classes too (helpers, enums), but the editor finds the component by the file's name.

## How scripts are built

The editor watches `Assets/` and rebuilds the scripts with the .NET SDK whenever one changes, in the background, while
the game is stopped. The right side of the status bar says **Compiling scripts...** while it works, then how it went
(**Scripts compiled: 3 component types.**) for a few seconds; a build that succeeds adds nothing to the Console. If a
script has an error, the errors are listed in the Console panel with their file and line (double-click one to open
the script there), the previous build stays loaded, and Play is refused until the errors are fixed.

The editor writes `MyGame.csproj` into the project folder so that Visual Studio Code, Rider or Visual Studio know which
files are scripts and where `Mantra.Engine` is. That gives you code completion and the engine's own documentation
comments in tooltips. Do not edit the file: the editor rewrites it whenever the project opens. See
[Setting up your code editor](code-editor.md).

Scripts are compiled with **implicit usings** (`System`, `System.Collections.Generic`, `System.Linq` and friends are
already imported) and **nullable reference types** on, on the latest C# version. Two `using` lines cover almost every
script:

<!-- fragment -->
```csharp
using System.Numerics;   // Vector2, Vector3, Quaternion, Matrix4x4
using Mantra.Engine;     // Component, GameObject, Transform, Input, every built-in component
```

Mantra uses .NET's own `System.Numerics` types for math, not types of its own. See [Vectors and rotations](math.md).

## Attaching a script

Any of these adds a script to an object:

- Select the object, then in the Properties panel press **Add Component** and pick the script from the Scripts folder,
  or type its name. See [The Add Component menu](component-menu.md), which also shows how to file it in a folder of
  your own.
- Drag the script from the Assets panel onto the object in the Hierarchy (or onto it in the Scene view).
- Select the object, then right click the script in the Assets panel > **Add to Selected Object**.

From code, `gameObject.AddComponent<Bobber>()` does the same. See [GameObjects and components](gameobjects.md).

## Edit mode and play mode

Scripts only run while the game plays. In edit mode, a scene is just data: no `Awake`, no `Update`, nothing. Press
Play and the editor makes a copy of the scene and plays the copy; press Stop and the copy is thrown away, so nothing
a script did while playing changes the scene you are editing.

When a script throws an exception, the Console shows the object, the component and the method
(`Player (PlayerController.Update) threw NullReferenceException: ...`) with the stack trace, and the game keeps
running. Double-click the message to open the script at the line that threw.

## Printing messages

`Debug.Log("...")` writes a message to the Console panel (`Debug.LogWarning` and `Debug.LogError` for warnings and
errors). Double-click a message to open your script at the line that logged it. See
[Logging and the Console](logging.md).

## Where to go next

1. [Your first script](first-script.md): make, attach and tune a component, step by step.
2. [The script lifecycle](lifecycle.md): which method runs when.
3. [GameObjects and components](gameobjects.md): talking to other components and objects.
4. [Inspector fields](inspector-fields.md): what shows in the inspector and is saved with the scene.
5. [Time](time.md), [Input](input.md), [Vectors and rotations](math.md), [Collisions, triggers and raycasts](physics.md).
6. The [component reference](../components/index.md), for each built-in component.
