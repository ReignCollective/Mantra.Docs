# Prefabs

A **prefab** is an object, with its components and children, saved as a file in your project so you can use it again
and again: an enemy, a pickup, a lamp post, a bullet. Place copies of it in your scenes, and when you change the
prefab every copy follows. Scripts can make new copies while the game runs.

## Making a prefab

Build the object in a scene first. Then either:

- right-click it in the **Hierarchy** and choose **Create Prefab...**: a small window asks which folder to save it in
  and what to call it. It offers your `Prefabs` folder first if the project has one (or to make `Assets/Prefabs`),
  then the folder you used last time; or
- drag it from the Hierarchy into a folder of the **Assets** panel, which saves it there without asking.

Mantra saves it as `Name.prefab` (with its `.meta` file, which gives it an ID so renaming or moving the file later
keeps every reference to it working). The object in the scene becomes the first copy of the new prefab, and its name
turns blue in the Hierarchy.

A prefab can be placed in any scene, so it only keeps references to its own objects. A field that points at something
else in the scene (a camera, a HUD) is saved as None in the prefab. The first copy keeps its value as one of its own
changes, so nothing changes in the scene it was made in; other copies start with None.

## Placing copies

Drag the prefab from the Assets panel into the **Scene** view (a see-through copy shows where it will land while you
drag, see [Placing models and prefabs](../editor/scene-view.md#placing-models-and-prefabs)) or into the Hierarchy (it
goes under the row you drop it on). **Duplicate** (Ctrl+D, or right-click > Duplicate) copies an object, and a copy
of a prefab copy stays linked. So do **Copy** and **Paste**, also into another scene (see
[Copying and pasting](../editor/copy-paste.md)).

A copy is **linked** to its prefab. The scene only saves which prefab it is and what you changed on this copy; the
rest comes from the prefab file each time the scene loads. In the Hierarchy, a copy's name is blue, and red if its
prefab file is missing (the copy is kept as it was, and comes back to life when the file does).

## Changing one copy

Select a copy and edit it in the **Properties** panel as usual. A copy can:

- change any value (on its own objects and components), and
- get new components and new child objects.

A changed value gets a blue mark at its left edge, and the bar at the top of the Properties panel counts the changes.
In the Hierarchy, the same blue mark just before a name shows which objects have changes. A copy's top object has it
when anything in the copy was changed, so you can see it with the copy collapsed.

The top object's name, position, rotation and scale are never marked or counted, as copies are placed each in their own
way. The name, position and rotation are always the copy's own. The scale follows the prefab until you change it on the
copy; to make it follow again, set it back to the prefab's scale.

The top object's Active, Static and layer follow the prefab too. Changed on the copy, they are marked and counted like
any other change, and reverting one makes the copy follow the prefab again.

What a copy can't do is take away part of its prefab: deleting one of the prefab's own child objects or removing one of
its components is refused. Turn the object off instead (untick **Active**), edit the prefab itself, or unpack the copy
(below).

## Applying and reverting

The bar at the top of the Properties panel, shown for any object of a copy, has:

- **Open**: edit the prefab itself (see below).
- **Select**: shows the prefab file in the Assets panel.
- **N Changes**: a menu with **Apply All** (writes every change of this copy into the prefab, so all copies get it),
  **Revert All** (puts the prefab's values back), and each change on its own, to apply or revert just that one.

A component's menu (the ⋮ button) also has Apply and Revert for that component's changes. Apply, like every edit, can
be undone with Ctrl+Z, and undoing it puts the prefab file back too.

On a copy, the components that come from the prefab stay in the prefab's order. Components you added to the copy can
be moved up and down among themselves, below the prefab's own.

## Changing a prefab from the Assets panel

Click a prefab in the Assets panel, and the Properties panel shows its top object. Change a value there, and every copy
in your open scenes follows right away. A copy that has its own value there keeps it, and copies in other scenes
follow when you open those scenes. The file is saved as you go, so there is nothing to save afterwards, and Ctrl+Z
takes a change back.

This shows only the prefab's top object. To change its child objects, click **Open** at the top of the panel (see
below). While the game plays, or while that prefab is open behind another one, its values are shown but can't be
changed.

## Editing a prefab on its own

Double-click the prefab in the Assets panel, or click **Open** on a copy. The prefab opens on its own, in place of
the scene, and the Scene view comes to the front (even if the Game view was showing) with the keyboard: the Hierarchy
shows only its objects, and here you can change anything, delete or reorder its parts, and add or remove components.
Two buttons appear at the right end of the Scene view's toolbar: **Save Prefab** (or Ctrl+S) writes the file and every
copy in your scenes follows, keeping its own changes. **Back to Scene** returns to the scene, where you left it, with
its undo history.

A prefab has exactly one object at the top. A model or another prefab dropped into the Scene view while a prefab is
open goes under that object. Play is not available while a prefab is open.

A prefab has no lights of its own, so while one is open the Scene view lights it with a sun of its own. The
**Prefab Light** panel in the view's top-left corner sets it: **Sun** is its brightness in lux (up to 150,000, about
a bright summer sun; 0 turns it off and leaves only a soft fill light) and **Angle** turns it around the prefab. The
fill light brightens with the sun, so shaded sides stay readable. This light is only for viewing: it is not saved in
the prefab, and copies in a scene are lit by that scene's lights. Drag the panel's title to move it. Like the view's
other floating buttons, the panel fades out while the pointer rests and comes back when it moves over the view.

## Prefabs inside prefabs

A prefab can contain copies of other prefabs: a Squad prefab made of three Enemy copies, say. Change the Enemy prefab
and the squad's enemies follow, in every Squad copy, each keeping what the squad changed on it. A prefab can't contain
itself, directly or through another prefab.

Making a prefab from a copy of another prefab gives you a **variant**: a "Boss" prefab made from a changed Enemy copy
keeps the Enemy prefab's values except the ones you changed, and still follows the Enemy prefab when it changes.

## Unpacking

Right-click a copy in the Hierarchy and choose **Prefab > Unpack** to turn it into plain objects that no longer
follow the prefab, including the parts that came from prefabs inside it. Undo links it again.

## Spawning prefabs from a script

Give your script a `GameObject` property and drag the prefab from the Assets panel into its slot in the Properties
panel (or pick it from the slot's list, which has the scene's objects and then the project's prefabs). Then call
`Scene.Instantiate` to make a copy while the game runs:

```csharp
using System.Numerics;
using Mantra.Engine;

// Fires a copy of a prefab forward each time Fire is pressed. Drag a prefab with a Rigidbody into Projectile.
public class Launcher : Component
{
    public GameObject? Projectile { get; set; }
    public float Speed { get; set; } = 15f;

    protected override void Update()
    {
        if (Projectile is null || !Input.Action("Fire").WasPressedThisFrame)
            return;

        Vector3 start = Transform.Position + Transform.Forward;
        GameObject shot = Scene.Instantiate(Projectile, start, Transform.Rotation);

        if (shot.GetComponent<Rigidbody>() is { } body)
            body.LinearVelocity = Transform.Forward * Speed;
    }
}
```

What `Instantiate` does:

- It copies the object with all its children and every saved value of their components.
- References between the copied objects point to the copies: a Turret prefab whose script references its own Barrel
  child gets its own barrel in every copy. References to anything else stay as they are.
- The copy's components get `Awake` and `OnEnable` before `Instantiate` returns, with every value already copied, and
  `Start` before their first `Update`. Set values on the copy right after `Instantiate`, or in its own `Start`.
- `Instantiate(original, parent)` keeps the original's local position, rotation and scale, under `parent` (or at the
  top level). `Instantiate(original, position, rotation, parent)` places the copy at a world position and rotation.

`Instantiate` copies any object, not only prefabs: pass an object of the scene to clone it.

<!-- fragment -->
```csharp
GameObject twin = Scene.Instantiate(GameObject, Transform.Parent);   // a copy of this object, next to it
```

A copy made by a script is a plain object, not linked to the prefab, and it is not saved with the scene.

The first copy of a big prefab can make its frame long: its models and textures are read and sent to the graphics card
the first time they are drawn. `await Assets.Preload(Projectile);` (in `Start`, say) does that work ahead, a little
each frame (see [Loading assets ahead](scenes.md#loading-assets-ahead)).

### The prefab itself

The object in a prefab slot is the prefab's own top object, not a copy in the scene. Its `IsPrefab` is true and its
components never run. You can read it, and even change it to affect the copies made after that, but those changes last
only until you press Stop: the prefab file is never changed by a running game.

## Prefabs in the scene file

For the curious, a placed copy is saved in the `.scene` file as one entry with `"prefab"` (the prefab's ID), its own
position and rotation, and two lists: `"overrides"` (each changed value) and `"added"` (components it added). The top
object's scale, Active, Static and layer are there only where they differ from the prefab's. Child objects it added
follow as ordinary entries. Prefab files use the same layout as scenes, with one object at the top.
