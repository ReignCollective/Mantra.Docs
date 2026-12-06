# Async methods and background work

C#'s own `async` and `await` work with the game loop. `await Wait.Seconds(1f)` waits a second of game time, the
code after it runs on the main thread like the rest of your scripts, and it stops by itself when its object is
destroyed. An async method can also return a value, use `try` / `catch` around its waits, and hand slow work to
another CPU core with `Background.Run`.

```csharp
using Mantra.Engine;

// Waves of enemies: spawn, wait until they are all gone, show a banner, next wave.
public class Waves : Component
{
    public int Count { get; set; } = 5;
    public Text? Banner { get; set; }

    private int _alive;

    protected override async void Start()
    {
        for (int wave = 1; wave <= Count; wave++)
        {
            _alive = wave * 3;
            await Wait.Until(() => _alive == 0);
            await ShowBanner($"Wave {wave} cleared");
        }
    }

    public void EnemyDied() => _alive--;

    private async Task ShowBanner(string message)
    {
        if (Banner is null)
            return;
        Banner.Value = message;
        Banner.GameObject.SetActive(true);
        await Wait.Seconds(2f);
        Banner.GameObject.SetActive(false);
    }
}
```

## Coroutine or async method

Both write "over time" code top to bottom, and they wait for the same things. Pick whichever reads better:

| | [Coroutine](coroutines.md) | Async method |
| --- | --- | --- |
| Written as | `IEnumerator` method, `yield return` | `async Task` / `async void` method, `await` |
| Started with | `StartCoroutine(Method())` | calling it: `Method();` or `await Method();` |
| Returns a value | no | yes (`async Task<int>`) |
| `try` / `catch` around a wait | no | yes |
| Stopped from outside | `coroutine.Stop()` | when its object is destroyed or play stops |
| Background work | `yield return Background.Run(...)` | `await Background.Run(...)` |

## What you can await

Everything a coroutine can wait for:

| `await` | Carries on |
| --- | --- |
| `Wait.NextFrame()`, `Wait.Frames(n)` | On the next frame, after `n` frames. |
| `Wait.Seconds(s)`, `Wait.RealSeconds(s)` | After `s` seconds of game time (slowed by `Time.TimeScale`), or of real time. |
| `Wait.Until(...)`, `Wait.While(...)` | When the condition holds (or stops holding). |
| `Wait.FixedStep()`, `Wait.EndOfFrame()` | In the next fixed step, at the end of the frame. |
| `Wait.All(...)`, `Wait.Any(...)`, `.Timeout(s)` | As for coroutines. |
| a `Tween` | When it finishes or is stopped. |
| a `Coroutine` | When it ends. |
| a job from `Background.Run` | When the work is done: gives its result. |
| a `SceneLoad` from `World.LoadSceneInBackground` | When the scene is in the world: gives the `Scene`. Throws if the load failed, or `OperationCanceledException` if play stopped. See [Loading scenes](loading-scenes.md). |
| another async method's `Task` | When it finishes: gives its result. |
| any other .NET `Task` | When it completes (a file read, a web request). |

Whatever you await, the code after it runs **on the main thread**, after every `Update` and before tweens and
`LateUpdate`, so it can use every engine object as usual.

## Who an async method belongs to

An async method belongs to the component whose code started it: `Start`, `Update`, a collision message, a
coroutine, or anything those call. You do not pass it around; a helper method called from a `Door` belongs to that
door all the way down.

- While the component is **disabled** (or its object inactive), its engine waits **pause** and carry on when it is
  enabled again.
- When it is **destroyed**, or **play stops**, the engine wait it is in throws `OperationCanceledException`. Its
  `finally` blocks (and `using`) run, and the method ends. The engine knows that exception and does not report it.
- Async code that no component started (a button's click handler, a tween's `OnComplete`) belongs to the game as a
  whole: it stops only when play stops.

Awaiting a plain .NET `Task` (not an engine wait) is not stopped early, because .NET has no way to stop it; the code
after it runs as usual, and its next engine wait then ends it if its object is gone. (The code after a plain `Task`
still belongs to the component when the component's own class has an async method, which is the usual case. If a
component with no async methods of its own calls an async method in another class, the code after that method's
first plain `Task` belongs to the game as a whole.) Pass `DestroyToken` to such calls so they can stop too:

<!-- fragment -->
```csharp
string text = await File.ReadAllTextAsync(path, DestroyToken);
```

| Token | Cancelled when |
| --- | --- |
| `DestroyToken` (on every component) | the component is destroyed, or play stops. |
| `Scene.World.PlayToken` | play stops. |

## Errors

- An exception in an `async void` method (such as `async void Start`) goes to the Console with its object, like
  an exception in `Update`.
- An exception in an `async Task` method goes to whoever awaits it. Always await your tasks, or start the work from
  an `async void` method: an exception in a task nobody awaits only reaches the Console when .NET notices it, which
  can be much later.

Start async work from `async void` methods (lifecycle methods, button handlers), and use `async Task` for the
helpers they await.

## Background work

`Background.Run` runs a function on another CPU core, so slow work does not stall the game. Give it plain data
first, then use the result after the `await`:

```csharp
using System.Numerics;
using Mantra.Engine;

// Finds a path on a grid without freezing the game, then walks it.
public class Walker : Component
{
    public bool[,] Walls { get; set; } = new bool[64, 64];

    public async void WalkTo(int x, int y)
    {
        var start = ((int)Transform.Position.X, (int)Transform.Position.Z);
        bool[,] walls = Walls;   // take what the job needs before it starts

        List<(int X, int Y)>? path = await Background.Run(token => Search(walls, start, (x, y), token));
        if (path is null)
            return;

        foreach ((int px, int py) in path)
            await Tween.Move(Transform, new Vector3(px, 0f, py), 0.15f, Ease.Linear);
    }

    // Plain C#: no engine objects in here, it runs on another thread.
    private static List<(int X, int Y)>? Search(bool[,] walls, (int X, int Y) from, (int X, int Y) to, CancellationToken token)
    {
        var previous = new Dictionary<(int, int), (int, int)> { [from] = from };
        var open = new Queue<(int X, int Y)>();
        open.Enqueue(from);
        while (open.Count > 0)
        {
            token.ThrowIfCancellationRequested();   // the walker was destroyed: stop early
            var at = open.Dequeue();
            if (at == to)
            {
                var path = new List<(int X, int Y)>();
                for (var p = to; p != from; p = previous[p])
                    path.Add(p);
                path.Reverse();
                return path;
            }

            foreach (var next in new[] { (at.X + 1, at.Y), (at.X - 1, at.Y), (at.X, at.Y + 1), (at.X, at.Y - 1) })
            {
                if (next.Item1 < 0 || next.Item2 < 0 || next.Item1 >= walls.GetLength(0) || next.Item2 >= walls.GetLength(1))
                    continue;
                if (walls[next.Item1, next.Item2] || previous.ContainsKey(next))
                    continue;
                previous[next] = at;
                open.Enqueue(next);
            }
        }

        return null;
    }
}
```

| Method | What it does |
| --- | --- |
| `Background.Run(() => work)` | Runs `work` on another thread. Await the job for its result. |
| `Background.Run(token => work)` | The same, with a token that is cancelled when the owner is destroyed or play stops. |
| `job.IsDone`, `job.Result` | For coroutines: `yield return job;`, then read `job.Result`. |
| `Background.RunningCount` | How many jobs are running. |

**The one rule:** the work must not touch engine objects (GameObjects, components, transforms, scenes, tweens).
They belong to the main thread. In the Editor and in Development builds, doing it anyway throws a clear error
("... was used from a background thread"); in a Release build it would fail in strange ways, so test in the Editor.

If the owner is destroyed or play stops while a job runs, its token is cancelled, its result is dropped, and the
`await` ends with `OperationCanceledException` as above. A job cannot be killed: one that ignores its token runs to
its end, and the Console says so when you press Play again while it still runs.

## Common mistakes

- **`.Result` or `.Wait()` on a task from a script.** It blocks the main thread until the task is done, and an
  engine wait is only ever done by the main thread: the game freezes. Use `await`.
- **`Thread.Sleep` in a script.** It freezes the game for that long. Use `await Wait.Seconds(...)`.
- **Awaiting outside play.** Engine waits only work while the game plays; awaiting one from the editor throws.
- **`ConfigureAwait(false)`.** It sends the rest of the method to another thread, where it may not use engine
  objects. Leave it out of scripts.

## In the Editor

While playing, each component in the Properties panel lists its running coroutines and waiting async methods under
**Running**, with what each waits for (`Hop: 0.8 s`, `FindPath (async): a task or background job`). When something
seems stuck, select its object and look there.

The profiler shows resumed async methods as `await (continuation)` under `Scene.Scripts.Coroutines`, and the
`Scripts.Awaits` counter is how many are waiting.
