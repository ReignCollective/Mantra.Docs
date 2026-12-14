# Particle System

A **Particle System** emits particles: small pictures that always face the camera, and that are born, move, change size
and color, and die. Fire, smoke, sparks, dust, rain, steam and magic are all particle systems with different
settings, and an effect like a campfire is usually a few of them on child objects (flames, smoke, sparks).

Add one with **Add Component > Effects > Particle System**. A new system is a small fountain of soft white dots going
up the object's +Y. Select it and it plays in the Scene view, so every change shows right away; select its parent to
preview all the systems under it together. While not selected, and in scene files, a system has no particles: only
its settings are saved. When the game plays, a system with **Play On Start** starts by itself.

## Settings

### Main

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `PlayOnStart` | `bool` | `true` | Starts playing by itself when the game starts (or when the object is enabled while playing). |
| `Looping` | `bool` | `true` | Starts a new cycle after `Duration`. Off: it emits for one cycle, then stops. |
| `Duration` | `float` | `5` | The length of one cycle, in seconds. Bursts repeat every cycle. |
| `MaxParticles` | `int` | `1000` | The most particles alive at once (up to 100,000). While it is full, no new ones are emitted. |
| `SimulationSpace` | `ParticleSpace` | `World` | `World`: particles stay where they were emitted, so a moving emitter leaves a trail. `Local`: every particle moves, turns and scales with the emitter. |

### How particles start

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Lifetime` | `float` | `2` | How long a particle lives, in seconds. |
| `LifetimeVariation` | `float` | `0` | 0 to 1: how much each particle's lifetime varies (1: anywhere from 0 to `Lifetime`). |
| `Speed` | `float` | `2` | How fast particles start moving, in meters per second. |
| `SpeedVariation` | `float` | `0` | 0 to 1, as above. |
| `Size` | `float` | `0.25` | How wide a particle starts, in meters. |
| `SizeVariation` | `float` | `0` | 0 to 1, as above. |
| `RandomRotation` | `bool` | `true` | Each particle starts turned to a random angle, so they do not all look alike. |
| `RotationSpeed` | `float` | `0` | How fast particles spin, in degrees per second; each turns one way or the other at random. |
| `Color` | `Vector4` | white | The start color (linear RGB) and opacity (alpha), multiplied with the texture. |

### Over a particle's life

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `EndColor` | `Vector4` | white, alpha 0 | The color and opacity at the end of its life: it blends from `Color` to this. The default fades particles out. |
| `FadeIn` | `float` | `0.1` | The share of its life (0 to 1) spent fading in, so new particles do not pop in. |
| `EndSize` | `float` | `1` | Its size at the end, times its start size: 1 stays the same, 3 spreads like smoke, 0 shrinks away like a flame. |
| `GravityScale` | `float` | `0` | How strongly the world's gravity (Project Settings > Physics) pulls particles: 1 like falling objects, negative rises. |
| `Drag` | `float` | `0` | How quickly particles slow down by themselves, per second (air resistance). |

### Emission

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Rate` | `float` | `10` | Particles emitted per second. |
| `BurstCount` | `int` | `0` | Particles emitted all at once at the start of every cycle (an explosion, a puff), as well as `Rate`. |
| `BurstInterval` | `float` | `0` | Seconds between bursts inside a cycle; 0: one burst per cycle. |

### Shape

Where particles start, and which way they go. The Scene view outlines the shape of a selected system.

| `Shape` | Particles start | and go |
| --- | --- | --- |
| `Point` | at the object's position | in every direction |
| `Sphere` | anywhere inside a sphere of `Radius` | outward |
| `Cone` (default) | anywhere on a disc of `Radius` | within `Angle` degrees of +Y (0: straight up, 180: every way) |
| `Box` | anywhere inside a box of `BoxSize` | along +Y |

Turn the object to point the effect: a cone turned on its side sprays sideways.

### Rendering

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Texture` | `string` (asset) | `""` | The particle's picture: a `.png` in the project, or a built-in one (below). Empty: the soft dot. |
| `Material` | `string` (asset) | `""` | A material (`.mat`) to draw with instead of `Texture`: its base color texture and color tint the particles, and its emission adds to Unlit ones. |
| `Blend` | `ParticleBlend` | `Alpha` | `Alpha` covers what is behind by the particle's alpha (smoke, dust). `Additive` adds its light to what is behind and never darkens it (fire, sparks, magic). |
| `Lighting` | `ParticleLighting` | `Unlit` | `Unlit`: the color is light the particle gives off. `Lit`: the particle is lit by the scene. |
| `Intensity` | `float` | `1` | Unlit only: how bright the color is, in nits, like a material's emission. 1 is close to white at the default exposure; raise it for fire in a bright scene. |
| `SoftParticles` | `float` | `0` | Meters: particles fade out where they come this close to a solid surface behind them, so smoke shows no hard line where it cuts into the ground or a wall. 0 is off. |
| `SortingLayer` | `string` | `""` | Under **Advanced**. The [sorting layer](sprite-renderer.md#sorting-layers) it is drawn in (`""` is Default): layers further up draw on top. |
| `SortPriority` | `int` | `0` | Under **Advanced**. Particle systems are sorted with see-through meshes, far to near; inside a sorting layer, a lower priority is drawn before (behind) a higher one. See [Draw order](transparency.md#draw-order). |
| `Prewarm` | `bool` | `false` | Under **Advanced**. A looping system starts as if it had already run for one cycle (a fire already burning). |
| `Seed` | `int` | `0` | Under **Advanced**. 0: different particles every time. Any other number: the same particles every play. |

The built-in textures, listed in the Texture slot after None. They are white with the shape in their alpha, so `Color`
tints them:

| Texture | Looks like | Good for |
| --- | --- | --- |
| `builtin:Soft Dot` | a round dot fading to its edge (the default) | glows, fire, magic, rain, snow |
| `builtin:Smoke` | a billowy puff with ragged edges | smoke, dust, steam, clouds |
| `builtin:Spark` | a bright core with four thin rays | sparks, stars, glints |
| `builtin:Ring` | a thin soft ring | shock waves, ripples, spells |

## Light, darkness and fog

Particles follow the engine's rule that nothing adds light by itself:

- **Unlit** particles are like an emissive material: their color is light they give off, in nits, so they glow in the
  dark and are seen at any exposure. A dark scene with only fire in it shows only the fire. Set `Intensity` to 0 and
  they give off nothing. They do not light anything around them: add a [Light](light.md) to the campfire for that.
- **Lit** particles are soft surfaces facing the camera, lit by the scene's lights, shadows, ambient and baked
  probes, from every side (smoke in front of a lamp glows at its edges). With no light they are black.

In [fog](../scripting/fog.md), Alpha particles are fogged like any surface. Additive particles fade out into the fog
instead, since they only add light.

## Order and sorting

Particles are drawn after solid objects, hidden behind them, and never hide anything themselves. Inside an Alpha
system, particles are drawn back to front for the camera, so they blend correctly. Whole systems are drawn back to
front by their position: two systems that overlap in depth (smoke rising through steam) may blend in the wrong order
where they cross.

## Methods and run-time values

| Member | What it does |
| --- | --- |
| `Play()` | Starts emitting from the start of a cycle. Particles still alive stay. |
| `Stop()` | Stops emitting. The particles already alive live out their lives. |
| `Clear()` | Removes every particle at once. |
| `Emit(int count)` | Emits that many particles now, whether or not the system is playing (a hit, a pickup). |
| `Emit(int count, Vector3 worldPosition)` | Emits from another place, with the system's own shape and direction. One system can make sparks wherever something happens. |
| `Emit(int count, Vector3 worldPosition, Vector4 color)` | The same, tinted: `color` (RGBA, 0 to 1) multiplies the system's `Color` to `EndColor` fade, so a white system takes the given color. `Emit(count, color)` tints without moving. |
| `Simulate(float seconds)` | Moves the system forward that much at once (the engine does this every frame while it plays). |
| `IsPlaying` | True from `Play` until the system has stopped and its last particle died. |
| `IsEmitting` | True while new particles are being emitted. |
| `ParticleCount` | How many particles are alive. |

A system runs after every script's `Update` (in its own `LateUpdate`), so it follows wherever scripts moved it this
frame.

## Examples

### One system, sparks of any color anywhere

```csharp
using System.Numerics;
using Mantra.Engine;

// One white spark system serves every tile: each break emits at the tile, in the tile's color.
public class TileBreaker : Component
{
    public ParticleSystem? Sparks { get; set; }

    public void Break(Transform tile, Vector4 tileColor)
    {
        Sparks?.Emit(24, tile.Position, tileColor);
        tile.GameObject.Destroy();
    }
}
```

Puffs of dust where something lands: a burst-only system with `PlayOnStart` off, fired from a script.

```csharp
using Mantra.Engine;

public class LandingDust : Component
{
    public ParticleSystem? Dust;
    public int Amount = 20;

    protected override void OnCollisionEnter(Collision collision)
    {
        if (Dust is not null && collision.RelativeVelocity.Length() > 2f)
        {
            Dust.Transform.Position = Transform.Position;
            Dust.Emit(Amount);
        }
    }
}
```

A torch that can be lit and put out:

```csharp
using Mantra.Engine;

public class Torch : Component
{
    public ParticleSystem? Flames;
    public Light? Glow;

    public void SetLit(bool lit)
    {
        if (Flames is null)
            return;

        if (lit)
            Flames.Play();
        else
            Flames.Stop();   // the flames that are already burning die down by themselves

        if (Glow is not null)
            Glow.Enabled = lit;
    }
}
```

Making a system from code:

```csharp
using System.Numerics;
using Mantra.Engine;

public class SparkFountain : Component
{
    protected override void Start()
    {
        ParticleSystem sparks = GameObject.AddComponent<ParticleSystem>();
        sparks.Shape = ParticleShape.Cone;
        sparks.Angle = 20f;
        sparks.Rate = 80f;
        sparks.Speed = 5f;
        sparks.SpeedVariation = 0.5f;
        sparks.Lifetime = 1.2f;
        sparks.Size = 0.1f;
        sparks.GravityScale = 1f;
        sparks.Color = new Vector4(1f, 0.8f, 0.3f, 1f);
        sparks.EndColor = new Vector4(1f, 0.2f, 0f, 0f);
        sparks.Texture = BuiltinParticleTextures.Spark;
        sparks.Blend = ParticleBlend.Additive;
        sparks.Intensity = 5f;
    }
}
```

## Cost

Particles are simulated on the CPU and drawn with one draw call per system, whatever the number of particles. Each
particle costs a little every frame to move and (for Alpha systems) to sort, and each covers pixels that are blended,
so many large overlapping particles cost the most on the GPU. Prefer fewer, larger smoke particles to many small ones,
keep `MaxParticles` near what the effect needs, and use `Additive` where it looks right: it needs no sorting.

The built-in `particles` scene (`--profile-scene particles --profile-play`) has 48 effects and about 5,000 particles,
with the settings `systems` and `rate` to scale it.

## Not yet

Particles do not yet collide with the world, cast shadows, fade softly where they cut into surfaces, play texture
sheet animations, leave trails, or follow curves and gradients over their life (only start to end).
