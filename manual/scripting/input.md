# Input

Scripts read the player's input through the static `Input` class. There are two ways to ask:

- **Actions** (recommended): named things the player can do, such as `"Jump"` or `"Move"`, each bound to keys,
  mouse buttons and gamepad controls. Your code asks for `"Jump"` and does not care whether it was Space or the
  gamepad's A button, and bindings can change without touching code.
- **Raw devices**: is this key down, where is the mouse. Handy for quick tests and debug keys.

## Actions

<!-- fragment -->
```csharp
if (Input.Action("Jump").WasPressedThisFrame) { /* jump */ }
Vector2 move = Input.Action("Move").ReadVec2();
```

`Input.Action(name)` returns the `InputAction` with that name. It throws a `KeyNotFoundException` (which lists the
names that do exist) if there is none, so a typo shows up at once. Action names are case sensitive.

| Member of `InputAction` | What it gives |
| --- | --- |
| `IsPressed` | True while any of its bindings is held (or a trigger or stick is pushed past the press point, 0.5). |
| `WasPressedThisFrame` | True only in the frame the action went from not held to held. |
| `WasReleasedThisFrame` | True only in the frame it stopped being held (and no other binding still holds it). |
| `WasPressedThisStep`, `WasReleasedThisStep` | For `FixedUpdate`: true during the one fixed step that comes first after the press (or release). A press in a frame with no step waits for the next one, and in a frame with several steps only the first sees it. So each press reaches exactly one step, which `WasPressedThisFrame` doesn't promise in `FixedUpdate`. |
| `ReadFloat()` | The action as one number: 0 or 1 for buttons, 0 to 1 for triggers, -1 to 1 for sticks' axes and `Key1D`. |
| `ReadVec2()` | The action as a direction: up is +Y, right is +X, at most 1 long. For `Mouse/Delta` and `Mouse/Scroll`, pixels and wheel steps since last frame (+Y is *down* for the mouse). |
| `Name`, `Bindings` | Its name, and its bindings as text. |

When an action has several bindings, the strongest one wins, so the keyboard and a gamepad can both drive `"Move"`
at the same time without adding up.

An `InputAction` stays valid when the actions are reloaded, so a script can look it up once and keep it:

```csharp
using System.Numerics;
using Mantra.Engine;

// Flies freely: Move to go, Look to turn, Jump to rise, Sprint to go faster. A simple debug camera.
public class FlyCamera : Component
{
    public float Speed { get; set; } = 5f;
    public float SprintMultiplier { get; set; } = 3f;
    public float MouseDegreesPerPixel { get; set; } = 0.15f;

    private InputAction _move = null!, _look = null!, _rise = null!, _sprint = null!;
    private float _yaw, _pitch;

    protected override void Awake()
    {
        _move = Input.Action("Move");
        _look = Input.Action("Look");
        _rise = Input.Action("Jump");
        _sprint = Input.Action("Sprint");

        Vector3 angles = Transform.EulerAngles;
        _pitch = angles.X;
        _yaw = angles.Y;
    }

    protected override void Update()
    {
        // Look: mouse right turns right; mouse down (+Y on screen) pitches down, which is +X in Mantra's angles.
        Vector2 look = _look.ReadVec2();
        _yaw += look.X * MouseDegreesPerPixel;
        _pitch = Math.Clamp(_pitch + look.Y * MouseDegreesPerPixel, -89f, 89f);
        Transform.EulerAngles = new Vector3(_pitch, _yaw, 0f);

        // Move along where the camera looks.
        Vector2 move = _move.ReadVec2();
        Vector3 direction = Transform.Forward * move.Y + Transform.Right * move.X;
        if (_rise.IsPressed)
            direction += Vector3.UnitY;

        float speed = _sprint.IsPressed ? Speed * SprintMultiplier : Speed;
        Transform.Position += direction * speed * Time.DeltaTime;
    }
}
```

`Look` is bound to both `Mouse/Delta` (pixels) and `Gamepad/RightStick` (-1 to 1). They are very different scales,
so a game that supports both usually scales the stick by a speed and `Time.DeltaTime`. Bind them to two actions
(`"Look"` and `"LookStick"`, say) when you need to treat them differently.

## The default actions

A new project's `ProjectSettings/InputActions.json` starts with:

| Action | Bindings |
| --- | --- |
| `Move` | W A S D, the arrow keys, the gamepad's left stick |
| `Look` | Mouse movement, the gamepad's right stick |
| `Jump` | Space, the gamepad's south button (A on Xbox, Cross on PlayStation) |
| `Fire` | Left mouse button, the gamepad's right trigger |
| `Sprint` | Left Shift, pressing the left stick |
| `Interact` | E, the gamepad's west button (X on Xbox, Square on PlayStation) |
| `Cancel` | Escape, the gamepad's east button (B on Xbox, Circle on PlayStation) |
| `UI/Navigate` | The arrow keys, the gamepad's D-pad and left stick: moving around menus (see [UI navigation](../components/ui-navigation.md)) |
| `UI/Submit` | Enter, keypad Enter, Space, the gamepad's south button: using the selected control |
| `UI/Cancel` | Escape, the gamepad's east button: closing a dropdown list, going back |

## Editing actions

Edit actions in **Settings > Input**. To add one, press **New**, type its name and press Enter. A popup then waits
for its control: press a key, a gamepad button or, in the box, a mouse button.

Each action shows its controls under its name. Click one to change or remove it, or **+** to add another. The popup
has a tab for each kind of control:

| Tab | For | Controls |
| --- | --- | --- |
| **Button** | On or off, such as jumping | A key, a mouse button, a gamepad button, a trigger |
| **Axis** | One number, such as a throttle | A trigger, one direction of a stick, two keys |
| **Direction** | Two numbers, such as walking | A stick, the D-pad, the mouse, the wheel, four keys |

For an axis or a direction made of keys, press the keys one after the other as the popup asks for them. You can also
choose instead of pressing: **Keyboard**, **Mouse** and **Gamepad** open lists with a search box, and the other two
tabs show the usual choices. Escape cancels the popup, so to use Escape itself, choose it from the **Keyboard** list.

The shape before an action's name shows its kind, and lights up or moves while you use its controls. The menu beside the
name renames, duplicates, moves or deletes the action. An action named `Group/Name`, such as `UI/Submit`, is listed under
its group. The search box finds actions by name or by control: "space" shows everything Space does.

Changes apply at once, even while playing. They are saved to `ProjectSettings/InputActions.json`, which you can also
edit by hand:

```json
{
  "version": 1,
  "actions": {
    "Jump": ["Key/Space", "Gamepad/South"],
    "Move": ["Key2D/W,S,A,D", "Gamepad/LeftStick"],
    "Throttle": ["Key1D/S,W", "Gamepad/RightTrigger"]
  }
}
```

## Binding reference

A binding is text of the form `Kind/Name`. Names are not case sensitive.

| Binding | Reads as | Example |
| --- | --- | --- |
| `Key/<KeyCode>` | A button | `Key/Space`, `Key/E`, `Key/LeftShift`, `Key/D1` (the 1 key) |
| `Mouse/<MouseButton>` | A button | `Mouse/Left`, `Mouse/Right`, `Mouse/Middle`, `Mouse/Button4` |
| `Mouse/Delta` | A vector: pixels moved since last frame | `Mouse/Delta` |
| `Mouse/Scroll` | A vector: wheel steps since last frame | `Mouse/Scroll` |
| `Gamepad/<GamepadButton>` | A button | `Gamepad/South`, `Gamepad/RightShoulder`, `Gamepad/Start` |
| `Gamepad/<GamepadAxis>` | A number: triggers 0 to 1, stick axes -1 to 1 | `Gamepad/LeftTrigger`, `Gamepad/LeftStickX` |
| `Gamepad/LeftStick`, `Gamepad/RightStick` | A vector, with a dead zone | |
| `Gamepad/DPad` | A vector from the four D-pad buttons | |
| `Key1D/<negative>,<positive>` | A number from two keys, -1 to 1 | `Key1D/A,D` |
| `Key2D/<up>,<down>,<left>,<right>` | A vector from four keys | `Key2D/W,S,A,D` |

Key names are those of the `KeyCode` enum: the letters `A` to `Z`, the digits `D0` to `D9`, `F1` to `F12`, `Space`,
`Enter`, `Escape`, `Tab`, `Backspace`, `Left`, `Right`, `Up`, `Down`, `LeftShift`, `RightShift`, `LeftControl`,
`RightControl`, `LeftAlt`, `RightAlt`, `PrintScreen` and the rest. Keys are physical positions: `Key/W` is the key
where W is on a US keyboard, whatever it types on the player's layout.

`PrintScreen` is special on Windows: the system keeps the key's press to itself, so the game sees the press and the
release together, in the same frame, when the key comes back up. `WasKeyPressed` still reports it; `IsKeyDown`
never sees it held.

Gamepad buttons are named by position so they mean the same on every controller: `South`, `East`, `West`, `North`,
`LeftShoulder`, `RightShoulder`, `Back`, `Start`, `Guide`, `LeftStickPress`, `RightStickPress`, `DPadUp`,
`DPadDown`, `DPadLeft`, `DPadRight`. Axes: `LeftStickX`, `LeftStickY`, `RightStickX`, `RightStickY`, `LeftTrigger`,
`RightTrigger`.

## Defining actions in code

`Input.Actions` is the whole set, and `Define` adds or replaces an action. This is useful for a debug key that should
not clutter the project's actions:

```csharp
using Mantra.Engine;

// Adds a "ToggleDebug" action (F3) if the project has none, and shows or hides a debug object with it.
public class DebugToggle : Component
{
    public GameObject? DebugOverlay { get; set; }

    protected override void Awake()
    {
        if (!Input.Actions.Contains("ToggleDebug"))
            Input.Actions.Define("ToggleDebug", "Key/F3", "Gamepad/Back");
    }

    protected override void Update()
    {
        if (DebugOverlay is not null && Input.Action("ToggleDebug").WasPressedThisFrame)
            DebugOverlay.SetActive(!DebugOverlay.ActiveSelf);
    }
}
```

`Input.Actions.TryGet(name, out action)` looks an action up without throwing, for optional ones.

## Raw devices

For a quick test, ask the keyboard, mouse or gamepad directly:

```csharp
using System.Numerics;
using Mantra.Engine;

// Debug keys: R puts the object back where it started, the mouse wheel scales it, and holding the right mouse
// button with the gamepad's right trigger pulled floats it up.
public class DebugKeys : Component
{
    private Vector3 _startPosition;

    protected override void Start() => _startPosition = Transform.Position;

    protected override void Update()
    {
        if (Input.WasKeyPressed(KeyCode.R))
            Transform.Position = _startPosition;

        float wheel = Input.MouseScroll.Y;
        if (wheel != 0f)
            Transform.LocalScale *= MathF.Pow(1.1f, wheel);

        if (Input.IsMouseButtonDown(MouseButton.Right) && Input.HasGamepad &&
            Input.GetGamepadAxis(GamepadAxis.RightTrigger) > 0.5f)
        {
            Transform.Position += Vector3.UnitY * Time.DeltaTime;
        }
    }
}
```

| Member of `Input` | What it gives |
| --- | --- |
| `IsKeyDown(key)`, `WasKeyPressed(key)`, `WasKeyReleased(key)` | Keyboard keys (`KeyCode`) |
| `WasKeyPressedOrRepeated(key)` | A key going down, and again each time it repeats while held |
| `TypedText` | Text typed since last frame, as the keyboard layout made it (see [UI text input](../components/ui-text-input.md#typed-text-and-the-clipboard-in-scripts)) |
| `IsMouseButtonDown(button)`, `WasMouseButtonPressed(button)`, `WasMouseButtonReleased(button)` | Mouse buttons (`MouseButton`) |
| `MousePosition` | In pixels of the game's view, from its top-left corner |
| `MouseDelta` | Pixels the mouse moved since last frame (+Y is down), also while the cursor is [locked](cursor.md) |
| `MouseScroll` | Wheel steps since last frame (+Y is away from you) |
| `HasGamepad` | Whether a gamepad is connected |
| `IsGamepadButtonDown(button)`, `WasGamepadButtonPressed(button)` | Gamepad buttons (`GamepadButton`) |
| `GetGamepadAxis(axis)` | Sticks -1 to 1 (up and right are positive), triggers 0 to 1, raw (no dead zone) |

`Was...Pressed` and `Was...Released` are true for exactly one frame, so read them in `Update`, not `FixedUpdate`.

In the editor, a playing game only gets the keyboard, mouse and gamepad while the Game view has focus. Clicking another
panel releases everything the game saw held, as if the player let go (see
[Where input goes](../editor/playing.md#where-input-goes)). `HasGamepad` stays true while it does.

## Not here yet

To lock, confine or hide the mouse cursor, see [The mouse cursor](cursor.md). There is no way yet to rumble a gamepad,
or to use more than one gamepad: the first connected gamepad is the one `Input` reads.
