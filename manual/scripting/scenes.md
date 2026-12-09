# Scenes and the world

A **scene** is a file of content: the objects of a level, or of a part of one. A **world** is what runs: the game
clock, the update loop and the physics simulation. A game plays one world, and loads scenes into it. Usually that is
one scene, but it can be several at once: a main level with a second scene **loaded on top of it** (additively). Build
a boss arena, a set of shops or a lighting setup in a scene of its own, and load it into whatever level needs it.

Every scene loaded in a world shares everything that runs:

- **One clock.** `Time.DeltaTime` is the same in every loaded scene, and pausing pauses them all. See [Time](time.md).
- **One physics simulation.** Objects from different scenes collide with each other, and `Scene.Physics.Raycast`
  sees colliders from every loaded scene, whichever scene's `Physics` you ask.
- **One update loop.** Every scene's `FixedUpdate`, `Update` and `LateUpdate` run together, in the order the scenes
  were loaded.

What stays with each scene is its content: its objects, their saved references to each other, and its Scene
Lighting. The world has one **active scene** (the first one loaded, unless you choose another), and its sky, ambient
light, background and [fog](fog.md) are what the cameras see. Lights, renderers and baked lighting come from every loaded scene.
The Game view uses the camera with the highest **Priority**, in any loaded scene; on a tie, the active scene's first
camera, then the other scenes' in load order (see [Camera](../components/camera.md)).

## Several scenes in the editor

The editor can open scenes alongside the one you are editing:

- **File > Open Additive** lists the project's scenes; or right-click a scene in the **Assets** panel and choose
  **Open Additive**.
- The **Hierarchy** then shows a row for each open scene, with its objects under it. A `*` before a scene's name
  means it has unsaved changes, and `(active)` marks the active scene.
- Right-click a scene's row for **Set Active Scene**, **Save Scene** and **Close Scene**. The Create items there add
  the new object to that scene. Otherwise new objects go to the active scene (or under the selected object), and
  so do models and prefabs dropped into the Scene view.
- **Save** (Ctrl+S) saves every open scene that has changes. Undo works across all of them.
- **Play** runs every open scene together, in one world, exactly as a game would load them.
- The **Scene Lighting** panel edits the active scene's lighting.
- The scenes stay open the next time the project opens. **File > Open** and **New Scene** start over with one scene.

Objects can be dragged anywhere within their own scene, but not into another scene yet.

## Reaching the world from a script

A component reaches its world through its scene: `Scene.World`.

| Member | What it does |
| --- | --- |
| `World.LoadScene(scene)` | Reads the scene a [`SceneReference`](#scene-fields) names and loads it into the world. Returns the new `Scene`. A path from the `Assets` folder (`"Scenes/Shop.scene"`) works too. |
| `World.LoadSceneInBackground(scene)` | Loads it while the game keeps running, and adds it when it is ready. Returns a `SceneLoad` to follow it. See [Loading scenes](loading-scenes.md). |
| `World.Loading` | The scenes still loading in the background. |
| `World.IsLoaded(scene)` | Whether a scene from that file is loaded. |
| `World.FindScene(scene)` | The loaded scene that came from that file, or `null`. |
| `World.Add(scene)` | Loads a `Scene` you already have (one that is on its own, such as a `new Scene()`) into the world. |
| `World.Unload(scene)` | Takes a scene out of the world at the end of the frame. Give it the loaded `Scene`, or a `SceneReference` to unload every copy of that file. |
| `World.Scenes` | The loaded scenes, in load order. |
| `World.ActiveScene` | The scene whose Scene Lighting the cameras use. Settable to any loaded scene. |
| `World.FindScene(name)` | The first loaded scene with this name, or `null`. |
| `World.FindById(id)` | An object with this ID in any loaded scene, or `null`. (`Scene.FindById` only looks in its own scene.) |
| `World.IsPlaying`, `World.IsPaused` | Whether the world is playing, and whether it is paused. `Pause()` and `Resume()` change it. |
| `World.Physics` | The world's physics: the same object as every loaded scene's `Scene.Physics`. |

## Scene fields

To point a script at a scene, give it a `SceneReference` field. In the **Properties** panel it is a slot: drag a
scene from the **Assets** panel into it, or click it to pick from the project's scenes. It is saved as the scene
file's ID, so renaming or moving the file never breaks it. There are no scene names or numbers to keep in step.

| Member | What it is |
| --- | --- |
| `IsNone` | True when no scene was set (the default, also `SceneReference.None`). |
| `Name` | The scene's file name, without `.scene`. |
| `Exists` | Whether the file is there. |
| `SceneReference.FromPath("Scenes/Shop.scene")` | A reference made in code, from a path in the `Assets` folder. |
| `Scene.Source` | The file a loaded scene came from, as a `SceneReference`; `None` for a scene made in code. |

Two references to the same file are equal (`==`), however each was made.

## Loading a scene on top of the current one

```csharp
using Mantra.Engine;

// Loads a scene on top of this one when the player walks into this trigger, and unloads it when they walk out.
// Put it on an object with a Collider whose Is Trigger is on.
public class SceneZone : Component
{
    public SceneReference Shop { get; set; }   // drag the shop's scene in here

    protected override void OnTriggerEnter(Collider other)
    {
        if (other.GameObject.Name == "Player" && !Shop.IsNone && !Scene.World.IsLoaded(Shop))
            Scene.World.LoadScene(Shop);
    }

    protected override void OnTriggerExit(Collider other)
    {
        if (other.GameObject.Name == "Player")
            Scene.World.Unload(Shop);
    }
}
```

When a scene loads while the game plays, its objects get `Awake` and `OnEnable` before `LoadScene` returns, and
`Start` before their first `Update`, just like objects made with `Instantiate`. Loading happens right away, so a large
scene makes that frame longer. While it builds the scene's objects, the models, textures, skies and terrains the scene
uses are read and decoded on the computer's other cores, all at once, and `LoadScene` returns when they are ready (its
sounds go on decoding, and are ready by the time they play). The next frame, the first that draws the new place, then
only has to send what it shows to the graphics card. What another loaded scene already uses costs nothing extra (a
place that was unloaded has had its assets freed, so it is read again: see [Freeing what nothing uses](loading-scenes.md#freeing-what-nothing-uses)). To avoid the pause, load
the scene with `World.LoadSceneInBackground` instead: the game keeps running and the scene appears when it is ready
(see [Loading scenes](loading-scenes.md)), or get its assets ready ahead while the player is still playing (see
[Loading assets ahead](#loading-assets-ahead)).

`Unload` waits for the end of the frame, like `Destroy`: the scene's scripts finish the frame, then get `OnDisable` and
`OnDestroy`, its bodies leave the physics simulation, and its objects are gone from the world. If the active scene is
unloaded, the first scene left becomes active. Over the next few frames, the textures, models and other assets that
only that scene used are freed (see [Freeing what nothing uses](loading-scenes.md#freeing-what-nothing-uses)).

## Loading assets ahead

The first time something is drawn or played, its files are read and decoded, and its textures and models are sent to
the graphics card. For a big prefab or a new place, that can make one frame noticeably long. `Assets.Preload` does
that work ahead of time, while the game keeps running: files are read and decoded on other cores, and the graphics
card gets them a little each frame (about 2 ms of each frame, set in **Settings > Loading**), so the frame rate
holds. To load a whole scene that way, objects and all, see [Loading scenes](loading-scenes.md).

```csharp
using Mantra.Engine;

// Gets the boss and its arena ready while the player walks down the corridor, so they appear without a stutter.
public class BossDoor : Component
{
    public GameObject? Boss { get; set; }           // drag the boss prefab in here
    public SceneReference Arena { get; set; }       // and the arena's scene here
    private bool _ready;

    protected override async void Start()
    {
        if (Boss is null)
            return;

        await Assets.Preload(Boss);                 // its models, materials, textures and sounds
        await Assets.Preload(Arena);                // everything the arena's scene uses, without loading the scene
        _ready = true;
    }

    protected override void OnTriggerEnter(Collider other)
    {
        if (!_ready || Boss is null || other.GameObject.Name != "Player")
            return;

        Scene.World.LoadScene(Arena);               // only builds its objects: what they need is already there
        Scene.Instantiate(Boss, Transform.Position, Transform.Rotation);
    }
}
```

`Assets.Preload` takes a prefab (or any object), a scene, or an asset ID or path from the Assets folder (a material, a
model, a texture, a sky, a sound). It follows references: a prefab's materials and their textures, its models, the
prefabs it refers to and what those use, a scene's terrains and sky. It never follows into another scene, so
preloading a place doesn't also preload every place its doors lead to.

The task it returns ends when everything is ready to draw. `await` it in an async method, or `yield return` it in a
coroutine. It never fails: a missing or broken file is reported when something uses it, as it would be without a
preload. Preloading something that is already loaded costs almost nothing, and `Assets.Loading` tells how many
preloads are still at work. What a preload loaded stays loaded, even when no scene uses it yet, until
`Assets.UnloadUnused()` (see [Freeing what nothing uses](loading-scenes.md#freeing-what-nothing-uses)).

### Following a preload

`Assets.BeginPreload(scene, priority)` preloads a scene's assets like `Assets.Preload(scene)`, and gives back an
`AssetPreload` to follow and steer it, for a loading bar or a menu that says how far it has got:

| Member | What it does |
| --- | --- |
| `Progress` | From 0 to 1: reading and decoding on other cores, then putting it on the graphics card. Only goes up. |
| `IsDone`, `Task` | Whether it has ended, and a task to `await` (or `yield return`). |
| `Priority` | How much of each frame it may use for the graphics card: `LoadPriority.Background` (the default, as `Assets.Preload`) or `LoadPriority.LoadingScreen`. Can be changed while it works. |
| `Cancel()` | Stops it: nothing more goes to the graphics card for it, and its task is cancelled. |

```csharp
using Mantra.Engine;

// Gets the next level's assets ready while the menu is up, with a bar that fills as it goes.
public class LevelMenu : Component
{
    public SceneReference NextLevel { get; set; }
    public Image? LoadingBar { get; set; }   // a Filled image

    protected override async void Start()
    {
        AssetPreload preload = Assets.BeginPreload(NextLevel, LoadPriority.LoadingScreen);
        while (!preload.IsDone)
        {
            if (LoadingBar is not null)
                LoadingBar.FillAmount = preload.Progress;
            await Wait.NextFrame();
        }
    }
}
```

## References between scenes

While the game runs, a field can point at an object in any loaded scene, and `Scene.Destroy` destroys an object of any
loaded scene (so a script can destroy whatever it hit, wherever that was loaded from).

A saved scene only keeps references to its own objects, though: a reference from one scene file to an object in
another is not saved. To connect scenes, find what you need once both are loaded, for example by name with
`World.FindScene` and the scene's objects, or by ID with `World.FindById`.

## Scenes on their own

A scene that is not loaded into another world has a world of its own, so the editor's previews, thumbnails and
prefab editing never share a clock or physics with the game. In that case `Scene.Play()`, `Scene.Update()` and
`Scene.Stop()` are shortcuts for its world's.
