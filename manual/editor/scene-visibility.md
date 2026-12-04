# Hiding and locking objects in the Scene view

When a scene gets busy, you often want to work on one part of it without the rest in the way: a ceiling that hides the
room below it, a big terrain under a few small props, or a UI canvas in front of everything. Two buttons at the left of
every row in the Hierarchy panel help with that.

| Button | What it does |
| --- | --- |
| Eye | Hides the object in the Scene view. |
| Pointer | Stops clicks in the Scene view from selecting the object. A click goes through it to whatever is behind. |

Both buttons only change what you see and click while editing. They never change the scene itself:

- The Game view, Play mode and your built game always show and use every object as usual.
- Toggling them is not an undo step, and it never marks the scene as having unsaved changes.
- Scripts cannot see them. To turn an object off in the game, clear **Active** in its Properties, or set
  `gameObject.SetActive(false)` from a script.

## Using the buttons

The buttons stay out of the way until you need them: hold the pointer over a row and they appear, faint. Once an object
is hidden or unpickable, its button is always drawn, crossed out, so you can tell at a glance what is switched off.

- **Click** a button to turn it off for the object **and everything under it**. Click again to turn it back on.
- **Alt+click** to change only that object. Its children keep their own state.
- When several rows are selected and you click a button on one of them, every selected object follows.
- On a scene's own row (shown when more than one scene is open), the button turns off every object in that scene, or
  turns them all back on when any is off.

A parent that is on but has something switched off below it shows a faint crossed-out button, so a hidden child is not
lost inside a collapsed branch.

To turn everything back on at once, right-click in the Hierarchy and pick **Show All** or **Make All Pickable**.

## What a hidden object does in the Scene view

- Its mesh or terrain (with the terrain's foliage) is not drawn, and it casts no shadow.
- It cannot be clicked, and things you drag from the Assets panel do not land on it.
- Its collider outlines are not drawn when the Scene view shows every collider.
- A hidden light still lights the scene. Only its own mesh, if it has one, goes away, so hiding a lamp post keeps the
  room looking the same.
- You can still select it in the Hierarchy. Its move handle shows, and **F** frames it.

An unpickable object is drawn as usual. It just cannot be selected, or receive a dropped material, by clicking in the
Scene view. Select it in the Hierarchy instead.

## Where the state is kept

The buttons are a personal working aid, so their state is kept for you alone. It is saved per project, on your
computer, in `Library/SceneVisibility.json`, and remembered for each scene file. It survives closing the editor and
entering and leaving Play mode. It is never written into the scene file, so it does not show up for teammates or in
version control.
