# Your first script

This page makes a script that spins an object, attaches it, and tunes it from the inspector. It takes five minutes and
covers the whole loop you will use for every script.

## 1. Make the script

In the Assets panel, right click a folder (a `Scripts` folder is a good home) > **Create > Script**, and name it
`Spinner`. The editor writes `Spinner.cs`:

<!-- fragment -->
```csharp
using Mantra.Engine;

public class Spinner : Component
{
    protected override void Start()
    {
    }

    protected override void Update()
    {
    }
}
```

`Start` runs once, just before the object's first frame. `Update` runs every frame. Both are optional: delete the ones
you do not need (a component without an `Update` costs nothing per frame).

## 2. Make it do something

Double-click `Spinner.cs` to open it, and replace it with:

```csharp
using System.Numerics;
using Mantra.Engine;

public class Spinner : Component
{
    // Public properties with a getter and a setter show up in the inspector, and are saved with the scene.
    public float DegreesPerSecond { get; set; } = 90f;
    public Vector3 Axis { get; set; } = Vector3.UnitY;

    protected override void Update()
    {
        // Scene.DeltaTime is the length of this frame in seconds, so the speed is the same at any frame rate.
        float radians = DegreesPerSecond * MathF.PI / 180f * Scene.DeltaTime;
        Quaternion step = Quaternion.CreateFromAxisAngle(Vector3.Normalize(Axis), radians);

        // Turning about the object's own axis: the current rotation, then the step (see "Vectors and rotations").
        Transform.LocalRotation = Transform.LocalRotation * step;
    }
}
```

Save the file. The editor's status bar shows **Compiling scripts...** for a moment. If you made a typo, the Console
lists the error with its line number; double-click it to jump there, fix it and save again.

## 3. Attach it

Create a cube (right click in the Hierarchy > **Create 3D Object > Cube**), select it, and drag `Spinner.cs` from the Assets panel onto it (or press **Add
Component** in the Properties panel and pick **Spinner**). The Properties panel now shows a Spinner section with
**Degrees Per Second** and **Axis**.

## 4. Play

Press Play. The cube spins. While it plays you can change **Degrees Per Second** in the inspector and see the effect
at once. Press Stop: the scene goes back to how it was before Play, including any values you changed while playing.
To keep a value, set it while stopped.

## What just happened

- `Spinner` derives from `Component`, so it can be attached to any GameObject.
- `Transform` (a property every component has) is the object's position, rotation and scale. `Scene` is the scene it is
  in, which has the frame's `DeltaTime`.
- The engine called `Update` once per frame, because `Spinner` overrides it. Lifecycle methods are
  `protected override`: you never call them yourself.

## Next steps

Try these changes to get a feel for it:

```csharp
using System.Numerics;
using Mantra.Engine;

// Spins while the Fire action (left mouse button, or the right trigger) is held, faster with Sprint (Shift).
public class SpinOnFire : Component
{
    public float DegreesPerSecond { get; set; } = 180f;
    public float SprintMultiplier { get; set; } = 3f;

    protected override void Update()
    {
        if (!Input.Action("Fire").IsPressed)
            return;

        float speed = DegreesPerSecond;
        if (Input.Action("Sprint").IsPressed)
            speed *= SprintMultiplier;

        float radians = speed * MathF.PI / 180f * Scene.DeltaTime;
        Transform.LocalRotation *= Quaternion.CreateFromAxisAngle(Vector3.UnitY, radians);
    }
}
```

`Fire` and `Sprint` are two of the input actions a new project starts with (see [Input](input.md)).

Then read [The script lifecycle](lifecycle.md) to learn which method to put your code in.
