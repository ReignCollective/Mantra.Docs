# The Scene view

The Scene view is where you look at and arrange your scene while editing. It has its own camera, separate from the
cameras in the scene: moving it never changes what the game shows.

The dropdown at the left of its toolbar picks how the view draws the scene: lit as in the game, unlit, as a wireframe,
and more. See [Scene view draw modes](draw-modes.md). Beside it, the **Probes** menu outlines
[probe volumes and reflection probes](../components/probes.md#seeing-probes-in-the-scene-view), and the **Occlusion**
menu turns [occlusion culling](../components/occlusion-culling.md#in-the-scene-view) on, off or frozen, or outlines
what it leaves out and shows what it checked against, to see what it leaves out.

## Exposure

The Scene view is exposed like the game's camera, so the lit view looks like the game. The **Exposure** dropdown picks:

- **Exposure: Camera** (the default): the game camera's exposure. When that camera is on
  [auto exposure](../components/auto-exposure.md), the view adapts to what it sees, like the game does. When the scene
  has no camera, the view adapts on its own, so a sunlit scene is not blown out.
- **Exposure: Fixed**: the camera's Exposure value, never adapting (0 with no camera). Handy while you light a scene,
  because the picture holds still as you change lights.

The **Meter** button shows the [exposure meter](../components/auto-exposure.md#the-exposure-meter) over the view. Both
are view settings, saved with the editor's layout, never in the scene.

## Moving the view

| To | Do this |
| --- | --- |
| Orbit around what you are looking at | Alt + left-drag, or drag on the View Gizmo |
| Pan | Middle-drag |
| Zoom | The mouse wheel, or Alt + right-drag |
| Frame the selection | **F** |

## Placing models and prefabs

Drag a model or a prefab from the Assets panel into the Scene view to add it to the scene. While you drag, a
see-through copy of it stands where it will land (on the surface under the pointer, or on the ground), so you can see
its size and place before you let go. Drag back out of the view to cancel: the copy goes away and nothing is added.
There is no copy while the game is playing.

## Selecting objects

Click an object to select it; Ctrl+click (or Shift+click) adds it to the selection or takes it out. A click selects
the surface under the pointer, tested against the object's own triangles, so no collider is needed and a big model
(a whole room imported as one mesh) only takes the clicks that land on it: from inside a room, a click on a desk
selects the desk. Clicking where nothing is drawn, such as the sky, clears the selection.

Objects made [unpickable in the Hierarchy](scene-visibility.md) are skipped: the click goes on to what is behind them.

## Moving and rotating objects

The handles on the selected object move and rotate it. The menus at the top left of the Scene view pick how they work.
They fade away while the pointer is elsewhere or still; right-click one and pick **Pin** to keep it showing.

The **Transform Mode** menu picks the handle: **Move** (`Q`), **Rotate** (`E`), or **Rect** (`T`) for
[UI objects](ui-editing.md#the-rect-tool). Drag an arrow to move along one axis, a small square to move in a plane, or a
ring to rotate. Each drag is one undo step, and **Escape** during a drag puts the object back.

The **Transform Space** menu above it picks which way the handles point:

- **World** (the default): along the world's axes, however the object is turned. The green arrow is always straight up.
- **Local**: along the object's own axes, so you can slide a crate along the ramp it lies on or turn a leaning
  pole around its own length.

With several objects selected, the handles sit on the last one selected and, in Local, follow that one's axes. A move
takes all of them the same way, so they stay together. A rotation turns each object in place: around the same world
axis in World, each around its own axis in Local.

Local also turns the handle on a spline's points, to the axes of the spline's object. Like the other view settings, the
choice is saved with the editor's layout.

## The View Gizmo

The View Gizmo in the top-right corner of the Scene view always shows which way the world's axes point from where you
are looking. Mantra is left-handed, with +Y up and +Z forward.

- Six arrows turn with the view: **X** (red), **Y** (green) and **Z** (blue) point the positive way and carry their
  letter; the paler, unlabeled arrows point the negative way. Arrows nearer to you are drawn over the ones further away.
- **Click an arrow** to look at the scene from that side, toward what the view is looking at. The view turns there
  smoothly, keeping its distance. While the pointer is on an arrow it turns yellow and points the other way, toward
  the middle: the way you will be looking once you click it.
- **Click the cube** in the middle to switch between perspective and orthographic.
- **Drag** anywhere on the gizmo to orbit the view, like Alt + left-drag.
- **Right-click** it for a menu with every view by name, the projection switch, and **Hide**. To bring a hidden gizmo
  back, right-click an empty part of the Scene view and pick **Show View Gizmo**.

The line under the gizmo names the view. It says **Persp** or **Ortho**, with the side's name in front when the view
looks straight along an axis (**Top Ortho**, for example), or **2D** in 2D mode.

Each arrow gives the view from the side it points to:

| Arrow | View | You look along |
| --- | --- | --- |
| Y | Top | -Y, down, with +X to the right and +Z up the screen |
| -Y | Bottom | +Y, up |
| -Z | Front | +Z, the way a new scene's view faces |
| Z | Back | -Z |
| X | Right | -X |
| -X | Left | +X |

Top and Bottom keep the quarter turn nearest the way you were facing, so the view only tips over and stays square to
the world.

## Perspective and orthographic

In **perspective**, things further away look smaller, as they do in the game. In **orthographic**, they do not: lines
that are parallel in the scene stay parallel on screen, and sizes can be compared anywhere in the view. Orthographic
is handy for lining objects up along an axis, for example in the Top or Front view.

Switching keeps the same amount of the scene in view around the point you are looking at. Zooming and panning work the
same in both. This is a setting of the Scene view only. A camera in the scene has its own **Projection**.

## 2D mode and the gizmo

The **2D** button in the Scene view's toolbar shows the X/Y plane straight on, always orthographic (see
[Editing UI in the Scene view](ui-editing.md#2d-mode)). The View Gizmo still shows the axes there:

- Clicking an arrow leaves 2D mode and turns to that side, keeping the perspective or orthographic choice you had in
  3D.
- Clicking the cube leaves 2D mode in perspective, still looking straight at the X/Y plane.
- Pressing **2D** again returns to the 3D view at the angle you left it.
