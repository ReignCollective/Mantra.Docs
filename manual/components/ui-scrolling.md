# UI scrolling: Scroll View, Scrollbar, Rect Mask and Virtual List

For anything bigger than the space it has: an inventory, a list of saved games, a shop, a long piece of text, a map
to pan around. A **Scroll View** shows part of its content through a window and lets the player move it with the mouse
wheel, by dragging, or with **Scrollbars**. A **Rect Mask** does the clipping, and a **Virtual List** handles lists of
thousands of items.

## Making one in the editor

In the Hierarchy, right click > **Create UI** > **Scroll View**. You get:

| Object | What it is |
| --- | --- |
| Scroll View | The Scroll View component and a dark background Image. |
| Viewport | The window the content shows through, with a Rect Mask. It leaves room on the right for the scrollbar. |
| Content | What scrolls. It is as wide as the viewport and grows down from the top as you add things to it, with a Vertical Layout and a Content Size Fitter. |
| Scrollbar | A vertical Scrollbar down the right side. It hides while everything fits. |

Put your items under **Content**, such as buttons, rows or text. Each item keeps its own height, the layout stacks them,
and the content grows to fit. Press Play and scroll.

**Create UI** > **Virtual List** makes the same set for very long lists (see [Virtual List](#virtual-list)), and
**Scrollbar** and **Rect Mask** make those on their own.

## Scroll View

Moves its **Content** inside its **Viewport**. While the game plays, the player can:

- turn the **mouse wheel** over it,
- **drag** the content. It keeps gliding when let go and slows down. A drag that starts on a button scrolls the list and
  doesn't click the button.
- use its **scrollbars**: drag the handle, or click beside it to move a page.

Past the top or bottom, the content stretches a little and springs back (**Elastic**). It can stop at the edges instead
(**Clamped**), or move freely (**Unrestricted**, for a map).

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Content` | `RectTransform` | | What scrolls. Usually a child of the viewport. |
| `Viewport` | `RectTransform` | | The window the content shows through, with a Rect Mask. If empty, the Scroll View's own object is used. |
| `Horizontal` | `bool` | `false` | The content can move left and right. |
| `Vertical` | `bool` | `true` | The content can move up and down. |
| `MovementType` | `ScrollMovement` | `Elastic` | What happens at the edges: `Elastic`, `Clamped` or `Unrestricted`. |
| `Elasticity` | `float` | `0.1` | Elastic: roughly how many seconds the content takes to spring back. |
| `Inertia` | `bool` | `true` | Content let go while moving keeps gliding. |
| `DecelerationRate` | `float` | `0.135` | Inertia: how much of its speed the content keeps each second. 0 stops at once. |
| `ScrollSensitivity` | `float` | `40` | How far one step of the mouse wheel scrolls, in UI units. |
| `HorizontalScrollbar` | `Scrollbar` | | The scrollbar along the bottom. |
| `VerticalScrollbar` | `Scrollbar` | | The scrollbar down the side. |
| `HorizontalScrollbarVisibility` | `ScrollbarVisibility` | `AutoHide` | `Permanent`, or `AutoHide`: switched off while the content fits that way. |
| `VerticalScrollbarVisibility` | `ScrollbarVisibility` | `AutoHide` | The same, for the vertical scrollbar. |
| `OnValueChanged` | `UIEvent<Vector2>` | empty | Calls set up in the Properties panel, run when the content moves. |

| Member | Description |
| --- | --- |
| `Vector2 NormalizedPosition` | Where the content is scrolled to, each axis from 0 to 1. `(0, 1)` is the top-left and `(0, 0)` the bottom-left. Set it to jump there. |
| `Vector2 Velocity` | How fast the content is moving, in UI units per second. |
| `event Action<Vector2> ValueChanged` | Runs when the content moves, with the normalized position, before `OnValueChanged`. |
| `ScrollTo(RectTransform target)` | Scrolls just far enough for an item inside the content to show. |
| `StopMovement()` | Stops any gliding or springing back. |

```csharp
using System.Numerics;
using Mantra.Engine;

public sealed class ChatLog : Component
{
    public ScrollView Log = null!;
    public GameObject LinePrefab = null!;   // a row with a Text on it

    public void Add(string message)
    {
        GameObject line = Scene.Instantiate(LinePrefab, Log.Content!);
        line.GetComponent<Text>()!.Value = message;
        Log.NormalizedPosition = new Vector2(0f, 0f);   // keep the newest line in view, at the bottom
    }
}
```

## Scrollbar

A bar with a handle that shows how far through something you are, and how much of it shows. A Scroll View sets its
scrollbars' value and handle size. A Scrollbar also works on its own, the way a Slider does, for example as a page picker.
**Create UI** > **Scrollbar** makes a track Image with a **Sliding Area** holding the **Handle**.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `HandleRect` | `RectTransform` | | The handle. The scrollbar stretches it to `Size` and places it at `Value` inside its parent. |
| `Direction` | `SliderDirection` | `BottomToTop` | Which way the value grows. A vertical list's scrollbar uses `BottomToTop`, so 1 is the top of the list. |
| `Value` | `float` | `0` | Where the handle is, from 0 to 1. |
| `Size` | `float` | `0.2` | The handle's length as a share of the bar, from 0 to 1. |
| `NumberOfSteps` | `int` | `0` | More than 1: the value only stops at that many evenly spread places. |
| `OnValueChanged` | `UIEvent<float>` | empty | Calls run when the value changes. |

| Member | Description |
| --- | --- |
| `event Action<float> ValueChanged` | Runs when the value changes while the game plays. |
| `SetValueWithoutNotify(float value)` | Sets the value without running the change events. |

Plus everything from [Selectable](ui-controls.md#looks-and-states-selectable): its looks per state and `Interactable`.

## Rect Mask

Clips the objects under it to its rectangle. Anything outside it doesn't show and can't be clicked. A Scroll View's
viewport has one, but it is useful on its own too: a minimap frame, a reveal animation that grows a mask, or a
card that hides what slides out of it. Masks inside masks clip to the area they share. It has no settings.

- The clip is a rectangle lined up with the canvas, with a soft edge one pixel wide. If the masking object is rotated,
  its bounding box is used.
- Objects completely outside the mask are not drawn at all. A long list costs only what shows, and the mask adds no
  extra draw call.

## Virtual List

A Scroll View with a regular layout keeps every item alive. That works well for hundreds of items. For thousands, such
as a big inventory, a server browser or a high score table, a **Virtual List** keeps only the rows that show. As the list
scrolls, rows that leave the view are reused for the ones coming in. A list of 100,000 then costs about what a screenful
does.

Put it on a Scroll View's **Content** instead of the layout. **Create UI** > **Virtual List** sets it up, with a **Row**
template under the content. Then give it a **Count** and fill each row in when it shows:

```csharp
using Mantra.Engine;

public sealed class Inventory : Component
{
    public VirtualList List = null!;

    private readonly string[] _items = new string[5000];

    protected override void Start()
    {
        for (int i = 0; i < _items.Length; i++)
            _items[i] = $"Item {i + 1}";

        List.ItemShown += (row, index) =>
            row.Transform.GetChild(0).GameObject.GetComponent<Text>()!.Value = _items[index];
        List.Count = _items.Length;
    }
}
```

Rows are stacked top to bottom, all **Item Height** high and as wide as the content, less the padding. Rows only
exist while the game plays. In the editor you see the template.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Template` | `GameObject` | | The row to copy: a prefab, or an object under the content (switched off while the game plays). |
| `Count` | `int` | `0` | How many rows the list has. |
| `ItemHeight` | `float` | `40` | Each row's height, in UI units. |
| `Spacing` | `float` | `4` | The gap between rows. |
| `Padding` | `float` | `8` | Space around the rows, on every side. |

| Member | Description |
| --- | --- |
| `event Action<GameObject, int> ItemShown` | Runs when a row object starts showing an item: set its text, icon and so on here. |
| `Refresh()` | Fills in every showing row again, when the items changed but not how many there are. |
| `RowFor(int index)` | The row object showing an item, or null while that item is scrolled out of view. |
| `ScrollToItem(int index)` | Scrolls just far enough for an item to show. |
| `ItemTop(int index)` | How far from the content's top an item's row starts. |

A row object is reused for other items, so set everything that differs between items in `ItemShown`, not only what
changed.

## Building one in code

`UIControls.CreateScrollView(parent)` and `UIControls.CreateVirtualList(parent)` make the same objects as the Create UI
menu, and `UIControls.CreateScrollbar(parent, vertical)` makes a scrollbar.

```csharp
using System.Numerics;
using Mantra.Engine;

public sealed class LevelSelect : Component
{
    protected override void Start()
    {
        ScrollView scroll = UIControls.CreateScrollView(Transform);
        ((RectTransform)scroll.Transform).SizeDelta = new Vector2(360f, 480f);

        for (int i = 1; i <= 30; i++)
        {
            Button level = UIControls.CreateButton(scroll.Content!, $"Level {i}");
            level.RectTransform.SizeDelta = new Vector2(0f, 48f);
            int number = i;
            level.Clicked += () => Debug.Log($"Load level {number}");
        }
    }
}
```
