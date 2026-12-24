# Big terrains (streaming)

A terrain doesn't have to fit in memory. A big terrain file **streams**: only the part around the players is in memory
and solid, and the rest is read from the file as they travel. This is how a 12 x 12 km or 16 x 16 km world with fine
detail runs on a normal PC and on a server with many players spread over the map.

You don't turn streaming on. Every terrain file is saved so it can stream, and a terrain streams on its own when its
file is big: more than half of the streaming **budget** (128 MB of tiles, about 220 tiles). Smaller terrains, and
terrains made by scripts, are kept whole in memory as before.

## What streams

**Tiles.** A terrain is made of [tiles](terrain.md#how-a-terrain-is-stored) of 256 x 256 squares. Opening a big terrain
file reads only its table of contents: where each tile is in the file, and how high its hills reach. Each tile's
heights are read the first time something needs them:

- **Ahead of time**, on worker threads, nearest first: around characters and anchors (see below), and wherever a script
  asks with `LoadArea` or `RequestArea`.
- **On the spot** when code reads a tile nobody asked for (a script asking for a height far away). The answer is always
  right, only slower; the Game view's Stats count these as **Read on the spot**.

Tiles nobody has used for a while leave memory when the terrains are over the budget, the longest unused first. A tile
in use, or edited and not saved yet, never leaves. A dedicated server only reads heights and holes; a tile's paint and
grass are read when something draws them.

**Collision.** A streamed terrain's Terrain Collider is solid only around what needs ground:

- within **Collision Radius** (160 m) of every Character Controller (on a server: every player);
- just under every rigidbody that is moving;
- around every [Terrain Streaming Anchor](#terrain-streaming-anchor).

Tiles are made solid on worker threads before anything reaches them, and on the spot if something got there first, so
nothing ever falls through. Raycasts still hit the whole terrain, solid or not, so a long shot hits a far hill.

**Drawing.** Near the camera a streamed terrain is drawn from its tiles, and further out from the file's
[coarse copies](#saving): every 2nd sample a little way off, every 4th further, and so on. The graphics card holds about
the same amount of terrain whatever the size of the world. The whole terrain shows from the very first frame (from the
coarsest copies), and the detail fills in around the camera, nearest first, as tiles arrive. Up close it draws exactly
as the same terrain kept whole would, grass included: grass grows only near the camera, where the tiles are. Every view
(the Scene view, the Game view, a second camera) gets the detail around itself.

## The budget

`TerrainStreaming.Budget` (in bytes, 256 MB by default) is how much memory tiles read from terrain files keep before
the least recently used ones leave. At 1 m between samples a tile takes about 0.3 MB for its heights and 0.6 MB with
its paint, so the default keeps a circle about 6 km across (8 km on a server, which reads only heights). Raise it to
keep more of the world ready; lower it on a small server.

`TerrainStreaming.GpuBudget` (256 MB by default) is the graphics memory a streamed terrain draws from: room for about
320 tiles or coarse copies, whatever the spacing (a coarse copy takes as much as a tile). The default has room for the
highest **Detail** on a 4K screen. If the budget is too small for a view, the farthest detail is drawn from coarser
copies instead: nothing is missing, it's only less sharp. Set it before the terrain is first drawn.

The Game view's **Stats** show both under **Terrain**: **Tiles loaded** (memory) and **Graphics slots** (in use, of how
many, and how many are on their way). The Scene view's [Streaming overlay](terrain.md#seeing-the-shape) shows which parts are
drawn from tiles and which from coarse copies.

## Terrain Streaming Anchor

Characters and moving bodies keep the ground ready around them by themselves. Add a **Terrain Streaming Anchor**
(Add Component > Environment > Terrain Streaming Anchor) to anything else that needs ground far from every player:

- an AI that walks without a Character Controller,
- a spawn area that should be ready before anyone arrives,
- a camera flying over the map.

| Property | Default | Description |
| --- | --- | --- |
| **Radius** | 200 | Meters around the object where streamed terrains stay solid and loaded. |
| **Load Surface** | On | Also load the terrain's paint and grass there (for drawing), not only its shape. |

## Scripts

Before you put a player somewhere far away (a spawn, a teleport), wait for the ground there:

```csharp
using System.Numerics;
using Mantra.Engine;

public sealed class Teleporter : Component
{
    public Terrain? Ground { get; set; }

    public async void TeleportTo(Vector3 place)
    {
        if (Ground is not null)
            await Ground.LoadArea(place, 100f);   // done at once if it's already loaded
        Transform.Position = place;
    }
}
```

| Member | Description |
| --- | --- |
| `Terrain.LoadArea(Vector3 position, float radius)` | Reads the tiles within `radius` meters of a world position on worker threads. The task completes when they're in memory. |
| `Terrain.IsAreaLoaded(Vector3 position, float radius)` | Whether they already are. |
| `TerrainData.RequestArea(Vector3 center, float radius, bool surface = false)` | Asks for tiles around a point (in the terrain's own space) to be read ahead. Ask every frame for what you need: requests not repeated are dropped. |
| `TerrainData.IsStreamed` | Whether the terrain streams. |
| `TerrainData.LoadedTileCount` | How many tiles are in memory now. |
| `TerrainCollider.CollisionRadius` | Meters around each character where a streamed terrain is solid (160). |
| `TerrainCollider.SolidTiles` | How many tiles are solid now. |
| `TerrainStreaming.Budget` | The memory budget for tiles, in bytes. |
| `TerrainStreaming.GpuBudget` | The graphics memory budget for a streamed terrain's tiles and coarse copies, in bytes. |
| `TerrainStreaming.GpuSlots` | Graphics slots in use, how many there are, and how many are on their way. |
| `TerrainStreaming.MemoryBytes`, `TilesLoaded`, `SyncLoads` | What streaming holds now, and how many tiles were read on the spot. |

## Saving

Saving a terrain you opened from its file writes **only what changed**: the edited tiles, the far-away copies over them
(below), and a new table of contents, added to the end of the file. The file switches to the new table only at the very
end, so a save that's cut short (a crash, a power cut) leaves the terrain as it was. Once more than half of the file is
old copies of tiles, the next save writes it afresh.

That makes saving quick, but it is still one file: Git LFS stores a whole new copy each time a commit changes it. For a big
terrain in version control, [save it in blocks](terrain.md#saving-in-blocks): many small files, of which an edit changes
only the ones it touches. It streams the same. Changing only foliage settings
[doesn't touch the ground's files](foliage.md#how-foliage-is-stored) either way.

Terrain files also keep **coarse copies** of the terrain: every 2nd sample of 2 x 2 tiles, every 4th of 4 x 4 tiles, and
so on, up to a handful of copies that cover the whole map. They add about a third to the file, and far
terrain is drawn from them without reading the tiles there.

Older terrain files open as before (whole) and are saved in the new form the next time you save them.

The coarse copies are made when you save. An edit you haven't saved shows at once up close (on the tiles), and in the
distance after the next save.

## Sizes

| World | Spacing | Tiles | File | Memory if kept whole |
| --- | --- | --- | --- | --- |
| 4 x 4 km | 1 m | 256 | 48 MB | 150 MB |
| 12 x 12 km | 2 m | 576 | 124 MB | 340 MB |
| 12 x 12 km | 1 m | 2,209 | 418 MB | 1.3 GB |
| 16 x 16 km | 1 m | 3,969 | 757 MB | 2.4 GB |

File sizes are for rolling hills (the Network Load Test's); rougher ground and lots of painting make bigger files.
While streaming, memory stays near the budget whatever the size of the world: a server with 48 players spread over
12 x 12 km or 16 x 16 km kept about 550 tiles (175 MB).

1 m between samples is a good choice for a big open world; 2 m is lighter and fine for rolling hills.
