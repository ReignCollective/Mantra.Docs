# Tilemap

A **Tilemap** draws a grid of tiles: the ground, walls, water and roads of a 2D level, a farm's plots, a board game's
squares. One Tilemap holds as many tiles as you like, each in its own cell, and draws them in a few draws, so a level of
100,000 tiles costs about as much as a handful of sprites. Paint tiles in the Scene view with the
[Tile Palette](#painting-tiles-in-the-editor), or set them from a script.

Make one with the Hierarchy's **New > Create 2D Object > Tilemap**, or add **Add Component > Rendering > Tilemap** to an
object.

## The grid

Cells are counted from the object's position: cell (0, 0) has its bottom-left corner on the object's position, cell
(1, 0) is to its right and (0, 1) above it. Cells go on forever in every direction, negative ones too: there is no size
to set. The grid lies in the object's X/Y plane and faces -Z, like a [sprite](sprite-renderer.md), and moves, turns and
scales with the Transform. **Cell Size** is each cell's width and height in meters (1 x 1 by default).

Each tile fills its whole cell, whatever its picture's size or pivot: a 16 x 16 pixel tile and a 64 x 64 one both fill a
one-meter cell. Use the same size for all the tiles of a set.

## Tiles and the palette

A tile is a picture: an image in the project, a sprite cut from a sprite sheet in the
[Sprite Editor](../editor/sprite-editor.md), or a built-in shape. A tile set is usually one picture cut into a grid of
sprites (Grass, Dirt, Water ...).

Each Tilemap keeps a list of the tiles it uses, its **palette** (`Tiles`), and each cell holds the index of one of them.
Painting a tile in the editor, or calling `SetTile` with a picture and sprite name, adds it to the palette the first
time. Each cell can also be turned and mirrored (`TileFlags`): `FlipX`, `FlipY`, and `Rotate90`, `Rotate180` or
`Rotate270` (quarter turns to the left), so one corner tile makes all four corners.

## Painting tiles in the editor

Select a Tilemap, and the **Tile Palette** shows over the Scene view (drag its title to move it). Press the Scene view's
**2D** button to look straight at the grid.

1. Pick a **Picture**: one of the project's images, or the built-in shapes. The palette shows it with its sprites
   outlined. Cut a tile set into sprites first in the Sprite Editor (**Slice > Grid**, with the tile size).
2. Click a sprite to paint with it. Drag a box over several to paint them all at once, laid out as they are in the
   picture (a **stamp**: a tree of four tiles, a house front).
3. Pick a tool and paint in the view. The grid shows around the pointer, and the cells the brush will change are
   outlined (in red while it erases).

| Tool | What it does |
| --- | --- |
| **Select** | No brush: click to select objects and use the transform handle. Press **Escape** to come back here. |
| **Paint** | Paints the chosen tile (or stamp) where you click and drag. A quick drag leaves no gaps. |
| **Erase** | Empties the cells you click and drag over. |
| **Box** | Drag a rectangle: it fills with the chosen tile when you let go. |
| **Fill** | Fills the cells joined to the one you click (sides touching) that hold the same tile, like a paint bucket. Filling empty cells stays inside the tiles already painted. |
| **Pick** | Click a cell to pick up its tile, turned and mirrored as it is, and paint with it. |

Hold **Ctrl** or **Shift** with Paint, Box or Fill to erase instead. **Turn** turns the tiles a quarter to the left each
time (a stamp turns as a whole), and **Flip X** and **Flip Y** mirror them.

Every stroke, from pressing the button to letting go, is one step to undo. Tiles are saved with the scene, packed small:
10,000 tiles take less than a kilobyte.

## Settings

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CellSize` | `Vector2` | (1, 1) | Each cell's width and height in meters. |
| `Color` | `Vector4` | white | Multiplies every tile's colors (linear RGB) and opacity (alpha). |
| `Lighting` | `SpriteLighting` | `Unlit` | `Unlit` shows the pictures' own colors; `Lit` lets the scene's lights light the tiles, as for a [Sprite Renderer](sprite-renderer.md#colors-light-and-the-dark). |
| `Intensity` | `float` | `1` | Unlit only: how bright the tiles are. |
| `SortingLayer` | `string` | `""` | The [sorting layer](sprite-renderer.md#sorting-layers) the tiles are drawn in. |
| `SortPriority` | `int` | `0` | -100 to 100: higher draws on top, as for sprites. |

A Tilemap sorts with sprites and other see-through things as a whole (by its layer, priority and distance), so put the
ground in a lower layer or priority than the characters walking on it. Use several Tilemaps for layers of a level: one
for the ground, one for walls and props on top.

## Scripting

| Member | Description |
| --- | --- |
| `SetTile(x, y, texture, sprite = "", flags = None)` | Puts a tile in a cell: a picture (an image in the project or a built-in shape) and which of its sprites (`""` for the whole picture). Adds it to the palette if needed. |
| `SetTile(x, y, tile, flags = None)` | Puts the palette's tile number `tile` in a cell; -1 empties it. |
| `AddTile(texture, sprite = "")` | The palette index of a tile, added if it isn't there yet. Keep the number to set many cells quickly. |
| `ClearTile(x, y)`, `Clear()` | Empties a cell, or every cell. |
| `GetTile(x, y)` | The palette index of the tile in a cell, or -1 when it is empty. |
| `GetTileDefinition(x, y)` | The tile in a cell (its `Texture` and `Sprite`), or `null`. |
| `GetTileFlags(x, y)`, `HasTile(x, y)` | How the cell's tile is turned; whether the cell holds a tile. |
| `BoxFill(x0, y0, x1, y1, tile, flags = None)` | Fills a rectangle of cells, corners included. |
| `FloodFill(x, y, tile, flags = None)` | Fills the cells joined to (x, y) that hold the same tile, and returns how many changed. |
| `Tiles` | The palette: every tile the map can place, by index. |
| `Cells` | Every cell that holds a tile: its place, tile index and flags. |
| `TileCount`, `UsedBounds` | How many cells hold a tile; the smallest rectangle of cells around them, or `null` when empty. |
| `WorldToCell(position)` | The cell a world position is in. |
| `CellToWorld(x, y)` | The middle of a cell, in the world: where to put a character standing on it. |
| `CellBounds(x, y)`, `LocalBounds` | A cell's rectangle, and the used area's, in the object's own space. |
| `CellAtScreenPoint(camera, screenPoint)` | The cell under a point on the game's screen, such as `Input.MousePosition`, or `null`. The cell may be empty. |
| `Raycast(ray)` | Where a ray meets the grid: the cell and how far along the ray. |
| `TileChanged` | An event raised after a cell's tile changes, with the tilemap and the cell. |

## Examples

A level built from code: a floor of grass on dirt, with water in a pond.

```csharp
using Mantra.Engine;

public class BuildLevel : Component
{
    public int Width = 40;

    protected override void Start()
    {
        Tilemap? map = GameObject.GetComponent<Tilemap>();
        if (map is null)
            return;

        // Pictures and sprite names, as cut in the Sprite Editor.
        int dirt = map.AddTile("Sprites/Tiles.png", "Dirt");
        int grass = map.AddTile("Sprites/Tiles.png", "Grass Edge");
        int water = map.AddTile("Sprites/Tiles.png", "Water");

        map.BoxFill(0, -4, Width - 1, -1, dirt);
        map.BoxFill(0, 0, Width - 1, 0, grass);
        map.BoxFill(12, -2, 17, 0, water);
    }
}
```

A farm plot: click an empty cell to plant, click a planted one to harvest. The camera decides what is under the mouse.

```csharp
using Mantra.Engine;

public class Farm : Component
{
    public Camera? Camera;
    public int Harvested;

    private Tilemap? _map;

    protected override void Start()
    {
        _map = GameObject.GetComponent<Tilemap>();
    }

    protected override void Update()
    {
        if (_map is null || Camera is null || !Input.WasMouseButtonPressed(MouseButton.Left) || UIInput.IsPointerOverUI)
            return;
        if (_map.CellAtScreenPoint(Camera, Input.MousePosition) is not { } cell)
            return;

        TileDefinition? tile = _map.GetTileDefinition(cell.X, cell.Y);
        if (tile?.Sprite == "Soil")
        {
            _map.SetTile(cell.X, cell.Y, "Sprites/Farm.png", "Sprout");
        }
        else if (tile?.Sprite == "Sprout")
        {
            _map.SetTile(cell.X, cell.Y, "Sprites/Farm.png", "Soil");
            Harvested++;
        }
    }
}
```

A character that walks from cell to cell, but never onto water:

```csharp
using Mantra.Engine;

public class GridWalker : Component
{
    public Tilemap? Ground;
    public int X, Y;

    protected override void Start()
    {
        if (Ground is not null)
            Transform.Position = Ground.CellToWorld(X, Y);
    }

    protected override void Update()
    {
        if (Ground is null)
            return;

        int dx = 0, dy = 0;
        if (Input.WasKeyPressed(KeyCode.Left)) dx = -1;
        if (Input.WasKeyPressed(KeyCode.Right)) dx = 1;
        if (Input.WasKeyPressed(KeyCode.Up)) dy = 1;
        if (Input.WasKeyPressed(KeyCode.Down)) dy = -1;
        if (dx == 0 && dy == 0)
            return;

        TileDefinition? next = Ground.GetTileDefinition(X + dx, Y + dy);
        if (next is null || next.Value.Sprite == "Water")
            return;   // no ground there

        X += dx;
        Y += dy;
        Transform.Position = Ground.CellToWorld(X, Y);
    }
}
```

Counting the tiles of each kind, for a score or a goal:

```csharp
using System.Collections.Generic;
using Mantra.Engine;

public class TileCounter : Component
{
    public Dictionary<string, int> Counts = new();

    protected override void Start()
    {
        Tilemap? map = GameObject.GetComponent<Tilemap>();
        if (map is null)
            return;

        map.TileChanged += (_, _, _) => Count(map);
        Count(map);
    }

    private void Count(Tilemap map)
    {
        Counts.Clear();
        foreach ((int x, int y, int tile, TileFlags flags) in map.Cells)
        {
            string name = map.Tiles[tile].Sprite;
            Counts[name] = Counts.GetValueOrDefault(name) + 1;
        }
    }
}
```
