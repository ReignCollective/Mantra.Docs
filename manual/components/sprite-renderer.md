# Sprite Renderer

A **Sprite Renderer** draws a picture (a sprite) on a flat rectangle. Sprites are the building block of 2D games:
characters, props, tiles, backgrounds and effects are all sprites. They work in 3D scenes too, for signs, posters and
flat props.

Add one with **Add Component > Rendering > Sprite Renderer**, or make a new object with the Hierarchy's
**New > Create 2D Object** menu: **Sprite** (a plain square), or one of the built-in shapes (**Square**, **Circle**,
**Triangle**, **Rounded Square**, **Hexagon**). Then pick the picture in **Texture**: any image in the project (PNG,
JPEG, TGA or BMP) or a built-in shape. When the picture is a sprite sheet cut into several sprites in the
[Sprite Editor](../editor/sprite-editor.md), pick which one to show in **Sprite**.

For a level built from a grid of tiles (ground, walls, water), use a [Tilemap](tilemap.md) instead of one sprite per
tile: it is painted with brushes and draws thousands of tiles at the cost of a few sprites.

## Where a sprite is, and how big

The rectangle lies in the object's X/Y plane and faces -Z, so a camera looking along +Z (the default for a new
camera, and what the Scene view's **2D** button shows) sees it face on. It moves, turns and scales with the object's
Transform. To make a 2D game, give the camera an **Orthographic** projection and look along +Z; +Y is up.

A sprite's size comes from its picture: **Pixels Per Unit** pixels make one meter. A 64 x 32 pixel image is
0.64 x 0.32 meters at the default 100, and 2 x 1 meters at 32. Use the same Pixels Per Unit for all the art of a game
so everything is drawn at the same pixel scale. The built-in shapes are always one meter across, and a sprite with no
texture is a plain one-meter square of its color: handy for blocking out a level before the art exists.

The **Pivot** is the point of the picture that sits on the object's position, as a fraction of its size: (0.5, 0.5),
the default, is its center; (0.5, 0) the middle of its bottom edge, so a character's feet stand on its position. The
picture turns and scales around it. A sprite cut from a sheet has its own pivot, set in the Sprite Editor, so the
renderer's Pivot only shows (and only counts) for a whole picture.

Select a sprite and the Scene view outlines its rectangle and marks its pivot with a small cross. Click a sprite to
select it, and press **F** to frame it.

## Crisp pixel art

How a picture is smoothed is the texture's own setting. Select the image in the Assets panel and press **Sprite
Preset: Pixel Art** in its Properties: that sets its **Filter** to **Pixelated Sharp** (crisp square pixels at any size)
and its **Wrap** to **Clamp**. **Sprite Preset: Smooth** suits painted or high-resolution art. Either way, a sprite never
shows pixels from the other side of its picture, or from its neighbours on a sprite sheet, at its edges.

## Settings

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Texture` | `string` | `""` | The picture: an image file in the project, or a built-in shape such as `"builtin:Circle"` (see `BuiltinSpriteTextures`). `""` draws a plain one-meter square. |
| `Sprite` | `string` | `""` | Which sprite of a sprite sheet to show, by name (see [Sprite sheets](../editor/sprite-editor.md)). `""` shows the whole picture, and so does a name the picture doesn't have. |
| `Color` | `Vector4` | white | Multiplies the picture's colors (linear RGB) and opacity (alpha). White leaves it as it is; alpha 0 hides it. |
| `FlipX` | `bool` | `false` | Mirrors the picture left to right (a character turning around) without touching the Transform. |
| `FlipY` | `bool` | `false` | Mirrors the picture top to bottom. |
| `PixelsPerUnit` | `float` | `100` | How many of the picture's pixels make one meter. Ignored by the built-in shapes. |
| `Pivot` | `Vector2` | (0.5, 0.5) | The point of the picture on the object's position, as a fraction of its size. A sprite from a sheet uses its own pivot instead. |
| `Blend` | `SpriteBlend` | `Alpha` | `Alpha` covers what is behind by its opacity. `Additive` adds its light to what is behind and never darkens: glows, flashes and magic. |
| `Lighting` | `SpriteLighting` | `Unlit` | `Unlit` shows the picture's own colors. `Lit` lets the scene's lights, shadows and ambient light light it, from both sides like a thin card. |
| `Intensity` | `float` | `1` | Unlit only: how bright the picture is. 1 shows its own colors, 2 is twice as bright. |
| `SortingLayer` | `string` | `""` | The [sorting layer](#sorting-layers) it is drawn in, picked from the project's layers. `""` (and a name the project doesn't have) is **Default**. |
| `SortPriority` | `int` | `0` | -100 to 100: inside a sorting layer, a sprite with a higher priority draws on top of one with a lower priority, whatever their distance. |

Read-only values:

| Property | Type | Description |
| --- | --- | --- |
| `Size` | `Vector2` | The sprite's size in meters before the Transform's scale: the picture's (or its `Sprite`'s) pixels over `PixelsPerUnit` (one meter square for a built-in shape, no texture, or an image that can't be read). |
| `SpriteNames` | `IReadOnlyList<string>` | The names of the sprites its picture is cut into, in order (empty for a whole picture): what `Sprite` can be. |
| `LocalBounds` | `Bounds` | The sprite's rectangle in its object's own space, flat in Z, placed by its `Pivot`. |

## Colors, light and the dark

An **Unlit** sprite shows its picture's exact colors on screen, whatever the camera's exposure: in a bright daylight
scene and in a dark cave alike, a sprite's red is the red you drew. (Very bright colors, close to white, come out a
little softer.) This is what most 2D games want, and it is the default.

A **Lit** sprite is lit like everything else in the scene: point, spot and directional lights, shadows, ambient light
and baked light. With no light it is black, like any surface in Mantra.

Fog covers sprites like other see-through things.

## Order and sorting

Sprites are drawn after the solid scene, with the other see-through things (transparent materials, particles and
water): a solid 3D object in front of a sprite hides it. Among themselves, see-through things draw in this order:

1. by [sorting layer](#sorting-layers), back to front;
2. then lower `SortPriority` first (behind), higher last (on top);
3. then far to near along the view;
4. then, for sprites at the same depth with the same priority, grouped by picture (so they can be drawn together),
   in an order that stays the same from frame to frame.

In a 2D game every sprite usually sits at Z = 0, so sorting layers and `SortPriority` decide what is in front. You can
also move sprites along Z: nearer the camera draws on top within the same layer and priority. When two overlapping
sprites must keep a particular order, give them different layers, priorities or depths.

### Sorting layers

Name the layers of your game once in **Settings > Sorting Layers**: for example Background, Ground, Crops, Characters
and Effects. Layers higher in the list draw on top. **Add Layer** adds one at the top; the arrows move a layer up or
down; **x** removes it. **Default** is always there (it can be moved, not renamed or removed): everything that picks no
layer is in it, so a project that never names a layer draws exactly as before. The layers are saved in
`ProjectSettings/SortingLayers.json` and changes show at once.

Each Sprite Renderer, Particle System (under **Advanced**) and Mesh Renderer (when it draws see-through) picks its
**Sorting Layer** in Properties. Whatever their `SortPriority` and distance, things in a layer further up draw on top
of things in a layer below; `SortPriority` then orders things inside one layer. A sprite whose layer was renamed or
removed is drawn in Default, and Properties lists its layer as missing.

From a script, set `SortingLayer` to a layer's name; `SortingLayers.Names` lists the layers, back to front:

<!-- fragment -->
```csharp
sprite.SortingLayer = "Crops";
```

Sprites that end up next to each other in that order and share a picture and settings are drawn together, in one
draw, so thousands of sprites using a few pictures stay cheap.

## Clicking sprites

Sprites in the world can get the same pointer events as UI elements: give the sprite's object, or a parent of it, a
component implementing `IPointerClickHandler`, `IPointerEnterHandler`, `IPointerExitHandler`, `IPointerDownHandler`,
`IPointerUpHandler`, the drag handlers or `IScrollHandler` (see [UI controls](ui-controls.md)). A handler on a parent
takes the events of every sprite under it, and `PointerEvent.Hovered` says which one the pointer is on.

- The UI comes first: a click on a panel in front of a sprite goes to the panel.
- Of the sprites (and [tilemap cells](tilemap.md#clicking-cells)) under the pointer, the one drawn on top gets the
  event: the later [sorting layer](#sorting-layers), then the highest `SortPriority`, then the nearest. Sprites with no
  pointer handler on them or above them let the pointer through to the ones behind.
- The whole rectangle counts, transparent pixels too. 3D objects don't block it.
- The game's camera decides what is under the pointer (the camera with the highest Priority).

To ask instead, without events, use the camera: `Camera.SpriteAtScreenPoint(Input.MousePosition)` is the sprite drawn
on top under the mouse, and `Camera.ScreenToWorldPoint(Input.MousePosition)` the mouse's position in the world, on the
Z = 0 plane (or another depth).

A tile that changes color when clicked, and lights up under the pointer:

```csharp
using System.Numerics;
using Mantra.Engine;

public class ClickableTile : Component, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Vector4 Normal = new(1f, 1f, 1f, 1f);
    public Vector4 Hover = new(1.3f, 1.3f, 1.3f, 1f);

    private SpriteRenderer? _sprite;
    private bool _planted;

    protected override void Start()
    {
        _sprite = GameObject.GetComponent<SpriteRenderer>();
    }

    public void OnPointerEnter(PointerEvent e)
    {
        if (_sprite is not null)
            _sprite.Color = Hover;
    }

    public void OnPointerExit(PointerEvent e)
    {
        if (_sprite is not null)
            _sprite.Color = Normal;
    }

    public void OnPointerClick(PointerEvent e)
    {
        _planted = !_planted;
        Debug.Log($"{GameObject.Name} is {(_planted ? "planted" : "empty")}");
    }
}
```

A grid cell from the mouse, without any sprite at all:

```csharp
using System;
using System.Numerics;
using Mantra.Engine;

public class GridCursor : Component
{
    public Camera? Camera;

    protected override void Update()
    {
        if (Camera is null || !Input.WasMouseButtonPressed(MouseButton.Left) || UIInput.IsPointerOverUI)
            return;

        Vector3 point = Camera.ScreenToWorldPoint(Input.MousePosition);
        int column = (int)MathF.Floor(point.X), row = (int)MathF.Floor(point.Y);
        Debug.Log($"Cell {column}, {row}");
    }
}
```

## Examples

A character that faces the way it walks:

```csharp
using System.Numerics;
using Mantra.Engine;

public class Walker : Component
{
    public float Speed = 3f;

    private SpriteRenderer? _sprite;

    protected override void Start()
    {
        _sprite = GameObject.GetComponent<SpriteRenderer>();
    }

    protected override void Update()
    {
        float move = Input.Action("Move").ReadVec2().X;   // -1 (left) to 1 (right)

        Transform.Position += new Vector3(move * Speed * Time.DeltaTime, 0f, 0f);
        if (MathF.Abs(move) > 0.1f && _sprite is not null)
            _sprite.FlipX = move < 0f;   // the picture faces right; flip it to face left
    }
}
```

A flip-book animation by hand: the sprites of a sheet shown one after another, eight a second. (A
[sprite animation](sprite-animation.md) played by an Animator does this without code, and works in Animator graphs.)

```csharp
using System.Collections.Generic;
using Mantra.Engine;

public class FlipBook : Component
{
    public float FramesPerSecond = 8f;

    private SpriteRenderer? _sprite;
    private IReadOnlyList<string> _frames = [];
    private float _time;

    protected override void Start()
    {
        _sprite = GameObject.GetComponent<SpriteRenderer>();
        if (_sprite is not null)
            _frames = _sprite.SpriteNames;   // "Walk 0", "Walk 1", ... as cut in the Sprite Editor
    }

    protected override void Update()
    {
        if (_sprite is null || _frames.Count == 0)
            return;

        _time += Time.DeltaTime;
        int frame = (int)(_time * FramesPerSecond) % _frames.Count;
        _sprite.Sprite = _frames[frame];
    }
}
```

A hit flash: the sprite turns red for a moment, then back to white.

```csharp
using System.Collections;
using System.Numerics;
using Mantra.Engine;

public class HitFlash : Component
{
    public float Seconds = 0.1f;

    public void Flash()
    {
        StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        SpriteRenderer? sprite = GameObject.GetComponent<SpriteRenderer>();
        if (sprite is null)
            yield break;

        sprite.Color = new Vector4(1f, 0.2f, 0.2f, 1f);
        yield return Wait.Seconds(Seconds);
        sprite.Color = Vector4.One;
    }
}
```

Making sprites from code: a row of coins, drawn on top of the ground.

```csharp
using System.Numerics;
using Mantra.Engine;

public class CoinRow : Component
{
    public int Count = 8;
    public float Spacing = 1.2f;

    protected override void Start()
    {
        for (int i = 0; i < Count; i++)
        {
            GameObject coin = GameObject.Scene.CreateGameObject($"Coin {i}");
            coin.Transform.SetParent(Transform);
            coin.Transform.LocalPosition = new Vector3(i * Spacing, 0f, 0f);
            coin.Transform.LocalScale = new Vector3(0.5f, 0.5f, 1f);

            SpriteRenderer sprite = coin.AddComponent<SpriteRenderer>();
            sprite.Texture = BuiltinSpriteTextures.Circle;
            sprite.Color = new Vector4(1f, 0.75f, 0.1f, 1f);
            sprite.SortPriority = 5;
        }
    }
}
```
