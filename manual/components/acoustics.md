# Acoustics

**Acoustics** makes sound behave like it does in buildings: a source behind a wall is muffled by the wall, a source
in the next room is heard through the doorway, and a bare stone hall rings while a carpeted bedroom stays dry. Mantra
traces it through the scene's **colliders**, and each collider's **Acoustic Material** decides how much of the sound
gets through. A thin wooden wall lets the low rumble through and stops the treble, so what is behind it sounds dull
and distant. A thick concrete wall lets almost nothing through.

Acoustics is optional and off by default: the plain [Audio Source and Audio Listener](audio.md) work without it.
Turn it on in **Project Settings > Audio > Acoustics**.

To hear it, open **Debug > New Acoustics Demo** and press Play: a small house with a radio inside and birds outside,
with the listener walking round it and in through its sliding door. Inside, the empty brick room rings; out in the
garden it does not.

## How it works

A few times a second, Acoustics casts rays from the listener to points spread over each playing source (a sphere,
**Source Radius** across). Along each ray, every collider it passes through multiplies what gets through by its
material's **transmission**, in three bands: low (around 400 Hz), mid (around 2.5 kHz) and high (around 15 kHz). The
source then plays through a three-band filter set to the average of its rays. Because the rays aim at different points
of the source, a source sliding out from behind a corner gets clearer gradually, not all at once, and the change glides
over about a tenth of a second.

The rays are cast on Acoustics' own thread, against its own copy of the colliders (sharing their shapes, so it costs
little memory). It never waits for the main thread, and the main thread never waits for it.

What blocks sound:

- Every enabled collider with **Blocks Sound** on (the default), static or on a Rigidbody. Moving ones are followed.
- Not triggers, and not Character Controllers.
- Not the source's own colliders, nor those of the Rigidbody it rides on. The same goes for the listener, so a camera
  inside a player's collider still hears everything.

Only positioned (Spatial) sources with **Acoustics** on are traced, and only those inside their Max Distance. When more
are playing than the quality allows, the most important (by Priority, then the loudest) are traced.

## Around corners

When a source is mostly blocked, Acoustics also looks for the way round: through open air, along doorways, windows left
open and corridors. It finds the shortest such way and pulls it tight to its corners. Sound along it is as loud as its
length allows (the source's own rolloff, out to Max Distance) and loses some treble at each bend: a right angle keeps
about 90 % of the lows, 60 % of the mids and 30 % of the highs. It fills in only the part of the source the walls hide.

The sound then seems to come from the first corner, such as the doorway, as much as it arrives that way. Walk into the
room and the direction slides back to the source itself.

Open air is worked out from the static colliders (ones without a Rigidbody), in half-meter cells, as it is first
needed. Moving colliders, such as doors on a kinematic Rigidbody, close the cells they fill, so a shut door closes the
way round and the sound behind it is only what gets through the door. The way round is looked for within 4 meters
above and below, and only for so many sources each update (Low 2, Medium 8, High 16).

## Room sound

With **Room Sound** on (it is, whenever Acoustics is), positioned sounds also ring in the room the listener is in.
Each update, rays leave the listener in all directions and bounce around up to three times, losing some of each band
at every bounce by the surface's **absorption**, and spreading out by its **scattering**. From them Acoustics works
out:

- how big the room is (how far sound travels between bounces),
- what its surfaces keep of each band,
- how enclosed it is (how many rays hit something; out in the open most fly off into the sky).

That gives how long the room rings in each band (its decay time), which sets one shared reverb in the mixer. The
nearest surface in each of six directions gives an early echo, heard from its side. The measurement blends over about
half a second, so walking from a hall into a corridor changes the sound smoothly, and out in the open the reverb fades
away.

Every positioned source with **Acoustics** on feeds the reverb. Its share falls off with distance more gently than
its direct sound, so a far source sounds more distant, not only quieter. A source behind a wall feeds it less. Turn it
down for one source with its **Room Sound** value (a voice on a radio that should stay dry), or for everything with
**Room Sound Level**.

## Acoustic materials

An acoustic material says how a surface treats sound. Give one to a collider in its **Acoustic Material** field: pick
a built-in preset, or a `.acmat` file (Assets panel > right click > **Create > Acoustic Material**). A collider without
one sounds like **Generic**.

| Value | Description |
| --- | --- |
| Transmission Low, Mid, High | The part of each band that passes through: 0 blocks it all, 1 is as if the surface were not there. This is what muffles sound behind walls. |
| Absorption Low, Mid, High | The part of each band a bounce off the surface loses: 0 is a mirror, 1 swallows it all. Hard rooms (low absorption) ring longer. |
| Scattering | 0 bounces sound like a mirror, 1 spreads it everywhere. |

The material's inspector has a **Copy a preset...** menu to start from a built-in one.

Built-in presets (transmission low / mid / high):

| Preset | Transmission | Sounds like |
| --- | --- | --- |
| Generic | 0.100 / 0.050 / 0.030 | An ordinary wall. The default. |
| Brick | 0.015 / 0.015 / 0.015 | A solid brick wall. |
| Concrete | 0.015 / 0.002 / 0.001 | Almost nothing gets through. |
| Ceramic Tile | 0.060 / 0.044 / 0.011 | |
| Gravel | 0.031 / 0.012 / 0.008 | |
| Carpet | 0.020 / 0.005 / 0.003 | |
| Glass | 0.060 / 0.044 / 0.011 | A window: muffled but clear. |
| Plaster | 0.056 / 0.056 / 0.004 | |
| Wood | 0.070 / 0.014 / 0.005 | A door: the bass comes through. |
| Metal | 0.200 / 0.025 / 0.010 | Thin sheet metal. |
| Rock | 0.015 / 0.002 / 0.001 | |
| Foliage | 0.600 / 0.400 / 0.250 | Bushes and leaves: a little duller. |
| Fabric | 0.500 / 0.250 / 0.120 | A curtain. |
| Water | 0.020 / 0.010 / 0.005 | |

In a script or a field, a preset is the reference `"Builtin:"` followed by its name, such as `"Builtin:Concrete"`.

## Settings

**Project Settings > Audio > Acoustics**, saved with the project in `ProjectSettings/Audio.json`:

| Setting | Default | Description |
| --- | --- | --- |
| Acoustics | off | Traces sound through the colliders. |
| Quality | Medium | Low: 8 sources, 8 rays each, 64 room rays, 10 times a second. Medium: 32 sources, 16 rays each, 128 room rays, 15 times a second. High: 64 sources, 32 rays each, 256 room rays, 30 times a second. |
| Room Sound | on | Positioned sounds ring in the listener's room: a reverb shaped by its size, materials and openness, and early echoes off the nearest walls. |
| Room Sound Level | 1 | How loud the room sound is, 0 to 2. 1 is natural. |

On a collider:

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AcousticMaterial` | `string` (asset, `.acmat`) | `""` | How the surface treats sound: a `.acmat` file or a built-in preset (`"Builtin:Wood"`). `""` is Generic. |
| `BlocksSound` | `bool` | `true` | Under **Advanced**. Turn it off for small or loose things that should not muffle sound, such as debris. |

On an Audio Source (only shown when Spatial is on):

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Acoustics` | `bool` | `true` | Turn it off for sounds that should always be heard clearly. |
| `SourceRadius` | `float` | `0.5` | Under **Advanced**. How big the sound is, in meters: the rays aim at points over a sphere this size. 0 is a point. |
| `RoomSound` | `float` | `1` | Under **Advanced**. How much it rings in the listener's room: 0 none, 1 natural, up to 2. |
| `Occlusion` | `Vector3` | | Read only: what gets through right now (X low, Y mid, Z high), 1 when nothing is in the way. |

From scripts, `Audio.Acoustics` turns it on or off while playing (for example from a game's own options menu),
`Audio.AcousticsQuality` sets the quality, and `Audio.RoomSound` and `Audio.RoomSoundLevel` the room sound. All start
each Play at the project's settings. `Scene.World.AcousticRoom` is the room as last measured: its `Decay` (seconds
per band), `Enclosed` (0 open air to 1 closed), `MeanFreePath` (meters between bounces) and the `Walls` the echoes
come from.

## Seeing it in the Scene view

Choose **Acoustics** in the Scene view's colliders menu (the one that reads **Colliders: Selected**). Every collider is
outlined in a color for how much sound gets through it, from light blue (lets it through) to deep red (blocks it);
colliders that do not block sound are faint. While playing with Acoustics on, the rays of the latest update are drawn
from the listener to each traced source: green is clear, yellow muffled, red blocked. The way round a corner, when
there is one, is a cyan line from the listener through each corner to the source. With Room Sound on, a violet square
marks the nearest surface in each direction, where the early echoes come from.

## Cost

On the main thread, Acoustics costs a few hundredths of a millisecond a frame (copying what moved and choosing the
sources). The rays run on their own thread: about one microsecond each, so Medium (512 rays, 15 times a second) uses
about half a percent of one core. Looking for the ways round corners costs about as much again in a building full of
rooms, and its answers are reused while the listener and the source stay within their half-meter cells. Room sound
adds 128 rays with their bounces at Medium, about a tenth of a millisecond. On the audio thread, the filters and
reverb sends add a little per voice, and the reverb itself costs a few hundredths of a millisecond per block, however
many sounds play. It goes idle when there is no room around the listener.

The profiler shows the main thread's part as `Audio.Acoustics`, and the counters `Audio.AcousticsTrace` (how long the
latest update took on its thread, in milliseconds), `Audio.AcousticRays`, `Audio.AcousticPaths` (sources heard
around a corner), `Audio.RoomRays` (room rays cast, bounces included), `Audio.RoomDecay` (how long the room rings, mid
band, in seconds) and `Audio.ReverbBlock` (the reverb's time per mix block). The `acoustics` test scene
(`--profile-scene acoustics --profile-play`) has rooms with walls of different materials, sliding doors and 64 sources.

## Example

### A door that muffles the room behind it

Doors need nothing special: a door with a Box Collider and a Wood acoustic material muffles the room behind it while it
is shut, and lets the sound out as it opens, because Acoustics follows colliders as they move.

```csharp
using System.Numerics;
using Mantra.Engine;

// Swings a door open and shut when the Use action is pressed. Put it on the door's hinge, with the door (a Box
// Collider, Acoustic Material "Builtin:Wood") as a child.
public class SwingingDoor : Component
{
    public float OpenAngle { get; set; } = 100f;
    public float Speed { get; set; } = 180f;

    private bool _open;
    private float _angle;

    protected override void Update()
    {
        if (Input.Action("Use").WasPressedThisFrame)
            _open = !_open;

        float target = _open ? OpenAngle : 0f;
        _angle = MoveTowards(_angle, target, Speed * Time.DeltaTime);
        Transform.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, _angle * MathF.PI / 180f);
    }

    private static float MoveTowards(float value, float target, float step) =>
        MathF.Abs(target - value) <= step ? target : value + MathF.Sign(target - value) * step;
}
```

### Hearing how blocked a sound is

```csharp
using Mantra.Engine;

// Shows a "muffled" hint while the radio is behind something. Occlusion.Y is the mid band (voices).
public class RadioHint : Component
{
    public Text? Hint { get; set; }

    protected override void Update()
    {
        if (GameObject.GetComponent<AudioSource>() is { } radio && Hint is not null)
            Hint.Value = radio.Occlusion.Y < 0.2f ? "(muffled)" : "";
    }
}
```

### Showing how a room sounds

```csharp
using Mantra.Engine;

// A debug readout of the listener's room: how long it rings and how enclosed it is.
public class RoomReadout : Component
{
    public Text? Label { get; set; }

    protected override void Update()
    {
        if (Label is null)
            return;

        AcousticRoom room = Scene.World.AcousticRoom;
        Label.Value = room.Any
            ? $"Rings {room.Decay.Y:F1} s, {room.Enclosed * 100f:F0}% enclosed, {room.MeanFreePath:F1} m between bounces"
            : "Open air (or Room Sound is off)";
    }
}
```
