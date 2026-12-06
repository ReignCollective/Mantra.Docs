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
`Start` before their first `Update`, just like objects made with `Instantiate`. Loading reads the file right away, so
a large scene can make that frame longer, and so can the next frame, the first that draws it: textures, models and
skies the game hasn't shown before are read and sent to the graphics card then. A place seen before costs nothing
extra. Loading a scene in the background, without that pause, is coming (see [Not yet](not-yet.md)).

`Unload` waits for the end of the frame, like `Destroy`: the scene's scripts finish the frame, then get `OnDisable` and
`OnDestroy`, its bodies leave the physics simulation, and its objects are gone from the world. If the active scene is
unloaded, the first scene left becomes active.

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
