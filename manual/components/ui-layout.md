# UI layout: rows, columns, grids and fitters

Layout components place and size UI objects for you, so a menu keeps its shape when buttons are added, removed or
renamed, and a list grows as items are spawned into it. They work on ordinary objects under a [Canvas](ui.md):

| Component | What it does |
| --- | --- |
| **Horizontal Layout** | Places the objects under it in a row, left to right. |
| **Vertical Layout** | Places the objects under it in a column, top to bottom. |
| **Grid Layout** | Places the objects under it in a grid of equal cells. |
| **Layout Element** | On an object in a layout: overrides the sizes it asks for, or takes it out of the layout. |
| **Content Size Fitter** | Sizes its object to its content: a label to its text, a list to its items. |
| **Aspect Ratio Fitter** | Keeps its object at a width-to-height ratio. |
| **Safe Area** | Keeps its object clear of a phone's notch, rounded corners and gesture bar. |

They are in the Add Component menu under **UI > Layout**. In the Hierarchy, right click > **Create UI** >
**Horizontal Layout**, **Vertical Layout**, **Grid Layout** or **Safe Area** makes an object with one, ready to put
things under.

Layout runs as part of placing the canvas, once per frame, and only on frames where something in the UI changed. A
layout that has nothing new to do costs nothing.

## Placed objects are read-only

A layout sets the anchors, position and size of the objects it places, every time the UI changes. While it does, those
rows are read-only in the Properties panel, with a note saying which layout places the object (for example, "Placed by
the Vertical Layout on Menu"). Rotation, scale and the pivot stay yours. A fitter sets only the size, so the position
stays editable. To place one object by hand inside a layout, give it a Layout Element with **Ignore Layout** on.

Objects that are inactive are left out, so hiding a button closes the gap it leaves.

## How sizes are decided

Every object in a row or column asks for three sizes along each axis:

- **Min**: the layout never makes it smaller than this.
- **Preferred**: the size it gets when there is room.
- **Flexible**: its share of any room left over. 0 takes none, and 2 takes twice what 1 takes.

Where they come from:

| Object | Min | Preferred | Flexible |
| --- | --- | --- | --- |
| A Text | 0 | The width of its longest line, and the height of its lines at the width it is given (wrapped text gets taller as it gets narrower). | 0 |
| An Image with a texture (Simple or Filled) | 0 | The texture's size in pixels. | 0 |
| A plain-color or Sliced Image | 0 | 0 | 0 |
| An object with a layout | Its children's mins plus padding and spacing. | Its children's preferred sizes plus padding and spacing. | Its children's. |
| Anything, with a Layout Element | The Layout Element's values, where they are 0 or more. | | |

The layout then shares out its room along its direction:

1. With less room than the children prefer, each shrinks from its preferred size toward its min, all by the same
   fraction.
2. With more room, the spare room goes to flexible children by weight. With **Expand Child Width** (or Height) on,
   every child counts as at least 1 flexible.
3. If no child is flexible, the children are lined up by **Child Alignment**, and the rest of the room stays empty.

Across its direction, each child gets the room there is: all of it when it is flexible, otherwise up to its preferred
size.

## Horizontal Layout and Vertical Layout

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `PaddingLeft`, `PaddingRight`, `PaddingTop`, `PaddingBottom` | `float` | `0` | Empty room inside each edge, in UI units. |
| `Spacing` | `float` | `0` | The gap between children. Negative values overlap them. |
| `ChildAlignment` | `ChildAlignment` | `UpperLeft` | Where the children go when they don't fill the layout: one of nine spots, `UpperLeft` to `LowerRight`. |
| `ControlChildWidth` | `bool` | `true` | On: the layout sets its children's widths. Off: they keep their own, and the layout only places them. |
| `ControlChildHeight` | `bool` | `true` | The same, for heights. |
| `ExpandChildWidth` | `bool` | `true` | On: children share the spare width (each counts as at least 1 flexible). |
| `ExpandChildHeight` | `bool` | `true` | On: children share the spare height. |
| `ReverseArrangement` | `bool` | `false` | On: the last child comes first. |

With the defaults, children fill the layout evenly, like the buttons of a toolbar. For a column of buttons that keep
their height, turn **Expand Child Height** off and give each a Layout Element with a **Preferred Height**, or turn
**Control Child Height** off and size them yourself.

## Grid Layout

Every child is sized to **Cell Size**.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `PaddingLeft`, `PaddingRight`, `PaddingTop`, `PaddingBottom` | `float` | `0` | Empty room inside each edge. |
| `CellSize` | `Vector2` | `100, 100` | Every child's width and height. |
| `Spacing` | `Vector2` | `0, 0` | The gap between cells, across and down. |
| `StartCorner` | `GridCorner` | `UpperLeft` | The corner the first child goes in. |
| `StartAxis` | `GridAxis` | `Horizontal` | `Horizontal` fills a row, then the next row. `Vertical` fills a column, then the next. |
| `ChildAlignment` | `ChildAlignment` | `UpperLeft` | Where the block of cells goes when it doesn't fill the object. |
| `Constraint` | `GridConstraint` | `Flexible` | `Flexible`: as many columns as fit the width. `FixedColumnCount` or `FixedRowCount`: `ConstraintCount` of them. |
| `ConstraintCount` | `int` | `2` | The number of columns or rows, for a fixed constraint. |

## Layout Element

Overrides the sizes an object asks a layout for. A value below 0 is not set (the inspector shows -1), and the object's
own size is used.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `IgnoreLayout` | `bool` | `false` | On: layouts leave this object alone; it keeps its own anchors and size. |
| `MinWidth`, `MinHeight` | `float` | `-1` | The layout never makes it smaller. |
| `PreferredWidth`, `PreferredHeight` | `float` | `-1` | The size it gets when there is room. |
| `FlexibleWidth`, `FlexibleHeight` | `float` | `-1` | Its share of spare room. |

## Content Size Fitter

Sizes its own object to its content, on each axis you choose:

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `HorizontalFit` | `FitMode` | `Unconstrained` | `Unconstrained` leaves the width alone. `MinSize` or `PreferredSize` sets it from the content. |
| `VerticalFit` | `FitMode` | `PreferredSize` | The same, for the height. |

Two common uses:

- **A label or speech bubble that grows with its text.** Put a Content Size Fitter next to the Text, with
  **Horizontal Fit** on Preferred Size for one line that gets wider, or only **Vertical Fit** for a fixed width that
  wraps and gets taller.
- **A list that grows with its items.** Put it next to a Vertical Layout. Each item spawned into the list makes it
  taller.

Fit an axis only where the object's anchors are together. On a stretched axis the parent decides the size. Inside a row
or column that controls that axis, the layout decides it, and the fitter leaves it alone.

## Aspect Ratio Fitter

Keeps its object at a width-to-height ratio, such as a 16:9 video panel or a square portrait.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AspectMode` | `AspectMode` | `WidthControlsHeight` | `WidthControlsHeight`: the height follows the width. `HeightControlsWidth`: the other way. `FitInParent`: as big as fits inside the parent, centered (letterboxed). `EnvelopeParent`: as small as covers the parent, centered (cropped). `None`: does nothing. |
| `AspectRatio` | `float` | `1` | Width divided by height: 1.778 for 16:9, 1 for a square. |

## Safe Area

Keeps its object inside the part of the screen that is safe to use: clear of a phone's notch, rounded corners and
gesture bar, or a TV's overscan. Put it on an object right under the Canvas and build the HUD inside it. On screens
without such areas, such as desktop monitors, it fills the whole screen.

Scripts can read the insets in pixels from `Display.SafeAreaInsets`, or the area itself with
`Display.SafeArea(screenSize)`.

## Example: a list filled from a script

A high score table: a **Scores** object with a Vertical Layout (Expand Child Height off, Spacing 8) and a Content
Size Fitter (Vertical Fit: Preferred Size), and a row prefab with a Text on it. The script adds a row per score, and
the list places them and grows to fit.

```csharp
using Mantra.Engine;

public sealed class HighScores : Component
{
    public GameObject List = null!;        // the object with the Vertical Layout
    public GameObject RowPrefab = null!;   // a row with a Text on it

    protected override void Start()
    {
        int[] scores = [12400, 9800, 7350, 5100];
        for (int i = 0; i < scores.Length; i++)
        {
            GameObject row = Scene.Instantiate(RowPrefab, List.Transform);
            row.GetComponent<Text>()!.Value = $"{i + 1}.  {scores[i]:N0}";
        }
    }
}
```

## Example: building a menu in code

The same components can be set up from a script. This makes a centered column of three buttons.

```csharp
using System.Numerics;
using Mantra.Engine;

public sealed class MainMenu : Component
{
    protected override void Start()
    {
        GameObject menu = Scene.CreateUIObject("Menu", Transform);
        menu.RectTransform!.SizeDelta = new Vector2(320f, 0f);

        VerticalLayout column = menu.AddComponent<VerticalLayout>();
        column.Spacing = 12f;
        column.ExpandChildHeight = false;
        menu.AddComponent<ContentSizeFitter>().VerticalFit = FitMode.PreferredSize;

        foreach (string name in new[] { "Play", "Options", "Quit" })
        {
            Button button = UIControls.CreateButton(menu.Transform, name);
            button.GameObject.AddComponent<LayoutElement>().PreferredHeight = 56f;
            button.Clicked += () => Debug.Log($"{name} pressed");
        }
    }
}
```
