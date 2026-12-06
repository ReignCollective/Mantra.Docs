# Loading scenes

A game moves the player from place to place by loading scenes into its world (see [Scenes and the world](scenes.md)).
Mantra has three ways to do it:

| Call | What happens | Use it for |
| --- | --- | --- |
| `World.LoadScene(scene)` | The scene is loaded at once: its objects are there before the call returns. The game stops for that long. | Small scenes, the first scene of a game, and anything hidden behind a fade. |
| `World.LoadSceneInBackground(scene)` | The scene loads while the game keeps running, and appears all at once when everything it needs is ready. | Loading screens, and the next area of a level while the player is still in this one. |
| `Assets.Preload(something)` | Only what something uses (models, textures, skies, sounds) gets ready; no objects are made. | A boss or an effect you will make with `Instantiate` later. See [Loading assets ahead](scenes.md#loading-assets-ahead). |

## A loading screen

```csharp
using Mantra.Engine;

// Shows a loading bar while the next place loads, then takes this place away.
public class Portal : Component
{
    public SceneReference Destination { get; set; }   // drag the next place's scene in here
    public Image? LoadingBar { get; set; }             // a Filled image on the loading screen

    public async void Travel()
    {
        LoadingBar?.GameObject.SetActive(true);

        SceneLoad load = Scene.World.LoadSceneInBackground(Destination);
        while (!load.IsDone)
        {
            if (LoadingBar is not null)
                LoadingBar.FillAmount = load.Progress;   // 0 to 1
            await Wait.NextFrame();
        }

        if (load.Error is not null)
            return;                                      // already in the Console; this place stays

        Scene.World.Unload(Scene);                       // the old place goes; the new one is already running
    }
}
```

The bar fills while the file is read, while what it uses is decoded on the computer's other cores, and while that is
put on the graphics card. When everything is ready, the scene's objects are made and added to the world in one frame:
they get `Awake` and `OnEnable` at the start of that frame, and `Start` before their first `Update`, exactly as with
`LoadScene`. Nothing of the new place is drawn, heard or collided with before that, so nothing pops in.

`await load` waits for the same thing and gives the new `Scene`, and a coroutine can `yield return load`:

```csharp
using System.Collections;
using Mantra.Engine;

public class Gate : Component
{
    public SceneReference NextLevel { get; set; }

    public IEnumerator Open()
    {
        SceneLoad load = Scene.World.LoadSceneInBackground(NextLevel);
        yield return load;                               // carries on once the level is in the world
        if (load.Scene is { } level)
            Debug.Log($"{level.Name} has {level.RootCount} objects");
    }
}
```

A load can also go in `Wait.All` and `Wait.Any`, with tweens, coroutines and other waits.

## Loading the next area ahead

Pass `activate: false` and the scene is loaded and made ready, but waits for you to call `Activate()`:

```csharp
using Mantra.Engine;

// Starts loading the next area as soon as this one starts, and lets it in when the player reaches the door.
public class NextArea : Component
{
    public SceneReference Area { get; set; }
    public Transform? Player { get; set; }
    private SceneLoad? _next;

    protected override void Start() => _next = Scene.World.LoadSceneInBackground(Area, activate: false);

    protected override void Update()
    {
        if (_next is not null && Player is not null && Player.Position.Z > 200f)
        {
            _next.Activate();   // in the world now if it is ready, or as soon as it is
            _next = null;
        }
    }
}
```

`load.IsReady` tells whether `Activate()` would add it at once. While it waits, the loaded data waits in memory and on
the graphics card; its objects don't exist yet.

## Following a load

`LoadSceneInBackground` returns a `SceneLoad`:

| Member | What it is |
| --- | --- |
| `Progress` | From 0 to 1. Only goes up. A load that waits for `Activate()` stops just below 1; it is 1 once the scene is in the world. |
| `IsDone` | True once it has ended: the scene is in the world, or the load failed or was cancelled. |
| `IsReady` | True when everything is ready and only the objects are left to make. |
| `Scene` | The loaded scene once it is in the world; `null` before, and if the load failed. |
| `Error` | Why it failed (the file is missing, or isn't a scene), or an `OperationCanceledException` if play stopped first. `null` otherwise. |
| `Name` | The scene file's name ("Lagoon"), to show on the loading screen. |
| `Priority` | How fast it loads (see below). Can be changed while it loads. |
| `AllowActivation`, `Activate()` | Whether it is added as soon as it is ready, and adding it (now, if it is ready). |
| `Task` | The .NET task behind it, for code that works with tasks. |

`World.Loading` lists the loads that are still going in a world, oldest first.

## How fast it loads

Reading and decoding files happens on other cores and doesn't slow the game. What the main thread does (putting
textures, models, skies and terrains on the graphics card) is spread over frames, with a budget per frame that depends
on the load's `Priority`:

| `LoadPriority` | Budget per frame | Default for |
| --- | --- | --- |
| `LoadingScreen` | 20 ms: most of a frame at 30 frames per second, so it finishes soon and a spinner still turns. | Loads that activate by themselves. |
| `Background` | 2 ms, so the game keeps its frame rate. Takes longer. | Loads started with `activate: false`, and `Assets.Preload`. |

Change a load's priority at any time, for example to `LoadingScreen` once the player has reached a door and the
loading screen shows:

```csharp
using Mantra.Engine;

public static class Loads
{
    public static void Hurry(SceneLoad load) => load.Priority = LoadPriority.LoadingScreen;
}
```

The budgets are project settings: **Settings > Loading** (saved in `ProjectSettings/Loading.json`). Scripts can change
them while the game runs through `Assets.Settings` (`BackgroundBudget`, `LoadingScreenBudget`, in milliseconds). At
least one item is put on the graphics card every frame however small the budget, so a load always finishes.

The frame that adds the scene still makes its objects and runs their `Awake`, `OnEnable` and `Start`, and the first
frame that draws it sets up its views. For most places that is a few milliseconds; a place with thousands of objects
takes longer there. Split a very big place into several scenes if that frame matters.

## Stopping, errors and unloading

- **Stopping play cancels every load.** Nothing more is added, and work that hasn't started is skipped. `IsDone` turns
  true, `Error` is an `OperationCanceledException`, and an `await` of the load throws it (so `finally` blocks run).
- **Unloading the scene that started a load doesn't cancel it.** That is the usual way to travel: the old place starts
  the load and then goes.
- **A missing or broken scene file fails the load.** `IsDone` turns true and `Error` says why. If nothing awaits the
  load, the reason is written to the Console too.
- **A missing or broken asset doesn't fail it.** As with `LoadScene`, what can't be read draws with the default (a
  white texture, no mesh) and is reported once.

## Common mistakes

- **Unloading the old place first.** Until the new one arrives the player would see nothing. Unload the old place once
  the load `IsDone` (or from the new place's `Start`).
- **Two cameras.** Both places' cameras exist for a moment. The Game view shows the one with the highest **Priority**
  (see [Camera](../components/camera.md)); unload the old place, or give the new place's camera a higher priority.
- **Loading the same scene twice.** Each load makes another copy. Keep the `SceneLoad` and check `World.IsLoaded` and
  `World.Loading` before starting another one.
- **Using `load.Scene` too early.** It is `null` until the scene is in the world: wait for `IsDone`, or await the load.
- **Expecting a frame-perfect swap from `LoadScene`.** `LoadScene` stops the game while it works; for a place with big
  textures that can be a noticeable pause. Use `LoadSceneInBackground` behind a loading screen or a fade instead.

## In the Editor

- While a scene loads in the background, the **Hierarchy** shows it as a dim row, such as "Lagoon (loading 45%)". Its
  objects appear under its own row when it arrives.
- **Stop** cancels the loads of the game, as it would in a built game.
- The profiler shows the main thread's loading work as `Loading.Upload` (putting things on the
  graphics card), `Loading.Activate` (making the objects) and `Loading.Wait` (a `LoadScene` waiting for other cores),
  with the counters `Loading.Steps` (items put on the graphics card this frame) and `Loading.Pending` (items still
  being read or waiting to go to the graphics card).
- **Debug > New Loading Test** makes a scene with a loading screen that loads a heavy generated place (big textures,
  rock models, a terrain and a sky) in the background when you press Play, then shows how long the load took and its
  longest frame. Press R to load it again. From the command line,
  `--profile-scene loading --profile-play --profile-set mode=background` profiles it with the Background priority, and
  `mode=sync` with `LoadScene`, to compare.
