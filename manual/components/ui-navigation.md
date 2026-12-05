# UI navigation: keyboard and gamepad

Players can use every menu without a mouse. The arrow keys, the gamepad's D-pad or its left stick move the
**selection** from control to control. **Submit** (Enter, Space, or the gamepad's south button) uses the selected
control, and **Cancel** (Escape, or the gamepad's east button) closes an open dropdown list or goes back. It works out of
the box: controls find their neighbors from where they are on the screen.

## How it works

- **Selected**: one control at a time is the selected one (`UIInput.Selected`). A click selects what it hits, and moves
  select the next control.
- **The highlight**: while the player uses the keyboard or a gamepad, the selected control shows its **Selected** look
  (a light blue tint by default, see [Looks and states](ui-controls.md#looks-and-states-selectable)). Moving or clicking
  the mouse hides it. The next move or Submit only shows it again, so the player sees where they are before anything
  happens.
- **Starting**: set a canvas's **First Selected** to the control to start on. It is selected, with the highlight, when
  the canvas is switched on (when the game starts, or a menu opens). While nothing is selected, the first move selects
  it. A canvas without one ignores moves until the player clicks something, so arrow keys meant for the game don't
  wander into the HUD.
- **Held**: holding a direction moves once, then again after a short delay, then steadily (see
  [settings](#settings)).
- **Typing**: while a [Text Field](ui-text-input.md#text-field) is being typed into, the keys are the field's. Moving
  onto a field only selects it (and so does a canvas's First Selected). Submit starts typing, and Enter or Escape
  stops, leaving the field selected.

## What each control does

| Control | Moves | Submit |
| --- | --- | --- |
| Button | Moves on | Clicks it |
| Toggle | Moves on | Turns it on or off |
| Slider | Along the bar: changes the value by a tenth of the range (by 1 with Whole Numbers). Across: moves on. | — |
| Scrollbar | Along the bar: moves the handle a step. Across: moves on. | — |
| Dropdown | Moves on. While its list is open, moves stay in the list. | Opens the list. In the list, Submit picks the option. |
| Text Field | Moves on (while not typing) | Starts typing |

Cancel closes an open dropdown list without a change, back on the dropdown. Otherwise it goes to the selected control
and the objects above it (see [your own components](#in-your-own-components)).

Moving onto a control inside a [Scroll View](ui-scrolling.md) scrolls it into view.

## Choosing where a move goes

Every control has a **Navigation** setting, under the [Selectable](ui-controls.md#looks-and-states-selectable) settings:

| `NavigationMode` | Description |
| --- | --- |
| `Automatic` | The nearest control in that direction, the most in line first. The default. |
| `Horizontal` | Automatic, left and right only (a row of tabs). |
| `Vertical` | Automatic, up and down only (a list). |
| `Explicit` | The controls set in **Select On Up**, **Down**, **Left** and **Right**. An empty one leaves the selection where it is. |
| `None` | The selection never moves on from it, and moves from other controls skip it. |

Controls that can't be used (`Interactable` off, or under a Canvas Group with `Interactable` off) are skipped.

| Member | Description |
| --- | --- |
| `Navigation` | How a move goes on from this control. |
| `SelectOnUp`, `SelectOnDown`, `SelectOnLeft`, `SelectOnRight` | Explicit: the control each direction selects. |
| `FindSelectable(MoveDirection direction)` | The control a move that way would select, or null. |

| Canvas property | Type | Description |
| --- | --- | --- |
| `FirstSelected` | `Selectable` | Selected when the canvas is switched on, and by the first move while nothing is selected. |

## The keys and buttons

They are three [input actions](../scripting/input.md#the-default-actions), so players can rebind them on the
**Input** page of **File > Settings**:

| Action | Default bindings |
| --- | --- |
| `UI/Navigate` | The arrow keys, the gamepad's D-pad, its left stick |
| `UI/Submit` | Enter, keypad Enter, Space, the gamepad's south button |
| `UI/Cancel` | Escape, the gamepad's east button |

A project made before these existed gets them added to its `InputActions.json` the next time it opens.

## Settings

**File > Settings > UI > Keyboard and Gamepad**, saved with the project in `ProjectSettings/UI.json`:

| Setting | Default | Description |
| --- | --- | --- |
| Repeat Delay (s) | 0.4 | How long a direction is held before the selection starts moving on by itself. |
| Repeat Every (s) | 0.1 | The time between moves after that, while it is still held. |

Scripts can change them in `UIInput.Settings` (`NavigationRepeatDelay`, `NavigationRepeatRate`).

## In scripts

| Member of `UIInput` | Description |
| --- | --- |
| `Selected`, `SetSelected(GameObject?)` | The selected object, and selecting one (null selects nothing). |
| `IsSelectionShown` | True while the selected control shows its highlight (keyboard or gamepad in use). |
| `Move(MoveDirection direction)` | Moves the selection one step, as an arrow key does. |
| `Submit()`, `Cancel()` | Press Submit or Cancel, as Enter and Escape do. |
| `WasCancelUnused` | True on the frame the player pressed Cancel and the UI had no use for it: no dropdown list was open, no control above the selection handles Cancel, and no text field was being typed into. Check it to open a pause menu or go back, so one press doesn't also close a list. |

For menus with several screens (main menu, settings, a pause menu), the [Menu Screens](ui-menus.md) component does
this for you.

A pause menu that keyboard and gamepad players can use straight away:

```csharp
using Mantra.Engine;

public sealed class PauseMenu : Component
{
    public GameObject Menu = null!;          // a Canvas whose First Selected is its Resume button
    public Button Resume = null!;

    protected override void Start()
    {
        Menu.SetActive(false);
        Resume.Clicked += Close;
    }

    protected override void Update()
    {
        if (!Menu.ActiveSelf && UIInput.WasCancelUnused)
            Menu.SetActive(true);   // its First Selected is selected and highlighted
    }

    private void Close()
    {
        Menu.SetActive(false);
        UIInput.SetSelected(null);
    }
}
```

## In your own components

Three interfaces take navigation events, like the [pointer events](ui-controls.md#pointer-events-in-your-own-components):

| Interface | Called |
| --- | --- |
| `IMoveHandler.OnMove(MoveEvent e)` | On the selected object, before the selection moves on. Call `e.Use()` to keep the selection where it is (a slider taking Left and Right does). `e.Direction` is the `MoveDirection`, `e.Vector` the same as a vector. |
| `ISubmitHandler.OnSubmit()` | On the selected object, or the nearest object above it that handles it. |
| `ICancelHandler.OnCancel()` | The same, for Cancel. |

A control that changes a number with Left and Right, and resets it on Submit:

```csharp
using Mantra.Engine;

public sealed class Stepper : Selectable, IMoveHandler, ISubmitHandler
{
    public int Value { get; set; } = 5;
    public Text? Label { get; set; }

    void IMoveHandler.OnMove(MoveEvent e)
    {
        if (e.Direction is MoveDirection.Left or MoveDirection.Right)
        {
            Value += e.Direction == MoveDirection.Right ? 1 : -1;
            if (Label is not null)
                Label.Value = Value.ToString();
            e.Use();   // Up and Down still move on
        }
    }

    void ISubmitHandler.OnSubmit()
    {
        Value = 5;
        if (Label is not null)
            Label.Value = Value.ToString();
    }
}
```
