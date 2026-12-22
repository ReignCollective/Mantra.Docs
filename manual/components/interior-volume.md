# Interior Volume

Makes the inside of a building as dark as it should be, without baking anything. It is made for buildings that a script
builds while the game runs, and works just as well on ones you place by hand.

The scene's [environment light](light.md) reaches every surface alike: a windowless hall gets as much of it as an open
field, so rooms look washed out. Under an Interior Volume, a surface only gets the daylight that can really reach it:
bright by the windows and in open doorways, dim across the room, dark in the hall behind it.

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

It only ever takes light away, so a dark scene stays exactly dark. A room can get completely black: that is what lamps and
flashlights are for. If your game needs to stay readable in there, lower **Darkness** a little, or let the camera adapt
with **Auto** [exposure](camera.md).

## What blocks the light

Every [Mesh Renderer](mesh-renderer.md) on the object and below it, except:

- see-through materials, and renderers with **Cast Shadows** off: so glass lets the light in;
- cloth, which blocks only a part: a curtain lets in its material's **Translucency** (see
  [Light through cloth and leaves](materials.md#light-through-cloth-and-leaves)). At 0 it blocks the light like a wall;
- objects with a **Dynamic** [Rigidbody](rigidbody.md), and Skinned Mesh Renderers: loose things and characters;
- the lower levels of an LOD Group;
- anything below another object with an Interior Volume of its own: that one looks after it.

Things outside the building, such as a hill or the house next door, are not counted.

**Doors** work: when a door (or anything else in the building) has moved and come to rest, the light is worked out again
and eases over to the new one, so opening the front door lets daylight into the hall. Kinematic bodies count, dynamic
ones don't, so make doors kinematic.

## What it costs

- **Working out the light** happens on the loading threads while the game goes on: from a tenth of a second to a few
  seconds per building, depending on its size and the processor. Buildings near the camera go first.
- **Copies share it.** Buildings with the same meshes in the same places use one result, wherever they stand and whichever
  way they face. Time of day and weather don't matter to it either.
- **It is kept** in the project's `Library/InteriorLight` folder (in a built game, `InteriorLight` in its
  `Application.UserDataFolder`), so the next run with the same buildings only reads it. The folder is limited to 256 MB
  and is always safe to delete.
- **Drawing** costs a little on the pixels inside a volume's box, and nothing elsewhere.

A view uses the 128 volumes nearest its camera, up to 200 meters away. A dedicated server never works any of it out.

## Good to know

- Light that comes in is only dimmed ambient light. A patch of sun on the floor doesn't light up the room around it. For
  that, bake a [Probe Volume](probes.md), if the building isn't made at run time.
- Give walls some thickness, or at least no gaps: a slit lets in as much light as it would in life.
- Two walls closer together than **Detail** (a chimney shaft, a narrow cupboard) may share one light. Lower **Detail** if
  that shows.
- Fog and water surfaces inside a building are not dimmed.
