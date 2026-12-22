# Probe Volume and Reflection Probe

Baked lighting: light that bounces around the scene, worked out ahead of time instead of every frame. Lights in
Mantra light surfaces directly; these two components add the light that bounces off walls and floors (global
illumination), and reflections that line up with a room.

Both are **baked**: nothing changes until you press **Bake** in the Scene Lighting panel, which writes the results to
files in `Assets`. The bake is a record of the scene's lights, emissive surfaces and sky at that moment: bake again
after changing them, and only the probes your changes could reach are baked again
([below](#baking-only-what-changed)). Lights that move or change while playing do not update baked light.

A view with no light at all (no lights, no emissive surfaces, no environment light) ignores baked data, so a dark
scene stays exactly dark.

The sky is a backdrop in a bake, not a light, unless you switch on [Sky Light](#sky-light-daylight-from-the-sky):
then daylight comes in through windows and open roofs. For buildings made while the game runs, which can't be baked, use
an [Interior Volume](interior-volume.md).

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

### Several volumes

Give each room or space its own volume, sized to it: each then gets the spacing it needs, and no probe sits between
two rooms. Where volumes overlap or touch, their light blends over the outer half cell of each.

A volume counts on a surface only as much as its probes can see that surface. Where two volumes overlap, one whose
probes are all behind a wall (or inside it) gives way to the one whose probes can see. Past its own box, a volume
fades out where its probes cannot see, so a bright room's light stays out of a dark room on the other side of a
thin wall, even when the bright room's grid is coarse.

### Probes inside walls and floors

A probe inside a static, solid object is left out by the bake: it shows as a black ball and lights nothing, and the
probes around it fill in. That includes objects left open where nobody looks, such as a floor block with no
underside, or a wall block with no end faces where it meets another wall: a probe that sees only the backs of an
object's faces, and openings on one side of it, counts as inside it. A shell open on opposite sides (a building's
outer walls with no roof and no floor) is not solid: a probe inside it is baked as usual. A room made as one mesh, with its walls facing in, is not
solid: a probe in it sees the fronts of the walls and is baked as usual.

Probe files baked by older versions of Mantra still load. Bake again to get the finer record of how far each probe
can see, which keeps the light smooth along walls near a probe.

A scene can hold any number of volumes. A view uses up to 64 at a time, which covers a whole level in most games.
Past that, it uses the 64 nearest its camera (a volume the camera is inside counts as nearest of all), and the choice
follows the camera as it walks. A volume left out has no baked light, so if one far away but still in sight lights
up suddenly as you walk toward it, the scene has more than 64: merge small neighbouring volumes into one.

Each pixel blends only the volumes that can light it (the ones whose box, plus half a probe spacing, reaches it), so
volumes in other rooms cost that pixel nothing. Where more than 8 volumes overlap the same small part of the view,
the pixels there go through every volume in the view instead: the light is the same, only slower, so avoid stacking
many volumes in one place.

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

A view uses up to 32 reflection probes at a time; past that, the 32 nearest its camera.

## Setting one up

1. Right click in the Hierarchy > **Create Lighting** > **Light Probe Volume** (and a **Reflection Probe**), and size its box to
   cover the room or area.
2. Tick **Static** on the room's walls, floor and furniture: the bake only sees static objects. Put the lights where
   they will be.
3. For daylight through windows or a glass roof, tick **Sky Light** in the Scene Lighting panel
   ([below](#sky-light-daylight-from-the-sky)).
4. Press **Bake** in the Scene Lighting panel. The status bar shows the bake's progress.
5. Commit the scene's baked folder (`Assets/Baked/<scene name>`) along with the scene, `Lighting.bakecache` included,
   so the next bake, yours or a teammate's, only redoes what changed.

### While it bakes

The editor keeps working during a bake: you can look around, select and edit objects, and even press Play.

- The bake works on a **copy of the scene made when you pressed Bake**. Changes you make while it runs are not part
  of this bake: bake again to include them.
- The bake's button reads **Cancel** while it runs. Cancelling keeps the scene's baked files as they were.
- New baked files replace the old ones only when the bake finishes, so the scene shows its old baked light until
  then. The probes then point at the new files, so the scene has unsaved changes: save it to keep them.
- Opening another scene cancels the bake.
- The editor runs slower while it bakes: the bake takes a share of each frame, at least half when the editor is
  slow. Bake time is mostly the GPU drawing each probe's views, so a faster GPU bakes faster. The work of turning
  those views into light runs on the other CPU cores.

### Baking only what changed

**Bake** redoes only the probes and reflection probes that a change since the last bake could reach. Move a lamp in
one room and the bake redoes that room's probes, plus the ones in the next room that can see through the doorway
into it; the rest of the level keeps its baked light as it was. **Rebake All**, under **Bake**, bakes everything
again, whatever changed.

Below **Exact Changes** the panel says what the next bake will do, and keeps it up to date as you edit: how many
probes and reflection probes need baking, that the baked light is up to date, or that everything needs baking and
why. To see
where they are, pick **Probes: Needs Baking** in the Scene view's [Probes menu](#seeing-probes-in-the-scene-view):
each probe to bake is a magenta dot.

How it works: each bake keeps a record of what the scene held (every static object, light, probe volume and
reflection probe, and the files they use) and of what each probe could see from where it stands. The next bake
compares the scene with that record. A changed object or light counts for the probes that could see it, or see a
surface it lights or shades; nothing else is baked again. Light that bounces on is followed bounce by bounce: where
the probes it changed light other surfaces, the probes that see those surfaces are baked again too, until the change
fades out.

What counts as a change:

| Change | What is baked again |
| --- | --- |
| A static object added, removed, moved, or given another mesh or material | The probes that could see it, before or after, and the ones in its shadow. |
| A point or spot light changed, added or removed | The probes that could see a surface within its range (for a spot, within its cone). |
| A material, texture or mesh file edited | The probes that could see any static object using it: one material used all over the level means most of it. |
| A probe volume moved, resized or given another `Spacing`, `Bounces` or `Intensity` | That volume, and the probes that saw its light. |
| A reflection probe moved | That reflection probe. |
| A directional light (the sun), the sky, **Sky Light**, the Scene Lighting panel's settings, or the **Soft Shadows** quality | Everything. |
| No record yet (the first bake), a damaged one, or one from another version of Mantra | Everything. |

Objects that aren't **Static**, a reflection probe's `Size`, `BlendDistance` and `Intensity`,
and anything that only shows while playing need no bake, so they never count.

A light's reach counts as a box around its range (or its cone), walls and all: a probe in the next room that can see
a wall within that box is baked again too. A range no bigger than the room needs keeps edits to its light cheap.

The record is `Lighting.bakecache` in the scene's baked folder: about half a kilobyte per probe, much smaller than the
`.probes` files beside it.
Commit it with them. Without it, the next bake bakes everything once and writes a new one. A bake only rewrites the
baked files whose contents changed, so the others stay untouched in source control.

A bounce lets a change go on only where it is big enough to see: more than a thousandth of the probe's light. That
keeps a small edit from spreading faintly through a whole level, and the result stays within a fraction of a percent
of a full bake. Tick **Exact Changes** in the panel to let every change go on, however small: the bake then redoes
a little more, and gives exactly what **Rebake All** would.

### Baking from the command line

The editor's program can bake a scene without opening a window, for example on a build server or overnight:

```text
Mantra.Editor --bake ~/Documents/Mantra/MyGame/Assets/Scenes/Office.scene
```

| Option | What it does |
| --- | --- |
| `--everything` | Bake everything again, like **Rebake All**. |
| `--exact` | Let every change spread, like **Exact Changes**. |

It bakes what changed, into the same folder as the editor, and prints its progress and what it did. If the scene's
probes now point at new files, it saves the scene. It exits with `0` when the bake finished, `1` when it failed, and
`2` when it couldn't start, for example when the file isn't a scene in a project.

## Seeing probes in the Scene view

The Scene view outlines every probe volume and reflection probe in the scene, so you can see what each one covers
while you place and size it. The **Probes** menu in its toolbar picks which:

| Choice | Shows |
| --- | --- |
| **Probes: All** (the default) | Every probe volume and reflection probe. The selected ones are brighter. |
| **Probes: Selected** | Only the selected ones. |
| **Probes: None** | None, selected or not. |
| **Probes: Needs Baking** | Every probe volume and reflection probe, and a magenta dot on each probe and reflection probe the next **Bake** would redo ([above](#baking-only-what-changed)). |

What you see:

- A **probe volume** is a yellow box. Select it and its probes show too: once baked, each is a small ball shaded by
  the light it holds, as a white ball standing there would be lit (brighter on the side the light comes from, tinted
  by the walls it bounces off). Before the first bake they are gray dots. A black ball is a probe that gets no light,
  most often one buried in a wall or under the floor.
- A **reflection probe** is an orange box (the same orange as probes in the
  [Reflections draw mode](../editor/draw-modes.md#seeing-where-reflections-come-from)). The fainter box inside it is
  where its reflection is at full strength: between the two it fades in over `BlendDistance`. The small ring at its
  center is the point the reflection is captured from.

The balls follow the Scene view's exposure (its camera's **Exposure**), so they look as bright as the baked light
would on a white wall. With automatic exposure the volume's average probe is shown at about middle gray instead.
A volume with a very fine grid shows every other probe (or fewer) so the view stays quick, and the outlines are
drawn on top of the scene, through walls.

To see which surfaces actually take their reflections from a probe, use the Scene view's
[Reflections](../editor/draw-modes.md#seeing-where-reflections-come-from) draw mode: probes are orange there too.

## Sky Light: daylight from the sky

A room with windows is lit by the sky outside as much as by its lamps. **Sky Light** makes the bake count the
scene's sky as light: every probe records the sky it can really see, through windows, glass roofs, doorways and open
sides, and the light that bounces on from there. A probe that sees no sky gets none, so a sealed room stays as dark as
its lamps leave it, and an atrium under an open roof fills with daylight.

Turn it on in the **Scene Lighting** panel, under **Global Illumination**, then press **Bake**:

| Setting | Property | Default | What it does |
| --- | --- | --- | --- |
| Sky Light | `BakeSkyLight` | off | The bake counts the sky as light. It needs a sky image in the panel's **Sky** section. |
| Intensity (under Sky Light) | `BakeSkyLightIntensity` | `1` | Multiplies the sky in the bake, on top of the sky's own Intensity. 1 is the sky as the camera sees it. Never negative. |

Both are part of the scene's lighting (`scene.Settings.Lighting` in a script) and are saved in its `.scene` file.
They are read when the scene is baked: changing them does nothing until the next bake, and the panel says when the
baked files and the switch disagree.

Good to know:

- It works with any **Ambient** setting, None included, and whatever the camera's **Background** is. The sky's
  **Rotation** turns the baked sky too.
- **Ambient: Sky** on its own lights every surface as if nothing were above it, indoors too. Where a volume baked
  with Sky Light covers a surface, that plain ambient steps aside and the baked sky takes its place: in the open the
  brightness stays about the same, and indoors only the sky that really gets in counts. Nothing is counted twice.
  Ambient **Color** and **Gradient** are not the sky, and are added as before.
- Size the volume so the room's walls, floor and ceiling are inside its box (let it reach a little into them). A
  volume fades out over the half cell around its box, and the plain sky ambient fades back in with it. Probes that
  end up inside a wall are left out by the bake.
- Sky Light is a source of light like the others, so the panel's darkness check lists it (**Bake: Sky Light**), and
  **Make Dark** switches it off. Light already baked from the sky stays in the baked files until the next bake.
- Static see-through surfaces (glass, curtains, lamp shades) are part of the bake, see
  [below](#see-through-surfaces-in-a-bake): a tinted pane tints the daylight that comes through it.
- Reflection Probes are not changed by it: they show the sky when the scene's **Reflections** are set to Sky.

## See-through surfaces in a bake

A bake sees static see-through surfaces (materials with **Alpha Mode: Transparent**) the way the camera does, so
they shape the light that passes through them:

- **Blend: Normal** covers what is behind it by its alpha. Smoked glass at alpha 0.5 lets half of the sky through.
- **Blend: Multiply** darkens what is behind it by its color: yellow glass or a sheer yellow curtain turns the
  daylight behind it yellow.
- **Blend: Additive** adds its own light and holds nothing back.
- A see-through surface's **emissive** glow is light in the bake, like any emissive surface: a glowing lamp shade
  or a backlit sign lights the room around it.

Tick **Static** on the glass, curtains and shades that should count. Probes inside a see-through object (a glass
case, a dome) are baked like any other: only solid objects leave the probes inside them out. Particles and water
are never part of a bake.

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
