# Coroutines

A coroutine is a method that can pause and carry on later from the same line. It is the easy way to write anything
that happens over several frames: fade out, wait a second, swap the scene, fade back in; open a door, wait for the
player to walk through, close it again. Without one, the same logic becomes a state machine in `Update`, with flags
and timers in fields.

```csharp
using System.Collections;
using System.Numerics;
using Mantra.Engine;

// Opens when told to, stays open while something is in the doorway, then closes.
public class Door : Component
{
    public float OpenSeconds { get; set; } = 0.6f;
    public bool SomeoneInside { get; set; }

    private Coroutine? _cycle;

    public void Open()
    {
        _cycle?.Stop();
        _cycle = StartCoroutine(OpenAndClose());
    }

    private IEnumerator OpenAndClose()
    {
        yield return Tween.RotateLocal(Transform, Rotations.AngleAxis(90f, Vector3.UnitY), OpenSeconds);
        yield return Wait.Seconds(3f);
        yield return Wait.Until(() => !SomeoneInside);
        yield return Tween.RotateLocal(Transform, Quaternion.Identity, OpenSeconds);
    }
}
```

A coroutine is an ordinary C# iterator: a method that returns `IEnumerator` and uses `yield return` to say what to
wait for. `StartCoroutine` runs it at once, up to its first `yield return`, then the engine carries it on once a
frame, whenever what it waits for is done.

## What a coroutine can wait for

| `yield return` | Carries on |
| --- | --- |
| `null` or `Wait.NextFrame()` | On the next frame. |
| `Wait.Frames(n)` | After `n` frames. Frames count even with `Time.TimeScale` at 0. |
| `Wait.Seconds(s)` | Once `s` seconds of game time have passed. `Time.TimeScale` slows it down, and at 0 it stops counting. |
| `Wait.RealSeconds(s)` | Once `s` real seconds have passed, whatever the time scale (for menus). |
| `Wait.Until(() => condition)` | On the first frame the condition is true. It is checked once a frame. |
| `Wait.While(() => condition)` | On the first frame the condition is false. |
| `Wait.FixedStep()` | In the next fixed step, right after `FixedUpdate` and before physics moves things. |
| `Wait.EndOfFrame()` | At the end of the frame, after `LateUpdate`, when everything has moved. |
| a `Tween` | When the tween finishes or is stopped. |
| a `Coroutine` | When that coroutine ends. |
| a `Task` | When the task completes. |
| a job from `Background.Run` | When the work is done (then read `job.Result`): see [background work](async.md#background-work). |
| a `SceneLoad` | When the scene is in the world (or the load failed): see [Loading scenes](loading-scenes.md). |
| `Wait.All(a, b, ...)` | When all of them are done. Each can be anything in this table. |
| `Wait.Any(a, b, ...)` | When the first of them is done. |
| another `IEnumerator` method | Runs it inside this one, then carries on (no `StartCoroutine` needed). |

Every wait lasts until a later frame at least, even `Wait.Seconds(0)` or a condition that is already true, so a loop
around a `yield return` can never freeze the game. Waiting for something that has already ended (a finished tween, a
coroutine that already returned) carries on at once.

`yield break` ends the coroutine early, like `return` in a normal method.

### Giving up after a while

`.Timeout(seconds)` makes any wait give up after that much game time. Keep the wait in a variable to find out which
happened:

```csharp
using System.Collections;
using Mantra.Engine;

public class Elevator : Component
{
    public bool DoorsClear { get; set; }

    public IEnumerator CloseDoors()
    {
        Wait clear = Wait.Until(() => DoorsClear).Timeout(10f);
        yield return clear;
        if (clear.TimedOut)
            Debug.LogWarning("Something blocked the doors for 10 seconds: closing anyway.");
        // ... close the doors
    }
}
```

## Starting and stopping

| Member | What it does |
| --- | --- |
| `StartCoroutine(routine)` | On any component: starts `routine` and returns its `Coroutine`. Only while the game plays. |
| `StopCoroutines()` | Stops every coroutine this component started. |
| `coroutine.Stop()` | Stops that one. From inside itself, it stops at its next `yield return`. |
| `coroutine.IsRunning` | True until it returns, is stopped, throws, or its owner goes away. |
| `coroutine.Name` | The method's name, such as `Door.OpenAndClose`, as the Console and the profiler show it. |
| `Coroutine.Start(routine, gameObject)` | For code that is not a component: the coroutine belongs to that object. |

Stopping a coroutine runs its `finally` blocks, so cleanup written with `try` / `finally` (or `using`) always happens.

## Who a coroutine belongs to

A coroutine belongs to the component that started it:

- While that component is **disabled**, or its object **inactive**, the coroutine **pauses**. It carries on when the
  component is enabled again. Timers keep counting meanwhile, so a 3-second wait that ran out while the object was
  hidden carries on as soon as it is shown again.
- When the component or its object is **destroyed** (or its scene unloaded), the coroutine **stops**, before the
  component's `OnDestroy`.
- When **play stops**, every coroutine stops.

A coroutine that throws an exception stops, and the error goes to the Console with its object, like an error in
`Update`. The other coroutines carry on.

## When coroutines run in the frame

```
Start (new components)
fixed steps: FixedUpdate, then Wait.FixedStep, then the physics step
Update
coroutines          <- most waits carry on here
tweens
LateUpdate
Wait.EndOfFrame
```

Coroutines carry on after every `Update` and before tweens and `LateUpdate`, so a coroutine sees this frame's input,
a tween it starts moves in the same frame, and a camera that follows in `LateUpdate` sees where things ended up.
A coroutine waiting for a tween or another coroutine carries on the moment that one ends, in the same frame.
Pausing the game pauses every coroutine.

## Coroutines or tweens

A [tween](tweens.md) moves one thing from A to B. A coroutine is for sequences with waits and logic between the
steps, and its steps are often tweens. They work together: `yield return` a tween to wait for it.

## Examples

### A wave spawner

```csharp
using System.Collections;
using System.Numerics;
using Mantra.Engine;

public class WaveSpawner : Component
{
    public GameObject? EnemyPrefab { get; set; }
    public int Waves { get; set; } = 5;

    private readonly List<GameObject> _alive = new();

    protected override void Start() => StartCoroutine(RunWaves());

    private IEnumerator RunWaves()
    {
        for (int wave = 1; wave <= Waves; wave++)
        {
            Debug.Log($"Wave {wave}");
            for (int i = 0; i < wave * 3; i++)
            {
                Spawn(new Vector3(i * 2f, 0f, 10f));
                yield return Wait.Seconds(0.5f);
            }

            yield return Wait.Until(() => _alive.TrueForAll(e => e.IsDestroyed));
            _alive.Clear();
            yield return Wait.Seconds(2f);
        }

        Debug.Log("Every wave cleared");
    }

    private void Spawn(Vector3 position)
    {
        if (EnemyPrefab is null)
            return;
        GameObject enemy = Scene.Instantiate(EnemyPrefab);
        enemy.Transform.Position = position;
        _alive.Add(enemy);
    }
}
```

### A fade between places, done in one method

```csharp
using System.Collections;
using Mantra.Engine;

// Fades a full-screen panel to black, swaps the loaded place, and fades back in.
public class Travel : Component
{
    public CanvasGroup? Fade { get; set; }
    public float FadeSeconds { get; set; } = 0.5f;

    private Scene? _place;

    public void GoTo(SceneReference place) => StartCoroutine(FadeTo(place));

    private IEnumerator FadeTo(SceneReference place)
    {
        if (Fade is null)
            yield break;

        yield return Tween.Value(0f, 1f, FadeSeconds, a => Fade.Alpha = a).Owner(this);
        if (_place is not null)
            Scene.World.Unload(_place);
        _place = Scene.World.LoadScene(place);
        yield return Wait.Frames(2);   // let the new place draw once behind the black
        yield return Tween.Value(1f, 0f, FadeSeconds, a => Fade.Alpha = a).Owner(this);
    }
}
```

### Physics in steps

```csharp
using System.Collections;
using System.Numerics;
using Mantra.Engine;

// Pushes a rigidbody upwards for half a second of fixed steps, the same at any frame rate.
public class Jumper : Component
{
    public float Force { get; set; } = 40f;

    public void Jump() => StartCoroutine(Push());

    private IEnumerator Push()
    {
        Rigidbody? body = GameObject.GetComponent<Rigidbody>();
        if (body is null)
            yield break;

        float until = Time.FixedTime + 0.5f;
        while (Time.FixedTime < until)
        {
            yield return Wait.FixedStep();
            body.AddForce(new Vector3(0f, Force, 0f));
        }
    }
}
```

## In the profiler

All coroutines together show as `Scene.Scripts.Coroutines`, with one entry per method inside it (such as
`Door.OpenAndClose (coroutine)`), so a slow coroutine shows up like a slow `Update`. The `Scripts.Coroutines` counter
is how many are running. **Debug > New Coroutine Stress Test** (`--profile-scene coroutines --profile-play`) runs
thousands of them. While playing, the Properties panel lists each component's running coroutines under **Running**,
with what each one waits for.

## Async methods

The same waits work with C#'s `await`, in async methods that can return values and catch errors, and
`Background.Run` hands slow work to another core: see [Async methods and background work](async.md).
