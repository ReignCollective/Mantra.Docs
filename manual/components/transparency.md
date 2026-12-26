# Transparent materials

Glass, holograms, force fields, stained glass and objects that fade out are drawn with a **Transparent** material,
or by turning down a Mesh Renderer's `Alpha`. Glass can also bend, tint and blur what is seen through it: see
[Refraction and frosted glass](#refraction-and-frosted-glass).

## Making a material see-through

Select a material (`.mat`) and set **Alpha Mode** to **Transparent**. The **Transparency** section then shows:

| Setting | Default | What it does |
| --- | --- | --- |
| **Alpha** | `1` | How much of the surface is there, 0 to 1. Multiplied with the base map's alpha (and the renderer's `Alpha`). |
| **Blend** | `Normal` | How it mixes with what is behind it (see below). |
| **Keep Reflections** | on | Normal only. Alpha fades the surface's own color but not its reflections and highlights, so clear glass (alpha near 0) still shows the sky and the sun's glint. Off: everything fades, for an object fading out. |
| **Soft Edges** | `0` | Meters. The surface fades out where it comes this close to a solid surface behind it, so a force field, a mist plane or a water sheet shows no hard line where it cuts into the ground. 0 is off. |
| **Refraction** | `0` | Normal only. How strongly the surface bends what is seen through it, 0 to 1. Above 0 the surface is real glass: see [Refraction and frosted glass](#refraction-and-frosted-glass). |
| **Thickness** | `0.1` | Meters, shown when Refraction is above 0. How much glass the light goes through: thicker glass is darker and more colored. |
| **Two Sided** | on | Draws the faces turned away from the camera first, then the ones turned toward it, so a glass ball shows its far side through its near side. Off: only the faces turned toward the camera. |
| **Sort Priority** | `0` | See [Draw order](#draw-order). |

### Blend modes

| Blend | Looks like | What it does |
| --- | --- | --- |
| `Normal` | Tinted glass, ghosts, fading objects | Covers what is behind it by its alpha. |
| `Additive` | Holograms, beams, glows, force fields | Adds its light to what is behind it. It never darkens; alpha scales how much it adds. |
| `Multiply` | Stained glass, colored filters, dirt | Darkens what is behind it by its color. It never brightens; alpha scales how strongly it filters. It is not lit. |

None of them adds light that is not there: in a dark scene a Normal or Multiply surface draws nothing, and an Additive
one shows only its own emission.

### Built-in materials

Five see-through materials ship with the engine. Pick them in a Mesh Renderer's **Material** slot (they are listed
after **None**), or set the reference from a script:

| Reference | What it is |
| --- | --- |
| `BuiltinMaterials.Glass` (`"builtin:Glass"`) | Clear glass: no color of its own (alpha 0), only reflections and highlights, so a dim room behind it keeps its colors in daylight. |
| `BuiltinMaterials.RefractiveGlass` (`"builtin:Refractive Glass"`) | Clear glass that bends what is behind it, faintly green where it is thick (lenses, glass balls, bottles). |
| `BuiltinMaterials.FrostedGlass` (`"builtin:Frosted Glass"`) | Rough glass: what is behind it shows blurred (shower doors, frosted windows, ice). |
| `BuiltinMaterials.Hologram` (`"builtin:Hologram"`) | A glowing cyan Additive surface with soft edges. |
| `BuiltinMaterials.StainedGlass` (`"builtin:Stained Glass"`) | Amber glass that colors what is seen through it (Multiply). |

To change one, make a material file with the values you want.

## Refraction and frosted glass

Set **Refraction** above 0 on a Normal see-through material and it behaves like real glass:

- **It bends what is behind it.** Each point shows what lies a little to the side, moved by the surface's normal (its
  normal map included). Things far behind the glass bend more than things just behind it, as through a lens, so a
  glass ball turns the room behind it upside down. 0.1 to 0.3 suits most glass; 1 is a strong lens.
- **It tints what comes through by its base color.** The base color is what 0.1 m of the glass lets through; thicker
  glass (**Thickness**) is darker and more colored, and where the light crosses the glass at a slant (the rim of a
  ball) it goes through more of it. Clear glass is a white base color. Light coming through is never brighter than it
  was: glass only takes light away.
- **Rough glass is frosted.** The **Roughness** blurs what is seen through it: about 0.05 is clear, 0.3 is frosted,
  0.55 and up is milky.
- Its own color (**Alpha**) and its reflections are laid over what comes through, as before.

Use a small Refraction (such as `0.01`) for colored or frosted glass that should hardly bend.

How it works: when a view has refractive glass in sight, it copies the lit scene (every solid surface and the sky)
after drawing it, with a few blurred smaller copies, and glass looks into that copy. So:

- Glass shows only what is **on screen**. Near the edges of the screen, what would come from off screen shows unbent.
- A see-through thing **behind** refractive glass (a plain pane, smoke, a hologram) shows through it, but **unbent**
  and not blurred, because it is drawn after the copy. That is fine for windows; avoid frosted glass over particles
  that must look blurred.
- Refractive glass (or [water](water.md)) **behind** refractive glass is seen properly, bent, blurred and tinted by
  both: where the near glass covers the far one on screen, the view copies the lit scene again just before it (a
  frosted meeting-room wall in front of a fish tank). That costs one more copy each time, up to 4 a frame; the
  profiler counts them under `Render.SceneColorCopies` and times them under `GPU.SceneColor`.
- If the bent view would show something that is in front of the glass, the glass shows what is straight behind it
  instead, so nothing in front of the glass appears in it.
- **Two Sided** refractive glass is passed through twice (its far side, then its near side), so a ball's Thickness
  counts twice.
- The copy costs a little GPU time and memory (about 22 MB at 1920x1080), only in views that have refractive glass in
  sight. The profiler shows it under `GPU.SceneColor`.

## Fading any object

A Mesh Renderer's `Alpha` (0 to 1, default 1) is multiplied with its material's alpha. Below 1 an **Opaque** or
**Masked** material is drawn see-through too, with everything fading (its reflections included), so a script can fade
one object out without a material of its own. Many objects can share a material and each fade on its own.

## Draw order

See-through things are drawn after every solid surface and the sky, one object at a time, from the farthest to the
nearest, so nearer ones blend over farther ones. An object's distance is that of the nearest point of its bounds, or,
when the camera is inside its bounds, of where the view leaves them. So one mesh that holds every window of a building
still draws after the desks and their contact shadows seen through it, and a glass court around the camera draws after
what stands in the court in front of its far wall. Particle systems are sorted
in the same list, so smoke drifting between two glass panes is drawn between them. [Water](water.md) is drawn in the same list too:
see-through objects wholly under a water's surface come before it (they show through it), everything else after it.

Sorting whole objects can go wrong where two see-through objects overlap or one is inside another (a glass box with a
hologram inside it). **Sort Priority** fixes that: a lower priority is always drawn before (behind) a higher one,
whatever their distance. It is on the material, on each Mesh Renderer (`SortPriority`, added to the material's) and on
each Particle System (under **Advanced**). It goes from -100 to 100.

Above Sort Priority are **sorting layers**, named in **Settings > Sorting Layers**: Mesh Renderers, Particle Systems and
Sprite Renderers pick one, and a layer further up draws on top whatever the priorities. Sort Priority then orders things
inside a layer. See [Sorting layers](sprite-renderer.md#sorting-layers).

The `glass` [test scene](../tools/test-scenes.md) (**Debug > New Glass Layers Test**) lays out these cases side by
side: glass behind glass, deep stacks, one long glass mesh, things inside a glass box, water behind glass, every blend
mixed, and two cases sorting cannot get right (crossing panes, and frosted glass over smoke, which shows the smoke
sharp).

## Shadows

A **Normal** see-through object casts a shadow as see-through as it is: a half-clear pane casts about half a shadow,
clear glass almost none, and an object fading out loses its shadow with it. **Additive** and **Multiply** objects cast
no shadow. Turn off the renderer's **Cast Shadows** for none at all. Light that passes through colored glass is not
colored yet.

## Good to know

- See-through objects are not in the depth prepass, so they get no screen-space ambient occlusion, no screen-space
  reflections of their own (they reflect the sky and reflection probes) and no contact shadows. They do receive
  shadows and every light.
- They are fogged like solid surfaces.
- Each see-through object is one draw call (two for a Two Sided Normal one), and every layer of them over a pixel is
  shaded again. Many large overlapping see-through objects (overdraw) cost GPU time: the profiler shows it under
  `GPU.Transparent`.
- With **TAA**, see-through surfaces trust the current frame more, so moving glass and particles smear less.
- Baked lighting ([Probe Volume](probes.md)) sees static see-through objects as the camera does: they dim and tint
  the light that passes through them, and their glow is light. See
  [See-through surfaces in a bake](probes.md#see-through-surfaces-in-a-bake).
- Refractive glass costs a little more again: see [Refraction and frosted glass](#refraction-and-frosted-glass).

## Examples

### Fading an object out and back in

```csharp
using Mantra.Engine;

// Fades this object out when the player is near it (a wall that lets you see past it), and back in when they leave.
public class FadeWhenNear : Component
{
    public GameObject? Player { get; set; }
    public float Distance { get; set; } = 4f;
    public float FadedAlpha { get; set; } = 0.25f;
    public float Speed { get; set; } = 3f;

    private MeshRenderer? _renderer;

    protected override void Start() => _renderer = GameObject.GetComponent<MeshRenderer>();

    protected override void Update()
    {
        if (_renderer is null || Player is null)
            return;

        bool near = (Player.Transform.Position - Transform.Position).Length() < Distance;
        float target = near ? FadedAlpha : 1f;
        float step = Speed * Time.DeltaTime;
        _renderer.Alpha = MathF.Abs(_renderer.Alpha - target) <= step ? target : _renderer.Alpha + MathF.Sign(target - _renderer.Alpha) * step;
    }
}
```

### A glass window and a hologram from code

```csharp
using System.Numerics;
using Mantra.Engine;

// Builds a window pane of clear glass and a spinning hologram cube behind it.
public class GlassDemo : Component
{
    private Transform? _hologram;

    protected override void Start()
    {
        GameObject pane = Scene.CreateGameObject("Window", Transform);
        pane.Transform.LocalScale = new Vector3(2f, 1.5f, 0.02f);
        MeshRenderer glass = pane.AddComponent<MeshRenderer>();
        glass.Mesh = BuiltinMeshes.Cube;
        glass.Material = BuiltinMaterials.Glass;

        GameObject cube = Scene.CreateGameObject("Hologram", Transform);
        cube.Transform.LocalPosition = new Vector3(0f, 0f, 2f);
        cube.Transform.LocalScale = new Vector3(0.6f);
        MeshRenderer hologram = cube.AddComponent<MeshRenderer>();
        hologram.Mesh = BuiltinMeshes.Cube;
        hologram.Material = BuiltinMaterials.Hologram;
        _hologram = cube.Transform;
    }

    protected override void Update()
    {
        if (_hologram is not null)
            _hologram.LocalRotation *= Quaternion.CreateFromAxisAngle(Vector3.UnitY, Time.DeltaTime);
    }
}
```

### Thick colored glass and a frosted pane from code

```csharp
using System.Numerics;
using Mantra.Engine;

// Materials for a green glass bottle (bends and darkens toward its rim) and a frosted shower door.
public static class RefractiveMaterials
{
    public static Material BottleGlass() => new()
    {
        BaseColor = new Vector3(0.45f, 0.8f, 0.5f),
        Alpha = 0.03f,
        Roughness = 0.04f,
        AlphaMode = AlphaMode.Transparent,
        Blend = BlendMode.Normal,
        Refraction = 0.25f,
        Thickness = 0.15f,
    };

    public static Material ShowerDoor() => new()
    {
        BaseColor = new Vector3(0.95f, 0.97f, 1f),
        Alpha = 0.1f,
        Roughness = 0.45f,
        AlphaMode = AlphaMode.Transparent,
        Blend = BlendMode.Normal,
        Refraction = 0.02f,
        Thickness = 0.01f,
        TwoSided = false,
    };
}
```

### A see-through material made by a script

```csharp
using System.Numerics;
using Mantra.Engine;

// Writes a blue glass material into the project's Assets folder (once), for tools that set up scenes.
public static class GlassMaterials
{
    public static Material BlueGlass() => new()
    {
        BaseColor = new Vector3(0.15f, 0.35f, 0.9f),
        Alpha = 0.35f,
        Roughness = 0.08f,
        AlphaMode = AlphaMode.Transparent,
        Blend = BlendMode.Normal,
        KeepReflections = true,
        TwoSided = true,
    };
}
```
