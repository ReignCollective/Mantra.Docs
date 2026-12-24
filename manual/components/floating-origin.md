# Floating Origin

Positions in Mantra are single-precision floats. Near the world's origin they're precise to a small fraction of a
millimeter, but they lose precision as they get bigger: 8 km out, a position can only move in steps of about half a
millimeter, and physics, animation and the camera start to shake. A **Floating Origin** fixes that for big worlds. It
keeps the player near the origin by moving the whole world back toward it now and then, so everything around the
player always has small, precise positions, however far they travel.

You only need one for worlds bigger than about 4 x 4 km. Smaller worlds work the same with or without it.

## Using it

Add a **Floating Origin** (Add Component > Environment > Floating Origin) to the camera, or to the player the camera
follows. That's all. When it gets more than **Distance** from the origin, the whole world moves back by a whole number
of **Step**s at the very start of a frame, before anything reads a position. Nothing jumps on screen.

| Property | Default | Description |
| --- | --- | --- |
| **Distance (m)** | 1,000 | How far the object may get from the origin before the world moves back. At 1,000 m, positions near it are precise to about 0.06 mm. |
| **Step** | 256 | The world moves by whole multiples of this many meters. Round numbers keep every move exact, so nothing drifts after many moves, and keep terrain tiles lined up. |
| **Vertical** | Off | Also move the world up and down when the object climbs or falls past Distance. For flying and space games; most worlds are wide, not tall. |

Only one Floating Origin is used at a time: the most recently enabled one.

## What moves with the world

When the world moves, everything that has a position moves with it, the same frame:

- every object in every loaded scene;
- physics bodies and characters (resting bodies stay asleep, moving ones keep moving smoothly, joints keep working);
- particles that simulate in world space;
- [decals placed from code](decals.md#many-decals-from-code) in world space;
- sound sources and the listener (no Doppler jump);
- water: its waves, ripples and foam stay where they were in the world;
- fog height and drifting fog, puddles, grass wind, motion blur and anti-aliasing history, shadow cascades;
- debug lines and shapes;
- in the editor, the Scene view's camera.

The Game view's **Stats** show where the world is under **World > Origin**, and the Floating Origin's Properties show it
too.

## Scripts: World.Origin

Every world has a `World.Origin` (`Scene.World.Origin` from a component). Its `Offset` says how far the world has moved,
in doubles, so a position's **real place on the map** is its position plus the offset:

| Member | Description |
| --- | --- |
| `Offset` | Where the world's origin is on the map, as a `Vector3d` (doubles). Zero until the world first moves. |
| `ToAbsolute(Vector3 position)` | The real map position (a `Vector3d`) of a position in the world. |
| `ToLocal(Vector3d mapPosition)` | The position in the world now of a real map position. |
| `Shifted` | An event raised after the world moves, with how far everything moved (a `Vector3`, added to every position). |
| `Shifts` | How many times the world has moved. |
| `ShiftBy(Vector3 delta)` | Moves the world now (everything's positions change by `delta`). |
| `MoveTo(Vector3d offset)` | Moves the world so its origin is at this map position (rounded to whole meters). |
| `Locked` | While true, Floating Origins don't move the world (`ShiftBy` and `MoveTo` still do). |

Most scripts need none of this: transforms, physics and everything listed above move by themselves. Use it when a
script **keeps a position of its own** in a field (a patrol point, a spawn point, the last place something was seen):

- Keep it as a map position: `Vector3d target = Scene.World.Origin.ToAbsolute(somewhere);`, and turn it back into a
  world position when you use it: `Scene.World.Origin.ToLocal(target)`. Then it never needs updating.
- Or move it yourself when the world moves:

```csharp
using System.Numerics;
using Mantra.Engine;

public sealed class Patrol : Component
{
    private Vector3 _next;   // a position in the world: moves when the world does

    protected override void OnEnable() => Scene.World.Origin.Shifted += Moved;
    protected override void OnDisable() => Scene.World.Origin.Shifted -= Moved;

    private void Moved(Vector3 delta) => _next += delta;
}
```

Save games and anything sent to other programs should store map positions (`ToAbsolute`), never world positions.

## Multiplayer

Floating origins work in multiplayer with no extra setup (see [Networking: large worlds](../scripting/networking-large-worlds.md)):

- Positions are sent as real map positions. Each machine adds or removes its own offset, so every client's world can
  move with its own camera and they still agree on where everything is.
- A **dedicated server** never moves its world (its origin is locked at zero). Keep the map centered on the origin: a
  12 x 12 km or 16 x 16 km map is then at most 8 km from it, where single precision is still better than a millimeter.
- A **player hosting** the game is a client too, so its world moves with its camera like everyone else's.
- Interpolation, prediction, hitboxes and lag compensation all move with the world: movement stays smooth, and
  predicted players aren't corrected because of a move.

## Big terrains

A [streamed terrain](terrain-streaming.md) works with a Floating Origin: tiles are found from map positions, so moving
the world doesn't load or unload anything.
