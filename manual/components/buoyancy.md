# Buoyancy

Makes a [Rigidbody](rigidbody.md) float in [Water](water.md): boats bob on the waves, crates float, stones sink. Add it
next to a Rigidbody (**Add Component > Physics > Buoyancy**); it does nothing without one.

The body is split into a few blocks, made from the bounds of the colliders on its GameObject (or from **Size** and
**Center**). Each block that is in the water is pushed up by as much water as it displaces and slowed by the water's
drag, at the block's own place. So a body floats as deep as its density says, tips back upright when it is pushed over,
and rocks with the waves under it. It runs in the physics fixed step, and only while the game plays.

Moving water carries it: a [River](water.md#rivers), or a lake or sea with a **Current**. Each block is dragged toward
the water's own speed where that block is (by **Current Drag**), so a crate drifts downstream, and a log swings round
where one end is in faster water than the other (near a bank, or in a bend).

When a body with Buoyancy is selected, the Scene view draws its floating volume as a box and a small cross at the
middle of each block, where the water pushes it.

## Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Density` | `float` | `0.5` | The body's weight against as much water. `0.5` floats half under, `0.25` a quarter under, `1` hangs just under the surface, above `1` sinks (slowly, held back by the drag). 0.05 to 10. |
| `Drag` | `float` | `1` | How strongly the water slows the body moving through it, per second, by how much of it is under. It also takes the swing out of its bobbing: with more, it settles in fewer bobs. 0 to 20. |
| `AngularDrag` | `float` | `1` | How strongly the water slows the body spinning, per second. 0 to 20. |
| `CurrentDrag` | `float` | `0.5` | How much moving water carries the body: 0 not at all, 1 at the water's own speed (as fast as **Drag** lets it catch up). At 0.5 a crate drifts at about half the river's speed. 0 to 1. |
| `Resolution` | `int` | `2` | Blocks along each side: 1 (one block: it floats, but never tips back upright) to 5. 2 (8 blocks) suits most things; a long boat may want 3 or 4. *Advanced.* |
| `Size` | `Vector3` | `0, 0, 0` | The floating volume's size in the object's own space. Zero: the colliders' bounds. *Advanced.* |
| `Center` | `Vector3` | `0, 0, 0` | The floating volume's center in the object's own space, when **Size** is set. *Advanced.* |

### Methods

| Method | Description |
| --- | --- |
| `GetFloatVolume()` | The volume that floats, in the object's own space: `(Center, Size)`. **Size** and **Center** when set, otherwise the colliders' bounds, otherwise a 1 m cube. |

### At run time (not saved)

| Property | Type | Description |
| --- | --- | --- |
| `Submerged` | `float` | How much of the body was under water at the last physics step: 0 (none) to 1 (all of it). |
| `CurrentWater` | `Water?` | The water the body was most in at the last physics step, or null. |

## Notes

- Its weight is the Rigidbody's **Mass**; the water it displaces is worked out from **Density**, so a heavy and a light
  crate of the same density float alike.
- The floating volume is a box around the colliders: a ball floats a little higher than a real one would. Set **Size**
  smaller for a tighter fit.
- Box, sphere, capsule and cylinder colliders on the same GameObject count. Mesh colliders and colliders on children do
  not: set **Size** and **Center** for those.
- Where waters overlap, each block floats in the one whose surface is highest there (see `Water.Find`).

## Example

A crate that splashes down when it is dropped, and tells the game when it does:

```csharp
using Mantra.Engine;

public class Splash : Component
{
    public AudioSource? Sound;
    private bool _wasIn;

    protected override void FixedUpdate()
    {
        Buoyancy? buoyancy = GameObject.GetComponent<Buoyancy>();
        if (buoyancy is null)
            return;

        bool isIn = buoyancy.Submerged > 0f;
        if (isIn && !_wasIn)
            Sound?.Play();
        _wasIn = isIn;
    }
}
```
