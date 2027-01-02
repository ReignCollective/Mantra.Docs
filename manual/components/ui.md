# Game UI: Canvas, RectTransform, Image, Text

A game's menus and HUD are made of ordinary GameObjects. A **Canvas** object is the root of a screen of UI (a HUD, a
pause menu, a shop). Every object under it has a **RectTransform**, a Transform with a rectangle, placed inside its
parent's rectangle so that it stretches with the screen or keeps to a corner. Components on those objects draw it:
**Image** and **Text**, and the controls a player uses (buttons, toggles, sliders: see
[UI controls](ui-controls.md)), and rows, columns and grids that place things for you (see
[UI layout](ui-layout.md)), scrolling lists and panels (see [UI scrolling](ui-scrolling.md)), and text fields and
dropdowns (see [UI text input](ui-text-input.md)), all usable with the keyboard and gamepad too (see
[UI navigation](ui-navigation.md)), and switched between screens with Back and pause (see
[Menus and screens](ui-menus.md)). A canvas can also be placed in the 3D world: see
[UI in the 3D world](ui-world.md). For text out in the 3D world (or in a 2D game) without a canvas, see
[Mesh Text](mesh-text.md).

Because UI objects are GameObjects, everything else works with them as usual: the Hierarchy, the Properties panel,
Add Component, undo, prefabs, references between objects and your own scripts.

## Making UI in the editor

1. In the Hierarchy, right click > **Create UI** > **Canvas**. You get a Canvas object with a Canvas Scaler. (**World Canvas** makes one placed in the
   3D world instead: see [UI in the 3D world](ui-world.md). **Sample Menus** makes a working main menu, settings
   screen, HUD and pause menu to start from: see [Menus and screens](ui-menus.md).)
2. With the canvas (or anything under it) selected, right click > **Create UI** > **Panel**, **Image**, **Text**, or a
   control (**Button**, **Toggle**, **Toggle Group**, **Slider**, **Progress Bar**). A UI object made with nothing
   selected goes into the scene's first canvas, or into a new one.
3. Select an Image and set its Transform: pick an **Anchor Presets** box to pin it to a corner or stretch it, then set
   its position and size. Set its look in the Image component: color, rounded corners, border, texture.
4. Look at the **Game** view. Its **resolution** menu (Free Aspect, 16:9, 1920 x 1080, a portrait phone...) shows the
   UI on other screens.

The Scene view shows the UI too, laid out for the Game view's size, as a flat rectangle in the world: one unit per
pixel, with its bottom-left corner at the world's origin, so it is far bigger than the 3D scene. See
[Editing UI in the Scene view](../editor/ui-editing.md) for framing it, 2D mode, the rect tool and clicking UI to
select it.

## Canvas

The root of a UI. By default it covers the game's screen and is drawn on top of everything, after the scene's lighting and screen
effects, so it is never blurred, bloomed or tinted by exposure. Set its **Render Mode** to Camera or World to place it in the
3D world instead (see [UI in the 3D world](ui-world.md)). Everything under it with a RectTransform is part of it,
and its graphics are drawn in Hierarchy order: a later object is drawn on top of an earlier one.

A Screen or Camera canvas sets its own RectTransform to fill the screen, so the Properties panel shows a note there instead of
fields. Put a canvas at the top of the Hierarchy; a canvas inside another canvas is treated as part of the outer one
for now.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `RenderMode` | `CanvasRenderMode` | `Screen` | `Screen`, `Camera`, `World` or `Texture` (see [UI in the 3D world](ui-world.md)). |
| `PlaneDistance` | `float` | `1` | Camera mode: meters in front of the camera. |
| `FaceCamera` | `bool` | `false` | World mode: turn to face the same way as the camera every frame while playing. |
| `SortOrder` | `int` | `0` | Screen canvases with a higher order are drawn on top. Equal orders keep Hierarchy order. |
| `FirstSelected` | `Selectable` | none | Selected when the canvas is switched on, for keyboard and gamepad players (see [UI navigation](ui-navigation.md)). |

### At run time (not saved)

| Property or method | Type | Description |
| --- | --- | --- |
| `ScaleFactor` | `float` | Pixels per UI unit on the screen as it is now (see Canvas Scaler). |
| `ScreenSize` | `Vector2` | The size in pixels of the screen the canvas fills: the game's screen as it was last drawn (the Game view in the Editor), the same space as `Input.MousePosition`. A Texture canvas gives the size of its texture. |
| `ScreenToCanvasPoint(Vector2)` | `Vector2` | A point in screen pixels (from the bottom-left) in UI units. |

`ScaleFactor` and `ScreenSize` follow the screen while the canvas is hidden too (its object switched off, or the
component disabled), so a script can read them before it shows a menu, or use a HUD's canvas to turn the mouse position
into UI units whether the HUD is showing or not. To aim a ray into the scene from the mouse, use
`Camera.ScreenPointToRay(Input.MousePosition)`, which needs no canvas.

## Canvas Scaler

Sets how UI units become pixels, so a menu designed at one resolution looks right at any other. Put it on the Canvas
object (Create UI > Canvas adds one).

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ScaleMode` | `CanvasScaleMode` | `ScaleWithScreenSize` | `ScaleWithScreenSize`: the UI is designed at `ReferenceResolution` and scaled with the screen. `ConstantPixelSize`: one UI unit is `ScaleFactor` pixels on any screen. |
| `ReferenceResolution` | `Vector2` | `1920, 1080` | Scale With Screen Size: the screen size the UI is designed for. |
| `Match` | `float` (0 to 1) | `0.5` | Scale With Screen Size: 0 follows the screen's width, 1 its height, and values between mix the two. 0.5 keeps the UI in proportion on screens wider or narrower than the reference. |
| `ScaleFactor` | `float` | `1` | Constant Pixel Size: pixels per UI unit. |

At the default settings, a 1280 x 720 screen draws the UI at two thirds of its size, and a 3840 x 2160 screen at
twice its size: the same layout fills the same part of every 16:9 screen.

## RectTransform

The Transform of every UI object. It is still a Transform (it can be rotated, scaled, parented and moved by scripts),
with a rectangle placed by these values:

- **Anchors** (`AnchorMin`, `AnchorMax`): points of the parent's rectangle, from 0, 0 (its bottom-left corner) to 1, 1
  (its top-right). When the two are equal, the object is pinned to that point and keeps its size. When they differ on
  an axis, the object stretches with that part of the parent.
- **Pivot**: a point of the object's own rectangle (0.5, 0.5 is its middle). Rotation and scale turn around it, and the
  position is measured to it.
- **AnchoredPosition**: where the pivot is, from the anchors.
- **SizeDelta**: the size when the anchors are together; on a stretched axis, how much bigger than the anchored part
  of the parent it is (negative for a margin).

UI units are pixels of the Canvas Scaler's reference resolution, and +Y is up.

The Properties panel shows these as **Horizontal** and **Vertical** rows: X and Width on an axis whose anchors are
together, or Left and Right (Bottom and Top) margins on an axis that stretches. The **Anchor Presets** box opens a
grid of the usual choices. Picking one keeps the rectangle where it is. Hold **Shift** to also move the pivot to the
anchors, and **Alt** to also move the rectangle there (a stretched axis then fills its parent).

An object gets a RectTransform when it is made as UI (the Create UI menu, or `Scene.CreateUIObject`), or when a UI
component is added to it: its Transform turns into a RectTransform where it is, keeping its children and position.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AnchorMin` | `Vector2` | `0.5, 0.5` | The bottom-left anchor, in the parent's rectangle (0 to 1). |
| `AnchorMax` | `Vector2` | `0.5, 0.5` | The top-right anchor. |
| `Pivot` | `Vector2` | `0.5, 0.5` | The point of the rectangle that is placed and turned around. |
| `AnchoredPosition` | `Vector2` | `0, 0` | The pivot's position from the anchors. |
| `SizeDelta` | `Vector2` | `100, 100` | The size, or with anchors apart, the size minus the anchored area. |
| `OffsetMin` | `Vector2` | | The bottom-left corner's offset from the bottom-left anchor (Left and Bottom margins). Setting it keeps the other corner in place. |
| `OffsetMax` | `Vector2` | | The top-right corner's offset from the top-right anchor (minus the Right and Top margins). |

Position Z, rotation and scale are the Transform's own `LocalPosition.Z`, `LocalRotation` and `LocalScale`.

| Read-only | Type | Description |
| --- | --- | --- |
| `Rect` | `Rectangle` | The rectangle in the object's own space, around its pivot. |
| `Size` | `Vector2` | Its width and height. |
| `IsDrivenByCanvas` | `bool` | True for a canvas's own RectTransform, which follows the screen. |

| Method | Description |
| --- | --- |
| `SetSize(Vector2 size)` | Sets the width and height, keeping the anchors. |
| `SetAnchors(Vector2 min, Vector2 max, bool keepRect = true)` | Sets the anchors, keeping the rectangle where it is (or, with `keepRect: false`, keeping the values and moving it). |
| `SetPivot(Vector2 pivot, bool keepRect = true)` | Sets the pivot, keeping the rectangle where it is. |
| `Set(anchorMin, anchorMax, pivot, anchoredPosition, sizeDelta)` | Sets everything at once. |
| `GetWorldCorners(Span<Vector3> corners)` | The four corners in world space: bottom-left, top-left, top-right, bottom-right. |

Rectangles are placed once per frame, after `LateUpdate` and before drawing, so a value read right after a change
(such as `Size` after changing an anchor) is the one from the last placement until then.

## Image

A rectangle of color or texture, with optional rounded corners and a border. The shape is worked out per pixel on the
GPU, so corners and borders are smooth at any size and need no texture. Panels, buttons, icons, bars and backgrounds
are all Images.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Color` | `Vector4` | white | The tint, linear RGB and alpha. With no texture, the color itself. |
| `Texture` | `string` (a .png asset or a `.rtex` [render texture](render-textures.md#in-the-ui)) | none | The picture. A render texture shows live: a character preview, a minimap. A `RenderTexture` made in code can be assigned directly. |
| `Sprite` | `string` | `""` | Which sprite of the picture to show, when the picture is cut into several in the [Sprite Editor](../editor/sprite-editor.md): many icons from one sheet. `""` (or a name the picture doesn't have) shows the whole picture. Works with every `Type`: `PreserveAspect` keeps the sprite's proportions and Sliced borders are in the sprite's pixels. `SpriteNames` lists the names. |
| `Material` | `string` (a .mat asset) | none | A material whose shader paints the Image: a shine, a foil, a picture that burns away. See [Painting UI Images with a shader](ui-image-shaders.md). |
| `Type` | `ImageType` | `Simple` | `Simple` stretches the texture over the rectangle. `Sliced` keeps the texture's border pixels at their size (nine-slice), so a small frame texture makes panels of any size. `Filled` draws only part of the rectangle: health bars, cooldown wheels. |
| `PreserveAspect` | `bool` | `false` | Simple and Filled: keeps the texture's proportions, centered. |
| `CornerRadius` | `float` | `0` | Rounds the corners, in UI units (limited to half the shorter side, which makes a pill or a circle). |
| `BorderWidth` | `float` | `0` | An outline drawn inside the edge, in UI units. |
| `BorderColor` | `Vector4` | black | The outline's color. |
| `SliceLeft`, `SliceRight`, `SliceTop`, `SliceBottom` | `float` | `0` | Sliced: the texture's border widths, in texture pixels. |
| `SliceScale` | `float` | `1` | Sliced: UI units per texture pixel for the borders. |
| `FillCenter` | `bool` | `true` | Sliced: draws the middle (off for a frame with a hole). |
| `FillMethod` | `FillMethod` | `Horizontal` | Filled: `Horizontal`, `Vertical` or `Radial` (a sweep around the middle). |
| `FillOrigin` | `FillOrigin` | `Start` | Filled: `Start` fills from the left, the bottom, or 6 o'clock for Radial; `End` from the right, the top, or 12 o'clock. |
| `FillAmount` | `float` (0 to 1) | `1` | Filled: how much is drawn. |
| `Clockwise` | `bool` | `true` | Filled, Radial: the direction of the sweep. |
| `RaycastTarget` | `bool` | `true` | The pointer can land on it: it gets clicks (see [UI controls](ui-controls.md)) and blocks them from what is under it. |

Changing a value redraws only that Image. A UI where nothing changes costs almost nothing per frame.

## Text

Text drawn from a **distance field** font atlas: each glyph is stored as distances to its outline rather than as
pixels, so the same atlas draws it sharp at any size, scale or angle, corners included. Outlines, shadows and glows come
from the same data and cost nothing extra to draw.

The text wraps inside its RectTransform and is aligned in it. With no font of its own it uses the built-in font
(Ubuntu). Symbols the font lacks, such as `★ ● ▲ ✓ →`, are drawn by the engine's fallback fonts (see
[Fonts](fonts.md#symbols-and-missing-characters)). A new character is made the first time it is drawn, in the background (about 10 ms each), and shows up a
frame or two later. Common characters are made ahead of time when the font loads, and made characters are kept
on disk for next time: see [Fonts](fonts.md).

| Field | Type | Default | What it does |
|---|---|---|---|
| `Value` | `string` | `New Text` | The text. Several lines in the Properties panel; `\n` starts a new line in code. |
| `Font` | `string` (a font asset) | none | The font file (.ttf, .otf, .ttc or .otc): see [Fonts](fonts.md). Empty uses the built-in font. |
| `FontSize` | `float` | `36` | Height of an em, in UI units. |
| `Color` | `Vector4` | white | The text's color, linear RGB and alpha. |
| `Align` | `TextAlign` | `Left` | `Left`, `Center` or `Right` in the rectangle. |
| `VerticalAlign` | `TextVerticalAlign` | `Top` | `Top`, `Middle` or `Bottom`. |
| `Wrap` | `bool` | `true` | Breaks lines at spaces to fit the width (a word too long for a line is split). |
| `Overflow` | `TextOverflow` | `Overflow` | Lines below the rectangle: `Overflow` draws them anyway, `Truncate` leaves them out, `Ellipsis` also ends the last line with "…", and cuts short with "…" any line too wide for the rectangle (one line of text with `Wrap` off, such as a name in a list row). |
| `AutoSize` | `bool` | `false` | Uses the largest size from `MinSize` to `MaxSize` that fits the rectangle. |
| `LineSpacing` | `float` | `1` | Space between lines, as a multiple of the font's own. |
| `CharacterSpacing` | `float` | `0` | Extra space after each character, in ems. |
| `RichText` | `bool` | `true` | Reads the tags below. Off shows them as written. |
| `Bold`, `Italic` | `bool` | `false` | The whole text bold (thickened) or slanted. |
| `OutlineWidth`, `OutlineColor` | `float`, `Vector4` | `0`, black | An outline around the glyphs, in UI units, up to an eighth of the font size (half the font's [Effect Spread](fonts.md#import-settings)). |
| `Shadow`, `ShadowColor`, `ShadowOffset`, `ShadowSoftness` | | off | A soft copy behind the text. |
| `Glow`, `GlowColor`, `GlowSize` | | off | A soft halo around the text. |
| `RaycastTarget` | `bool` | `false` | The pointer can land on it. Off by default, so labels let clicks through to what is under them. |

`DrawnSize` reads the size the text was last drawn at (with `AutoSize`), and `LineCount` the lines it took.

Scripts can ask how much room a text needs, in the canvas's units at `FontSize`: `PreferredWidth` (its longest line,
unwrapped), `PreferredHeight` (wrapped at its current width) and `GetPreferredSize(maxWidth)` (unwrapped if it fits,
else wrapped at `maxWidth`). For a panel that should always fit its text, a Content Size Fitter does it without code
(see [UI layout](ui-layout.md)).

<!-- fragment -->
```csharp
Vector2 needed = label.GetPreferredSize(maxWidth: 400f);
panel.SizeDelta = needed + new Vector2(32f, 24f);   // the text plus padding
```

### Rich text tags

| Tag | Does |
|---|---|
| `<b>bold</b>` | Bold. |
| `<i>slanted</i>` | Italic. |
| `<u>underlined</u>` | Underline. |
| `<s>struck</s>` | Strikethrough. |
| `<color=#FF8800>orange</color>` | Color, as `#RRGGBB`, `#RRGGBBAA` or a name: white, black, red, green, blue, yellow, orange, purple, gray, cyan, magenta. |
| `<size=24>big</size>`, `<size=150%>` | Size in UI units, or a percentage of `FontSize`. |
| `<br>` | A new line. |

Tags nest, and anything else in angle brackets is shown as written.

```csharp
using Mantra.Engine;

public sealed class ScoreLabel : Component
{
    public Text? Label;
    private int _score;

    public void Add(int points)
    {
        _score += points;
        if (Label is not null)
            Label.Value = $"Score <b><color=#FFB040>{_score}</color></b>";
    }
}
```

## Canvas Group

Fades a part of a UI: everything drawn by its object and the objects under it is multiplied by `Alpha`. Groups inside
groups multiply. Fading a whole menu this way costs one value, however many objects it has.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Alpha` | `float` (0 to 1) | `1` | 0 is invisible, 1 leaves things as they are. |
| `Interactable` | `bool` | `true` | Off: buttons, toggles and sliders under it can't be used (see [UI controls](ui-controls.md)). |
| `BlocksRaycasts` | `bool` | `true` | Off: the pointer passes through this part of the UI. |

## Example: a health bar

A HUD script that keeps a Filled Image in step with the player's health and fades a low-health warning in and out.
Drag the bar's Image and the warning's Canvas Group into the slots.

```csharp
using System;
using System.Numerics;
using Mantra.Engine;

public sealed class HealthBar : Component
{
    public Image Bar = null!;            // an Image with Type = Filled
    public CanvasGroup Warning = null!;  // shown when health is low
    public float MaxHealth = 100f;

    private float _health;

    protected override void Start()
    {
        _health = MaxHealth;
    }

    public void TakeDamage(float amount)
    {
        _health = MathF.Max(0f, _health - amount);
    }

    protected override void Update()
    {
        float fraction = _health / MaxHealth;
        Bar.FillAmount = fraction;

        // Green when healthy, red when nearly empty.
        Bar.Color = Vector4.Lerp(new Vector4(0.8f, 0.05f, 0.03f, 1f), new Vector4(0.1f, 0.6f, 0.1f, 1f), fraction);

        // Pulse the warning below a quarter of the health.
        Warning.Alpha = fraction < 0.25f ? 0.5f + 0.5f * MathF.Sin(Scene.ElapsedTime * 6f) : 0f;
    }
}
```

## Example: building UI from a script

UI objects can be made in code too. This makes a canvas with a rounded panel pinned to the top-right corner of the
screen, with a pill-shaped bar stretched across it.

```csharp
using System.Numerics;
using Mantra.Engine;

public sealed class MakeCornerPanel : Component
{
    protected override void Start()
    {
        GameObject canvas = Scene.CreateUIObject("Corner Canvas");
        canvas.AddComponent<Canvas>();
        canvas.AddComponent<CanvasScaler>();

        // 300 x 120, its top-right corner 20 units in from the screen's top-right corner.
        GameObject panel = Scene.CreateUIObject("Panel", canvas.Transform);
        RectTransform rect = panel.RectTransform!;
        rect.Set(anchorMin: Vector2.One, anchorMax: Vector2.One, pivot: Vector2.One,
                 anchoredPosition: new Vector2(-20f, -20f), sizeDelta: new Vector2(300f, 120f));
        Image background = panel.AddComponent<Image>();
        background.Color = new Vector4(0.01f, 0.01f, 0.02f, 0.85f);
        background.CornerRadius = 16f;

        // Stretched across the panel with 16 units of margin, 24 tall, in its middle.
        GameObject bar = Scene.CreateUIObject("Bar", panel.Transform);
        RectTransform barRect = bar.RectTransform!;
        barRect.Set(new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.Zero, new Vector2(-32f, 24f));
        Image fill = bar.AddComponent<Image>();
        fill.Color = new Vector4(0.05f, 0.33f, 0.85f, 1f);
        fill.CornerRadius = 12f;
    }
}
```

## Not yet

Text has no right-to-left or complex script shaping (Arabic, Hebrew, Indic scripts) and no color emoji yet.
