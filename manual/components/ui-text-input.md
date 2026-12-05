# UI text input: Text Field and Dropdown

For the parts of a menu where the player gives the game a word or makes a choice from a list: a character's name, a
chat message, a server address, a seed, a password, a screen resolution, a difficulty. A **Text Field** is a box the
player types into. A **Dropdown** shows the chosen option and opens a list of the others when clicked.

## Making them in the editor

In the Hierarchy, right click > **Create UI** > **Text Field** or **Dropdown**.

**Text Field** makes:

| Object | What it is |
| --- | --- |
| Text Field | The Text Field component and a white rounded Image, the box. |
| Text Area | The inside of the box, with a Rect Mask, so long text slides along inside it instead of spilling out. |
| Placeholder | A dim, italic Text ("Enter text...") that shows while the field is empty. |
| Text | The Text that shows what the player typed. |

**Dropdown** makes:

| Object | What it is |
| --- | --- |
| Dropdown | The Dropdown component and its box Image. |
| Label | The caption: a Text showing the chosen option. |
| Arrow | The little chevron on the right. |
| Template | The list that opens, made like a [Scroll View](ui-scrolling.md). It is switched off: the Dropdown copies it each time it opens. |
| Item | Inside the template, one row of the list: a Toggle with an **Item Label** (and, if you add one, an **Item Image**). |

The new dropdown has three options, A, B and C. Change them in the Properties panel, one per line.

## Text Field

Click a field to type in it. While it has the keyboard:

| Keys | What they do |
| --- | --- |
| Letters, digits, symbols | Typed at the caret, as the keyboard layout makes them (accented and non-Latin letters too). |
| Left, Right | Move the caret. With Ctrl (Cmd on a Mac) or Alt: a word at a time. |
| Home, End | To the start or end of the line. With Ctrl: of the whole text. |
| Up, Down | A line up or down in a field with more than one line. In a one-line field: to the start or end. |
| Shift with any of those | Selects as the caret moves. |
| Backspace, Delete | Remove the selection, or one character. With Ctrl or Alt: a word. |
| Ctrl+A | Selects everything. |
| Ctrl+C, Ctrl+X, Ctrl+V | Copy, cut and paste, with the computer's clipboard. |
| Ctrl+Z, Ctrl+Y (or Ctrl+Shift+Z) | Undo and redo. A run of typing undoes as one step. |
| Enter | Submits and stops editing. In a **Multi Line Newline** field it starts a new line instead. |
| Escape | Puts back what was there before editing started, and stops editing. |

With the mouse, a click places the caret, Shift+click selects up to it, dragging selects, a double click selects a word
and a triple click selects everything. Clicking anywhere else stops editing.

Held keys repeat at the computer's own rate. Keys pressed while the field has the keyboard still reach your scripts, so
check [`UIInput.HasKeyboardFocus`](ui-controls.md#uiinput) before treating them as game controls (W walking forward
while the player types a name in it would be odd).

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Value` | `string` | `""` | The text. Setting it while the game plays runs the change events. |
| `TextComponent` | `Text` | | The Text that shows the value. |
| `Placeholder` | `Graphic` | | Shown while the value is empty. |
| `CharacterLimit` | `int` | `0` | The most characters the field takes. 0 means no limit. |
| `ContentType` | `TextContentType` | `Standard` | What may be typed (below). |
| `LineType` | `TextLineType` | `SingleLine` | One line or more, and what Enter does (below). |
| `ReadOnly` | `bool` | `false` | The player can select and copy the text but not change it. |
| `CaretColor` | `Vector4` | near black | The caret's color. |
| `CaretWidth` | `float` | `2` | The caret's width, in UI units. |
| `CaretBlinkRate` | `float` | `1` | Seconds per blink (shown for the first half, hidden for the second). 0 keeps it shown. |
| `SelectionColor` | `Vector4` | light blue | The color behind selected text. |
| `OnValueChanged` | `UIEvent<string>` | empty | Calls run each time the text changes. |
| `OnSubmit` | `UIEvent<string>` | empty | Calls run when the player presses Enter. |
| `OnEndEdit` | `UIEvent<string>` | empty | Calls run when editing ends, however it ends. |

Plus everything from [Selectable](ui-controls.md#looks-and-states-selectable): its looks per state and `Interactable`.

**Content types** check each character as it is typed or pasted, and leave out those that don't fit:

| `TextContentType` | Takes |
| --- | --- |
| `Standard` | Anything. |
| `Integer` | Digits, with a minus sign in front. |
| `Decimal` | Digits, one decimal point and a minus sign in front. |
| `Alphanumeric` | Letters and digits only. |
| `Name` | Letters, spaces, apostrophes and hyphens. |
| `Email` | Anything but spaces. |
| `Password` | Anything, shown as dots. Copy and cut are off, and a double click selects everything. |
| `Pin` | Digits only, shown as dots. |

**Line types**:

| `TextLineType` | Description |
| --- | --- |
| `SingleLine` | One line. The text slides sideways to keep the caret in view. Enter submits. |
| `MultiLineSubmit` | Wraps onto more lines as needed. Enter submits. |
| `MultiLineNewline` | Wraps onto more lines, and Enter starts a new one. Editing ends by clicking elsewhere. |

| Member | Description |
| --- | --- |
| `event Action<string> ValueChanged` | Runs each time the text changes while the game plays, before `OnValueChanged`. |
| `event Action<string> Submitted` | Runs when the player presses Enter, before `OnSubmit`. |
| `event Action<string> EditEnded` | Runs when editing ends (Enter, Escape or clicking elsewhere), before `OnEndEdit`. |
| `bool IsEditing` | True while the field has the keyboard. |
| `int CaretPosition` | Where the caret is, as an index into `Value`. Setting it clears the selection. |
| `(int Start, int End) Selection` | The selected range, as indexes into `Value`. Start equals End when nothing is selected. |
| `string SelectedText` | The selected part of the text. |
| `Focus()` | Gives the field the keyboard, as a click would, with the caret at the end. |
| `SelectAll()` | Selects all the text. |
| `SetValueWithoutNotify(string value)` | Sets the text without running the change events. |

```csharp
using Mantra.Engine;

public sealed class NameEntry : Component
{
    public TextField NameField = null!;
    public Button StartButton = null!;

    protected override void Start()
    {
        NameField.ContentType = TextContentType.Name;
        NameField.CharacterLimit = 16;
        NameField.Focus();   // ready to type straight away

        StartButton.Interactable = false;
        NameField.ValueChanged += name => StartButton.Interactable = name.Trim().Length > 0;
        NameField.Submitted += name => Begin(name);
        StartButton.Clicked += () => Begin(NameField.Value);
    }

    private void Begin(string name)
    {
        if (name.Trim().Length == 0)
            return;
        Debug.Log($"Welcome, {name.Trim()}");
    }
}
```

## Dropdown

Shows the chosen option in its **Label**. Click it and the list opens below it (above, if there is no room below), with
the chosen option ticked. Click an option to choose it. Clicking anywhere outside the list, or pressing Escape (Cancel), closes it
without a change. The open list is drawn above all other UI, and anything under it can't be clicked while it is open.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Options` | `List<string>` | empty | The options' texts, in order. In the Properties panel: one per line. |
| `OptionImages` | `List<string>` | empty | A picture per option (a texture path, or `""` for none), in the same order. |
| `Value` | `int` | `0` | The chosen option's index, kept within the options. -1 when there are none. Setting it while the game plays runs the change events. |
| `CaptionText` | `Text` | | Shows the chosen option's text. |
| `CaptionImage` | `Image` | | Shows the chosen option's picture, if you want one. |
| `Template` | `RectTransform` | | The list to copy when it opens (below). |
| `OnValueChanged` | `UIEvent<int>` | empty | Calls run when the player chooses a different option, with its index. |

| Member | Description |
| --- | --- |
| `event Action<int> ValueChanged` | Runs when the value changes while the game plays, before `OnValueChanged`. |
| `string ValueText` | The chosen option's text, or `""`. |
| `bool IsExpanded` | True while the list is open. |
| `AddOptions(IEnumerable<string> options)` | Adds options at the end. |
| `AddOption(string text, string image = "")` | Adds one option, with a picture if you like. |
| `ClearOptions()` | Removes every option. The value becomes -1. |
| `Show()`, `Hide()` | Opens or closes the list. |
| `SetValueWithoutNotify(int value)` | Sets the value without running the change events. |

Plus everything from [Selectable](ui-controls.md#looks-and-states-selectable): its looks per state and `Interactable`.

### The template

The list is made from the **Template** object, so you can style it like any other UI: change its background, its
height, its scrollbar, or the **Item** row's look, size and tick. When the list opens, the Dropdown copies the template,
then makes one copy of the **Item** per option, filling in the row's **Item Label** Text and **Item Image** Image (found
by name) and ticking the Toggle of the chosen one. A short list shrinks to fit its rows; a list taller than the template
scrolls.

```csharp
using Mantra.Engine;

public sealed class QualityMenu : Component
{
    public Dropdown Quality = null!;

    protected override void Start()
    {
        Quality.ClearOptions();
        Quality.AddOptions(["Low", "Medium", "High", "Ultra"]);
        Quality.SetValueWithoutNotify(2);
        Quality.ValueChanged += index => Debug.Log($"Quality set to {Quality.ValueText} ({index})");
    }
}
```

## Building them in code

`UIControls.CreateTextField(parent, placeholder)` and `UIControls.CreateDropdown(parent)` make the same objects as the
Create UI menu.

```csharp
using System.Numerics;
using Mantra.Engine;

public sealed class JoinServer : Component
{
    protected override void Start()
    {
        TextField address = UIControls.CreateTextField(Transform, "Server address");
        address.RectTransform.AnchoredPosition = new Vector2(0f, 40f);

        Dropdown region = UIControls.CreateDropdown(Transform);
        region.RectTransform.AnchoredPosition = new Vector2(0f, -20f);
        region.Options = ["Europe", "North America", "Asia"];

        address.Submitted += text => Debug.Log($"Joining {text} in {region.ValueText}");
    }
}
```

## Typed text and the clipboard in scripts

The Text Field reads the keyboard through these, and your scripts can too, such as for a console that opens with a key.

| Member | Description |
| --- | --- |
| `Input.TypedText` | The text typed since the last frame, as the keyboard layout made it (Shift+a is "A"). Editing keys such as Backspace and Enter are not in it: read those as keys. |
| `Input.WasKeyPressedOrRepeated(KeyCode key)` | True on the frame a key went down, and again each time it repeats while held, as Backspace and the arrows should behave. |
| `Clipboard.Text` | The computer's clipboard text. Set it to copy. |
