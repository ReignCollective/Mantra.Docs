# Editing UI in the Scene view

Game UI (see [Game UI](../components/ui.md)) is built from objects under a Canvas. Besides the Properties panel, the
Scene view and the Game view let you see it, select it and place it with the mouse.

## Where the UI is in the Scene view

A screen canvas belongs to the game's screen, not to the 3D world, so the Scene view shows it as a flat rectangle
standing in the world:

- One unit per pixel, laid out for the **Game view's size** (its resolution menu: Free Aspect, 1920 x 1080, a portrait
  phone and so on). Change the Game view's resolution and the Scene view follows.
- Its bottom-left corner is at the world's origin, and it faces the default camera, so X is right and Y is up.
- It is drawn with the scene (objects in front of it hide it), but it is never lit: it looks as it does in the game.

A 1920 x 1080 canvas is 1920 units wide, far bigger than most 3D scenes. To get to it, select the Canvas (or any object
under it) in the Hierarchy and press **F**: the view frames it. To get it out of the way while working on the 3D scene,
hide the Canvas with its eye in the Hierarchy (see [Hiding and locking objects](scene-visibility.md)).

## 2D mode

The **2D** button in the Scene view's toolbar switches to a flat view that looks straight at the X/Y plane, without
perspective. It is the easiest way to work on UI, and on 2D games:

- The right mouse button and Alt + drag pan instead of turning the view; the wheel zooms.
- **F** frames the selection as usual.
- Press **2D** again to go back to the 3D view, at the angle you left it.
- Clicking an arrow of the [View Gizmo](scene-view.md#the-view-gizmo) also leaves 2D mode, turning to that side.
- Behind everything is a flat dark gray (#191919) instead of the scene's sky, so UI and gizmos stand out. Change the
  color, or turn it off to see the sky, in **File > Settings > Editor > Scene View** (**Solid in 2D** and **2D Color**,
  saved for you on this computer).

## Selecting UI with the mouse

Click a UI object in the Scene view to select it, as you would a 3D object. The topmost object under the pointer is
picked: a label on a button selects the label, and its button is right above it in the Hierarchy. When a UI object and
a 3D object are both under the pointer, the one nearer the camera wins.

While the game is not playing, clicking in the **Game view** selects the UI object there in the same way. While it
plays, clicks go to the game.

## The rect tool

Press **T** (or pick **Rect** in the Transform Mode menu at the top left of the Scene view) to swap the move handle for
the rect tool on the selected UI object:

| Drag | What it does |
| --- | --- |
| Inside the rectangle | Moves it. |
| An edge or its dot | Moves that edge; the opposite edge stays where it is. |
| A corner | Moves that corner; the opposite corner stays. |
| The round pivot | Moves the pivot (what it rotates and scales around). The rectangle stays where it is. Near a corner, an edge's middle or the center, it lands exactly on it. |

While moving or resizing, edges and middles **snap** to the parent's edges and middle and to the other objects under
the same parent, and a pink guide line shows what they snapped to. Hold **Ctrl** to place freely.

Each drag is one undo step. **Escape** during a drag puts the object back. **Q**, **E** or **R** go back to the move,
rotate or scale handle.

The rect tool changes the same values as the Properties panel's Transform section, whatever the anchors: on a stretched
axis, resizing changes the margins. Objects placed by a layout (see [UI layout](../components/ui-layout.md)) are put
back by the layout, so resize the layout's object instead, or give the object a Layout Element.
