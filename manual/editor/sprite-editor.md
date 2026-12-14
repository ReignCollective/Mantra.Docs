# Sprite sheets and the Sprite Editor

A **sprite sheet** is one picture holding many sprites: the frames of a walk, the tiles of a level, a page of props.
The **Sprite Editor** cuts a picture into named sprites (slices), and a [Sprite Renderer](../components/sprite-renderer.md)
then shows one of them by name. The picture stays one file and one texture, so sprites cut from the same sheet are drawn
together. A [Tilemap](../components/tilemap.md) paints a sheet's sprites as tiles.

## Opening it

Select a picture in the Assets panel. Its Properties show:

- **Sprite Preset**: **Pixel Art** sets the picture up for pixel art sprites in one click (Wrap **Clamp**, Filter
  **Pixelated Sharp**: crisp square pixels at every size). **Smooth** is the same for painted or high-resolution art
  (Wrap **Clamp**, Filter **Smooth**). Both can be undone.
- **Sprites**: how many sprites the picture is cut into ("Whole picture" when it isn't cut).
- **Open Sprite Editor**: opens the Sprite Editor with the picture, in a tab beside the Scene view.

## Cutting the whole picture

On the right, **Cut the whole picture** cuts it in one go. Pick a **Type**:

- **Grid by Cell Size**: cells of a fixed size, in pixels (16 x 16, 32 x 32...).
- **Grid by Cell Count**: the picture split into so many columns and rows.
- **Automatic**: one sprite around each separate shape (pixels touching each other, corners included, that aren't
  fully see-through). For sheets whose sprites aren't on a grid. Specks smaller than 2 pixels are left out.

For the grids, **Offset** is where the first cell starts (a border around the sheet) and **Gap** the pixels between
cells. **Skip empty cells** leaves out cells with nothing visible in them. **Pivot** is the pivot every new sprite gets
(**Bottom** stands a character's feet on its position).

Press **Slice**. The sprites are named after the picture and numbered left to right, then top to bottom: `Walk 0`,
`Walk 1`, `Walk 2`... Slicing replaces every sprite the picture had; **Delete All** removes them all, so the picture is
one whole sprite again.

## Drawing and adjusting sprites

The picture fills the view, its sprites outlined with their names. Pixel art stays crisp at any zoom.

- **Drag** on the picture, away from any sprite, to draw a new one. Its edges snap to whole pixels.
- **Click** a sprite to select it. **Drag** it to move it, and drag its edges or corners to resize it.
- **Delete** (or Backspace) removes the selected sprite. **Escape** deselects.
- **Scroll** to zoom around the pointer, **middle-drag** to pan, **F** to fit the picture in the view.

The selected sprite's **Name**, **Position** (its top-left corner, in pixels from the picture's top-left corner),
**Size** and **Pivot** are on the right. The pivot is a preset (Center, Bottom, Top Left...) or any point as a fraction of
the sprite's size from its bottom-left corner; the view marks it with a small square.

Every change is saved to the picture's `.meta` file straight away and can be undone with **Ctrl+Z**. Sprites using the
picture follow at once, in the Scene view and in play.

Names are how Sprite Renderers find their sprite. Renaming a sprite leaves the renderers that showed it with a missing
name (they show the whole picture, and their Properties list the name as missing) until you pick the sprite again.

## Using a sprite from a sheet

On a Sprite Renderer, set **Texture** to the sheet. **Sprite** then lists the sheet's sprites: pick one. **Whole
Picture** (the default) shows all of it. A sprite cut from a sheet brings its own pivot, so the renderer's **Pivot** is
only shown for the whole picture. Its size is its own pixels over **Pixels Per Unit**.

A sprite is drawn only from its own pixels: the sprites beside it on the sheet never blend in at its edges, even with
smooth filtering.

A UI [Image](../components/ui.md#image) can show a sprite of a sheet the same way: set its **Texture** to the sheet and
pick the **Sprite**, so all of a game's icons can come from one picture. (UI images don't keep smooth filtering away
from the neighbouring sprites, so with smooth filtering leave a pixel of space between icons; pixel art with
**Pixelated Sharp** needs none.)

## Making an animation

Select one sprite of a run of frames and click **Make Animation**: it makes a [sprite animation](../components/sprite-animation.md)
beside the picture from that sprite and every sprite named like it apart from a number at the end (`Walk 1` to
`Walk 4` make `Walk.anim`), in the sheet's order, and shows it in Properties.

## Where it is kept

The sprites live in the picture's `.meta` file, beside its ID and import settings:

```json
{
  "id": "2f8a5dab68b84d3a9380864d52a30af4",
  "texture": { "wrap": "Clamp", "filter": "PixelatedSharp", "colorSpace": "Auto", "maxSize": 0 },
  "sprites": [
    { "name": "Walk 0", "x": 0, "y": 0, "width": 16, "height": 16, "pivotX": 0.5, "pivotY": 0 },
    { "name": "Walk 1", "x": 16, "y": 0, "width": 16, "height": 16, "pivotX": 0.5, "pivotY": 0 }
  ]
}
```

`x` and `y` count from the picture's top-left corner, as in a paint program; the pivot counts from the sprite's
bottom-left corner, as the Sprite Renderer's Pivot does.

## From scripts

`SpriteRenderer.Sprite` is the name of the sprite shown, and `SpriteRenderer.SpriteNames` lists the names its picture
has. `SpriteSheet.Of(texture)` gives a picture's sprites (`Slices`, each with `Name`, `X`, `Y`, `Width`, `Height` and
`Pivot`). See [Sprite Renderer](../components/sprite-renderer.md#examples) for a flip-book animation made this way.
