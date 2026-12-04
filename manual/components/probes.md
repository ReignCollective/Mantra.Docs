# Probe Volume and Reflection Probe

Baked lighting: light that bounces around the scene, worked out ahead of time instead of every frame. Lights in
Mantra light surfaces directly; these two components add the light that bounces off walls and floors (global
illumination), and reflections that line up with a room.

Both are **baked**: nothing changes until you press **Bake** in the Scene Lighting panel, which writes the results to
files in `Assets`. The bake is a record of the scene's lights, emissive surfaces and sky at that moment: bake again
after changing them. Lights that move or change while playing do not update baked light.

A view with no light at all (no lights, no emissive surfaces, no environment light) ignores baked data, so a dark
scene stays exactly dark.

## Probe Volume

A box of space filled with a grid of light probes. Each probe stores the light arriving at it from every direction,
after `Bounces` bounces off the scene's static objects (those with **Static** ticked), and how far it can see in each direction (so light does not
leak through walls). Every surface inside the box, static or moving, gets its diffuse indirect light from the nearest
probes.

The box is centered on the GameObject's position, `Size` meters across, aligned with the world axes (rotation is
ignored).

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Size` | `Vector3` | `(10, 4, 10)` | The box, in meters. Never below 0.1. |
| `Spacing` | `float` | `1` | About how far apart the probes are, in meters (0.1 to 100). The grid has 2 to 32 probes on a side. |
| `Bounces` | `int` | `2` | How many times light bounces in the bake, 1 to 8. 1: light from lit surfaces only. |
| `Intensity` | `float` | `1` | Multiplies the baked light. 0 switches it off; never negative. |
| `BakedData` | `string` (asset, `.probes`) | `""` | The baked probes, written by the bake. `""` until then. |
| `ProbeCounts` | `(int X, int Y, int Z)` | | How many probes the grid has along each axis. Read only. |
| `Bounds` | `(Vector3 Min, Vector3 Max)` | | The box's corners in world space. Read only. |

Smaller spacing captures light more finely, at the cost of a longer bake and more memory: a room usually looks right
at 0.5 to 1 m.

## Reflection Probe

What the scene looks like from one point, used for the reflections of everything inside its box. The reflection is
box-projected, so it lines up with the room's walls. It replaces the sky's reflection where it applies; screen-space
reflections (a [Camera](camera.md) effect) take over where they find something on screen.

The box is centered on the GameObject, `Size` meters across, aligned with the world axes.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Size` | `Vector3` | `(10, 4, 10)` | The box, in meters: where the reflection is used, and the walls it is projected onto. |
| `BlendDistance` | `float` | `0.5` | How far inside the box's faces the probe fades in, in meters. |
| `Intensity` | `float` | `1` | Multiplies the reflection. Never negative. |
| `BakedImage` | `string` (asset, `.hdr`) | `""` | The baked reflection (an equirectangular `.hdr`), written by the bake. `""` until then. |
| `Bounds` | `(Vector3 Min, Vector3 Max)` | | The box's corners in world space. Read only. |

It shows the sky only when the scene's reflections are set to Sky.

## Setting one up

1. Right click in the Hierarchy > **Create Lighting** > **Light Probe Volume** (and a **Reflection Probe**), and size its box to
   cover the room or area.
2. Tick **Static** on the room's walls, floor and furniture: the bake only sees static objects. Put the lights where
   they will be.
3. Press **Bake** in the Scene Lighting panel. The status bar shows the bake's progress.

## Example: switching baked light with the lights

Baked light does not follow lights that change while playing, so a script switching a room's lights off should dim
its baked light too:

```csharp
using Mantra.Engine;

// A light switch for a room: Interact toggles the room's lamp and its baked bounce light and reflections together.
// Pick the lamp, the room's Probe Volume and its Reflection Probe in the inspector.
public class RoomLights : Component
{
    public Light? Lamp { get; set; }
    public ProbeVolume? BounceLight { get; set; }
    public ReflectionProbe? Reflections { get; set; }

    private bool _on = true;
    private float _lampIntensity;

    protected override void Start()
    {
        if (Lamp is not null)
            _lampIntensity = Lamp.Intensity;
    }

    protected override void Update()
    {
        if (!Input.Action("Interact").WasPressedThisFrame)
            return;

        _on = !_on;
        if (Lamp is not null)
            Lamp.Intensity = _on ? _lampIntensity : 0f;
        if (BounceLight is not null)
            BounceLight.Intensity = _on ? 1f : 0f;
        if (Reflections is not null)
            Reflections.Intensity = _on ? 1f : 0.05f;   // a little: windows and the sky still show
    }
}
```
