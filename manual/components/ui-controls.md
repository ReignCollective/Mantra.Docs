# UI controls: Button, Toggle, Slider, and pointer events

The controls a player uses in a menu or HUD: **Button**, **Toggle** (a checkbox, or radio buttons with a **Toggle
Group**), **Slider** and **Progress Bar**. They sit on ordinary UI objects under a [Canvas](ui.md), and react to the mouse
while the game plays. Your own components can react to it too, by implementing small interfaces such as
`IPointerClickHandler`.

There is nothing to add to a scene for this to work: clicks reach the UI as soon as a canvas is showing.

## Making controls in the editor

In the Hierarchy, right click > **Create UI** > **Button**, **Toggle**, **Toggle Group**, **Slider** or **Progress
Bar**. Each is a small group of ordinary objects, already wired up:

| Control | What it is made of |
| --- | --- |
| Button | An Image (the button's look) with a Text child, **Label**. |
| Toggle | A **Background** box with a **Checkmark** inside it, and a **Label** to its right. |
| Toggle Group | An object with a Toggle Group and three Toggles under it (Option 1 to 3) that are radio buttons. |
| Slider | A **Background** track, a **Fill Area** with the **Fill**, and a **Handle Slide Area** with the round **Handle**. |
| Progress Bar | A rounded track Image with a **Fill** Image inside it, of type Filled. |

Every part can be restyled, resized or replaced like any other object. To reuse a look, make a [prefab](../scripting/prefabs.md)
of it: a styled button, a settings row, a whole pause menu.

## Making something happen: On Click

A Button has an **On Click** list in the Properties panel; a Toggle and a Slider have **On Value Changed**. Each entry
calls something when the control is used, with no script needed:

1. Press **+** next to **On Click**.
2. Drag an object from the Hierarchy into the new **Call** slot (or click it to pick one).
3. In **Function**, pick what to call on that object or one of its components: a method, such as
   **Game Object > Set Active (bool)**, or a property to set, such as **Image > Fill Amount = float**.
4. Set the **Value** to pass, if the function takes one.

For On Value Changed, functions that take the control's own value (a Toggle's on or off, a Slider's number) can pass it
on: they show **(event value)**, so a Toggle can switch an object on and off, or a Slider can drive a Progress Bar's
Fill Amount directly. **-** removes an entry. The calls run in order, and each is saved with the scene.

Scripts usually use the control's C# event instead (`Button.Clicked`, `Toggle.ValueChanged`,
`Slider.ValueChanged`). Both run: the C# event first, then the list.

## Button

Does something when clicked with the left mouse button.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `OnClick` | `UIEvent` | empty | Calls set up in the Properties panel, run on each click. |

| Member | Description |
| --- | --- |
| `event Action Clicked` | Runs on each click, before `OnClick`. |
| `Click()` | Does what a click does (if the button can be used). |

Plus everything from [Selectable](#looks-and-states-selectable).

## Toggle

On or off. A click flips it. Its **Checkmark** graphic is shown while it is on.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `IsOn` | `bool` | `true` | On or off. Setting it while the game plays runs the change events. |
| `Checkmark` | `Graphic` | the Checkmark | Shown while the toggle is on. |
| `Group` | `ToggleGroup` | none | Makes the toggle one of a group's radio buttons. |
| `OnValueChanged` | `UIEvent<bool>` | empty | Calls run when `IsOn` changes. |

| Member | Description |
| --- | --- |
| `event Action<bool> ValueChanged` | Runs when `IsOn` changes while the game plays, with the new value. |
| `SetIsOnWithoutNotify(bool)` | Sets `IsOn` without running the change events (to show a saved setting). |

## Toggle Group

Toggles whose `Group` is the same Toggle Group are radio buttons: turning one on turns the others off.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AllowSwitchOff` | `bool` | `false` | On: clicking the toggle that is on turns it off, so none may be on. |

| Member | Description |
| --- | --- |
| `ActiveToggle` | The toggle that is on, or null. |
| `Toggles` | The toggles in the group. |
| `SetAllTogglesOff()` | Turns every toggle in the group off. |

## Slider

A value between a minimum and a maximum that the player sets by dragging the handle, or by clicking along the bar.
Grabbing the handle keeps the point you grabbed under the pointer; clicking elsewhere jumps there.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `FillRect` | `RectTransform` | the Fill | Stretched from the start to the value. |
| `HandleRect` | `RectTransform` | the Handle | Placed at the value. |
| `Direction` | `SliderDirection` | `LeftToRight` | Also `RightToLeft`, `BottomToTop`, `TopToBottom`. |
| `MinValue` | `float` | `0` | The value at the start. |
| `MaxValue` | `float` | `1` | The value at the end. |
| `WholeNumbers` | `bool` | `false` | The value snaps to whole numbers (a difficulty from 1 to 5). |
| `Value` | `float` | `0` | Kept between the minimum and maximum. |
| `OnValueChanged` | `UIEvent<float>` | empty | Calls run when the value changes. |

| Member | Description |
| --- | --- |
| `NormalizedValue` | The value from 0 (at the minimum) to 1 (at the maximum). |
| `event Action<float> ValueChanged` | Runs when the value changes while the game plays. |
| `SetValueWithoutNotify(float)` | Sets the value without running the change events. |

The slider moves its fill and handle by their anchors, so each needs its own area to move in (the Fill Area and Handle
Slide Area that Create UI > Slider makes). The handle area is 10 units narrower at each end, so the handle stays over
the track.

## Progress Bar

Not a component of its own: a track Image with a **Fill** Image of type Filled inside it (see [Image](ui.md#image)).
Set the Fill's `FillAmount`, from 0 to 1, from a script or from a Slider's On Value Changed.

## Looks and states (Selectable)

Button, Toggle and Slider share these settings. A control is in one state at a time, and its **Transition** shows the
state on its **Target Graphic** (usually its background Image):

- **Normal**: nothing is happening.
- **Hover**: the pointer is over it.
- **Pressed**: the left button is held down on it.
- **Selected**: it is the selected control (see `UIInput.Selected`) and the player is moving around with the keyboard or
  a gamepad. After a mouse click it is selected but shows Normal (see [UI navigation](ui-navigation.md)).
- **Disabled**: it can't be used, because `Interactable` is off, or a Canvas Group above it has `Interactable` off.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Interactable` | `bool` | `true` | Off: the control can't be used and shows its Disabled look. |
| `TargetGraphic` | `Graphic` | its Image | What the transition changes. |
| `Transition` | `SelectableTransition` | `ColorTint` | `None`, `ColorTint`, `TextureSwap` or `Scale`. |
| `NormalColor` ... `DisabledColor` | color | white, light gray, gray, light blue, half-clear gray | Color Tint: multiplies the Target Graphic's colors in each state. |
| `HoverTexture` ... `DisabledTexture` | texture | none | Texture Swap: the picture the Target Graphic (an Image) shows in each state. None keeps its own. |
| `HoverScale` ... `DisabledScale` | `float` | 1.05, 0.95, 1.05, 1 | Scale: the control's size in each state (its children too). |
| `Navigation` | `NavigationMode` | `Automatic` | How the arrow keys and gamepad move on from it (see [UI navigation](ui-navigation.md#choosing-where-a-move-goes)). |
| `FadeDuration` | `float` | `0.1` | Seconds a Color Tint or Scale change takes. 0 changes at once. |

The look changes only while the game plays; in the editor a control shows its Normal look.

| Member | Description |
| --- | --- |
| `State` | The state the control is in now. |
| `IsInteractable()` | True if it can be used. |
| `Select()` | Makes it the selected control. |

To make your own control, derive from `Selectable`. If you override `OnEnable` or `OnDisable`, call the base method.

## Which part of the UI the pointer hits

Each frame the pointer is tested against the canvases from the top (highest Sort Order first) and, in each canvas, the
graphics from the last one drawn. The first **Image** or **Text** with **Raycast Target** on that the pointer is over is
what it hits. Events go to that object, or to the nearest object above it in the Hierarchy that handles them, so a
click on a button's label reaches the button.

- **Raycast Target** is on for Images and off for Text, so labels let the pointer through to what is under them.
  Turn it off on decoration that should not block clicks.
- A **Canvas Group** with **Blocks Raycasts** off lets the pointer pass through its part of the UI (it still draws).
- A **Canvas Group** with **Interactable** off makes every control under it unusable.

| Canvas Group property | Type | Default | Description |
| --- | --- | --- | --- |
| `Interactable` | `bool` | `true` | Off: the controls under it can't be used and show their Disabled look. |
| `BlocksRaycasts` | `bool` | `true` | Off: the pointer passes through as if the objects were not there. |

## Pointer events in your own components

Implement any of these interfaces on a component of a UI object. Each method gets a `PointerEvent`.

| Interface | Called when |
| --- | --- |
| `IPointerEnterHandler` | The pointer moves onto the object (or one of its children). |
| `IPointerExitHandler` | The pointer leaves the object and its children. |
| `IPointerDownHandler` | A mouse button goes down over the object. |
| `IPointerUpHandler` | That button comes up (wherever the pointer is then). |
| `IPointerClickHandler` | A button goes down and up over the same object, with no drag between. |
| `IBeginDragHandler` | The pointer moves past the drag threshold with a button held on the object. |
| `IDragHandler` | The pointer moves during a drag. Implementing it is what makes an object draggable. |
| `IEndDragHandler` | The drag ends. |
| `IDropHandler` | Something dragged is released over the object. |
| `IScrollHandler` | The mouse wheel turns over the object. |
| `ISelectHandler`, `IDeselectHandler` | The object becomes, or stops being, the selected one. |

Down, click, drop and scroll go to the nearest object up the Hierarchy that handles them. Enter and exit go to every
object the pointer moves onto or off. Every component on the object that implements the interface gets the call;
set `e.Used = true` to stop it there.

| `PointerEvent` | Description |
| --- | --- |
| `Position` | Where the pointer is, in pixels from the screen's bottom-left corner. |
| `Delta` | How far it moved since the last frame. |
| `PressPosition` | Where it was when the button went down. |
| `Button` | `MouseButton.Left`, `Right` or `Middle`. |
| `ClickCount` | 1 for a click, 2 for a double click, and so on. |
| `ScrollDelta` | The wheel's movement, for scroll events. |
| `Hovered` | The object the pointer hits. |
| `Cell`, `PressCell` | On a [tilemap](tilemap.md#clicking-cells): the cell the event is about, and the cell the button went down on. Null otherwise. |
| `Pressed`, `Dragged` | The object that took the press, and the one being dragged. |
| `IsDragging` | True during a drag. |
| `UseDragThreshold` | Set to false in `OnPointerDown` to start a drag on the first move. |
| `Used` | Set to true to stop the event going to more components on the object. |

To turn a screen position into a point in your object's rectangle, use `RectTransform.ScreenPointToLocal`, or
`ContainsScreenPoint` to test it.

Events are sent once per frame while the game plays, after Start and the fixed steps and before `Update`, so a script's
Update sees what the UI did that frame.

## UIInput

A static class for scripts, about the UI's input as a whole.

| Member | Description |
| --- | --- |
| `IsPointerOverUI` | True while the pointer is over a part of the UI it can hit. Check it to ignore clicks meant for a menu. A [sprite that takes pointer events](sprite-renderer.md#clicking-sprites) is not UI. |
| `PointerOver` | The object the pointer hits, or null: a UI element, or where there is no UI, a sprite or tilemap cell that takes pointer events. |
| `PointerCell` | When `PointerOver` is a [tilemap](tilemap.md#clicking-cells)'s object, the cell under the pointer; otherwise null. |
| `Selected` | The selected object (the last control used), or null. |
| `SetSelected(GameObject?)` | Selects an object (null selects nothing). |
| `IsSelectionShown`, `Move`, `Submit`, `Cancel` | Keyboard and gamepad navigation (see [UI navigation](ui-navigation.md#in-scripts)). |
| `Enabled` | Off: the UI ignores all input (a cutscene, a loading screen). On again at every Play. |
| `HasKeyboardFocus` | True while a [Text Field](ui-text-input.md#text-field) has the keyboard. Check it before treating keys as game controls. |
| `Settings` | The project's UI settings (below), for the running game. Scripts may change them. |

## UI settings

**File > Settings > UI**, saved with the project in `ProjectSettings/UI.json`, applied at the next Play:

| Setting | Default | Description |
| --- | --- | --- |
| Drag Threshold | 10 | How far, in pixels, the pointer must move with a button held before it counts as a drag. |
| Double Click (s) | 0.35 | The most time between two clicks for them to count as a double click. |

The **Keyboard and Gamepad** section sets how held directions repeat (see [UI navigation](ui-navigation.md#settings)).

## Example: a pause menu

The menu's buttons are set up from the script here; the same could be done with On Click lists in the Properties panel.

```csharp
using Mantra.Engine;

public sealed class PauseMenu : Component
{
    public GameObject Menu = null!;        // the menu's root object, hidden at the start
    public Button ResumeButton = null!;
    public Slider Volume = null!;
    public Toggle Subtitles = null!;

    protected override void Start()
    {
        Menu.SetActive(false);
        ResumeButton.Clicked += () => Menu.SetActive(false);

        // Show the saved settings without running the change events.
        Volume.SetValueWithoutNotify(0.8f);
        Subtitles.SetIsOnWithoutNotify(true);

        Volume.ValueChanged += v => Debug.Log($"Volume {v:0.00}");
        Subtitles.ValueChanged += on => Debug.Log(on ? "Subtitles on" : "Subtitles off");
    }

    protected override void Update()
    {
        if (Input.WasKeyPressed(KeyCode.Escape))
            Menu.SetActive(!Menu.ActiveSelf);
    }
}
```

## Example: ignoring clicks on the UI

A game script that places a marker where the player clicks in the world, except when the click landed on the UI.

```csharp
using Mantra.Engine;

public sealed class ClickToMark : Component
{
    protected override void Update()
    {
        if (!Input.WasMouseButtonPressed(MouseButton.Left) || UIInput.IsPointerOverUI)
            return;

        Debug.Log($"Clicked the world at {Input.MousePosition}");
    }
}
```

## Example: a draggable inventory item

Drags an icon with the pointer and reports where it was dropped. Put `DraggableItem` on the icon's object (an Image),
and `DropSlot` on the slots it can be dropped on.

```csharp
using System.Numerics;
using Mantra.Engine;

public sealed class DraggableItem : Component, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Vector2 _start;

    public void OnBeginDrag(PointerEvent e)
    {
        _start = GameObject.RectTransform!.AnchoredPosition;

        // Let the pointer through to the slots under the icon while it is carried.
        GameObject.GetComponent<Image>()!.RaycastTarget = false;
    }

    public void OnDrag(PointerEvent e)
    {
        // The pointer moves in screen pixels; the canvas may be scaled.
        Canvas? canvas = FindCanvas();
        float scale = canvas?.ScaleFactor ?? 1f;
        GameObject.RectTransform!.AnchoredPosition += e.Delta / scale;
    }

    public void OnEndDrag(PointerEvent e)
    {
        GameObject.GetComponent<Image>()!.RaycastTarget = true;

        // Back to where it was, unless it was let go over a slot (see DropSlot).
        if (e.Hovered?.GetComponent<DropSlot>() is null)
            GameObject.RectTransform!.AnchoredPosition = _start;
    }

    private Canvas? FindCanvas()
    {
        for (Transform? t = Transform; t is not null; t = t.Parent)
        {
            if (t.GameObject.GetComponent<Canvas>() is { } canvas)
                return canvas;
        }

        return null;
    }
}

public sealed class DropSlot : Component, IDropHandler
{
    public void OnDrop(PointerEvent e)
    {
        Debug.Log($"{e.Dragged?.Name} dropped on {GameObject.Name}");
    }
}
```

## More

Clicking canvases in the 3D world is on [UI in the 3D world](ui-world.md). Keyboard and gamepad navigation is on
[UI navigation](ui-navigation.md), text fields and dropdowns on [UI text input](ui-text-input.md), scroll views on
[UI scrolling](ui-scrolling.md), and layout groups on [UI layout](ui-layout.md).
