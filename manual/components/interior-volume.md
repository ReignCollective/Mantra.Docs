# Interior Volume

Makes the inside of a building as dark as it should be, without baking anything. It is made for buildings that a script
builds while the game runs, and works just as well on ones you place by hand.

The scene's [environment light](light.md) reaches every surface alike: a windowless hall gets as much of it as an open
field, so rooms look washed out. Under an Interior Volume, a surface only gets the daylight that can really reach it:
bright by the windows and in open doorways, dim across the room, dark in the hall behind it. And where the sun shines in,
the light that bounces off the sunny floor and walls brightens the room around it.

## Setting one up

1. Select the building's root object: the one with all its walls, floors and roof below it.
2. **Add Component** > **Lighting** > **Interior Volume**.

That is all. A moment later the rooms get dark, in the Scene view too. In a script, add it to the building's root when you
make it:

<!-- fragment -->
```csharp
GameObject house = Scene.CreateGameObject("House");
// ... walls, floors and a roof as children of house ...
house.AddComponent<InteriorVolume>();
```

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Darkness` | `float` | `1` | How much darker the inside gets, 0 to 1. 1: only the light that gets in through windows and doors. 0: no darker than outside. |
| `Bounce` | `float` | `0.5` | How much of that light bounces on off walls, floors and ceilings, 0 to 0.9. Higher for pale rooms (their far corners get brighter), lower for dark ones. |
| `SunBounce` | `float` | `1` | How much the sun shining in lights up the room around it, 0 to 2. 1: realistic. 0: only the bright patch where the sun falls. |
| `CurtainLight` | `float` | `4` | How bright rooms get behind drawn curtains and other cloth that lets light through, 1 to 10. 1: realistic, which is close to black on a camera set for daylight. Higher: enough to see by. Rooms with no window stay dark. |
| `Detail` | `float` | `0.5` | How far apart the points are where the light is worked out, in meters, 0.2 to 2. Smaller is finer but takes longer: half the distance is about ten times the work. Very big buildings use a larger one. |
| `IsReady` | `bool` | | True once the light is worked out for the building as it stands now. Read only. |

## What it dims

| Light | Inside |
| --- | --- |
| Ambient light (Sky, Color or Gradient) | Dimmed |
| The sky in reflections | Dimmed |
| The **Shade** of the sun and moon in [Toon shading](toon-shading.md) | Dimmed |
| The sun and moon themselves, lamps, emissive surfaces | As before: the sun shines in through windows by its own shadows |
| [Probe Volumes and Reflection Probes](probes.md) | As before: they were baked with the walls in place |

A dark scene stays exactly dark: the only light it adds is the sun's own, bounced. A room can get completely black: that is what lamps and
flashlights are for. If your game needs to stay readable in there, lower **Darkness** a little, or let the camera adapt
with **Auto** [exposure](camera.md).

## Sunlight that bounces

A patch of sun on the floor lights the room around it, more so with a higher **Bounce**, and less the further away.
Sunlight on a curtain that lets light through spreads into the room behind it too. A few things to know:

- It follows the scene's main sun: the first Directional [light](light.md) with shadows on.
- When the sun has moved by about two degrees, the light is worked out again and eases over. A sun that crosses the sky
  in a few minutes keeps a processor core or more busy in a town of many buildings: set **Sun Bounce** to 0 there, or move
  the sun in steps.
- Only the building itself shades it: a tree or a hill that keeps the sun off a window does not keep the bounced light out.
- Colors don't rub off: light off a red floor is the sun's color.
- Where a baked [Probe Volume](probes.md) covers a room, its light already holds the sun's bounces, and these are left out.

## Rooms with the curtains drawn

A curtain lets in the share of light its material's **Translucency** says (see
[Light through cloth and leaves](materials.md#light-through-cloth-and-leaves)). In life your eyes get used to what little
that is; a camera set for daylight shows a nearly black room. **Curtain Light** makes up for it: at its default of 4 you
can find your way around a room behind thick curtains, and it is still clearly darker than with them open. Raise it if
your rooms are too dark, and set it to 1 for the real amount.

It only counts for daylight that comes through cloth. The patch of sun behind a curtain follows the material alone, and a
room without a window, or with a solid blind over it, doesn't change at all.

## What blocks the light

Every [Mesh Renderer](mesh-renderer.md) on the object and below it, except:

- see-through materials, and renderers with **Cast Shadows** off: so glass lets the light in;
- cloth, which blocks only a part: a curtain lets in its material's **Translucency** (see
  [Light through cloth and leaves](materials.md#light-through-cloth-and-leaves)). At 0 it blocks the light like a wall;
- objects with a **Dynamic** [Rigidbody](rigidbody.md), and Skinned Mesh Renderers: loose things and characters;
- the lower levels of an LOD Group;
- anything below another object with an Interior Volume of its own: that one looks after it.

Things outside the building, such as a hill or the house next door, are not counted.

## Doors, curtains and blinds

The light follows what moves, while it moves: daylight comes into the hall as the front door swings open, and goes as it
shuts. In the two buildings nearest the camera (up to 25 meters away) that is a fraction of a second behind. Further off, the light
changes a moment after things have come to rest.

A building is ready for something to move when that object, or one above it inside the building:

- has a **Kinematic** [Rigidbody](rigidbody.md) (a **Dynamic** one isn't counted at all, so make doors kinematic),
- has a script on it, or
- has moved before.

Curtains and other cloth are always ready. Anything else is noticed too, but the first time it moves the light takes a few
seconds to catch up.

Try it in the `interiors` [test scene](../tools/test-scenes.md): **Debug** > **New Dark Interiors Test**, then **Play**.

## What it costs

- **Working out the light** happens on the loading threads while the game goes on: from a tenth of a second to a few
  seconds per building, depending on its size and the processor. Buildings near the camera go first.
- **Copies share it.** Buildings with the same meshes in the same places use one result, wherever they stand, as long as
  the sun reaches them from the same side. With no sun, or with **Sun Bounce** at 0, it doesn't matter which way they face
  either. Weather never matters.
- **It is kept** in the project's `Library/InteriorLight` folder (in a built game, `InteriorLight` in its
  `Application.UserDataFolder`), so the next run with the same buildings only reads it. The folder is limited to 256 MB
  and is always safe to delete.
- **Following doors** takes about 50 MB of memory for each of the two nearest buildings, and some work on the loading threads while
  something in them moves.
- **Drawing** costs a little on the pixels inside a volume's box, and nothing elsewhere.

A view uses the 128 volumes nearest its camera, up to 200 meters away. A dedicated server never works any of it out.

## Good to know

- Only the main sun bounces. Lamps, and light that bounces outside the building, need a baked [Probe Volume](probes.md).
- Give walls some thickness, or at least no gaps: a slit lets in as much light as it would in life.
- Two walls closer together than **Detail** (a chimney shaft, a narrow cupboard) may share one light. Lower **Detail** if
  that shows.
- Its rooms stay dry when the scene [gets wet](../scripting/wet-surfaces.md).
- Fog and water surfaces inside a building are not dimmed.
