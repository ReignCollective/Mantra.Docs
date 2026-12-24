# Foot Placement

**Foot Placement** puts a character's feet on the ground that is really there. Clips are made for a flat floor, so on a
slope or on stairs one foot sinks in and the other floats. With this component each foot stands on what is under it, at
its angle, and the hips go down as far as the lowest foot needs. A foot that the animation lifts is still lifted.

It works for people, birds and four-legged animals, on anything with a collider, terrain included. On a flat floor the
animation is left exactly as it is.

## Setting it up

1. Select the character's object, the one with the [Animator](animator.md), and pick **Add Component > Animation > Foot
   Placement**. One does all its legs.
2. Press Play. The ground is only found while the game plays, as that is when colliders are there to be hit.

The Animator's object has to be where the character stands, at the soles of its feet. That is how imported characters
are, and how a character sits under a [Character Controller](character-controller.md) or a capsule.

While the character is selected, the Scene view shows a line at each foot from the highest to the deepest ground it can
stand on. While playing, a square marks the ground: green under a standing foot, yellow under a lifted one, and red where
there is none within reach.

## Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Selection` | `FootSelection` | `FromAvatar` | Which feet it moves: those of the [avatar](retargeting.md), or a `Custom` list. |
| `Feet` | `List<Transform?>` | empty | The foot bones, when `Selection` is `Custom`. The two bones above each foot are its leg. |
| `Hips` | `Transform?` | none | What is lowered, when `Selection` is `Custom`. With none, the bone above the first leg. |
| `GroundLayers` | `LayerMask` | default | The [layers](../scripting/physics.md#layers) feet stand on. The character's own colliders never count. |
| `HighestStep` | `float` | `0.4` | How far above the character's own height a foot may stand, in meters. |
| `DeepestStep` | `float` | `0.4` | How far below it a foot reaches down, taking the hips along. Over a deeper edge the foot stays level. |
| `TiltLimit` | `float` | `40` | How far a foot tilts to the ground at most, in degrees. |
| `HipsSpeed` | `float` | `3` | How fast the hips go up and down at most, in meters a second. Slower is softer on stairs, but the feet may not keep up. |
| `FootHeight` | `float` | `0` | Lifts the feet off the ground, in meters: for thicker soles, or feet that sink in. |
| `LockFeet` | `bool` | `false` | Keeps a standing foot where it came down. See [Lock Feet](#lock-feet). |
| `LockDistance` | `float` | `0.2` | With `LockFeet`: how far behind a foot may be left before it takes a step, in meters. |
| `MaxDistance` | `float` | `40` | Beyond this distance from every camera it fades out, as nobody can tell. 0 always works. |
| `Weight` | `float` | `1` | How much of it shows. 0 gives the legs back to the animation. |
| `WeightParameter` | `string` | none | A Float or Bool parameter of the [Animator graph](animator-graphs.md) that `Weight` is multiplied by. |
| `RunOnServers` | `bool` | `false` | Whether it also runs on a dedicated server. Turn it on when something there depends on where the feet are. |
| `Problem` | `string?` | | Why it can't work (no avatar, a missing bone), or null. Properties shows it too. Read only. |

## Lock Feet

When a character stops, turns on the spot or blends between clips, its feet often slide. With **Lock Feet** on, a foot
that the animation has on the ground stays exactly where it came down until the animation lifts it. When the body moves
on without it, by more than **Lock Distance** or a good part of a turn, the foot takes a small step to catch up, one foot
at a time.

A foot that stands on something with a [Rigidbody](rigidbody.md), such as a lift, moves with it.

Walking characters should move at the speed their clip was made for (or use
[root motion](root-motion-and-events.md#root-motion)): otherwise the locked feet are left behind and take extra steps.

## Jumping, falling, swimming

With a [Character Controller](character-controller.md) on the character or above it, Foot Placement fades out while it is
in the air and back in where it lands. Without one, set `Weight` to 0 yourself, or name a parameter of the Animator graph
in **Weight Parameter**. This does it for a Rigidbody character:

```csharp
using System.Numerics;
using Mantra.Engine;

// Lets go of the ground while the character is in the air. Beside its Animator and Foot Placement.
public class FeetInTheAir : Component
{
    public float FadeSeconds { get; set; } = 0.15f;

    private FootPlacement? _feet;

    protected override void Start() => _feet = GameObject.GetComponent<FootPlacement>();

    protected override void Update()
    {
        if (_feet is null)
            return;
        bool onGround = Scene.Physics.Raycast(Transform.Position + Vector3.UnitY * 0.3f, -Vector3.UnitY, 0.6f, ignore: GameObject);
        float step = Time.DeltaTime / FadeSeconds;
        _feet.Weight = Math.Clamp(_feet.Weight + (onGround ? step : -step), 0f, 1f);
    }
}
```

## Stairs

Stairs work with their real steps as colliders, and with a plain ramp as their collider the feet follow the ramp. With
real steps, set **Highest Step** and **Deepest Step** to about two steps, as one foot is often two steps above the other.

## Four legs

An avatar with the roles of a four-legged animal gets all four legs. The body then also leans with the ground: its front
goes up on the way up a hill.

For anything else, set **Selection** to **Custom** and add each foot bone to the list. An Animator is needed even when no
clip plays.

## Without physics

Where there are no colliders, such as on a character screen, a script can give the feet a flat or sloping ground with
`GroundPlane`: `feet.GroundPlane = new Plane(Vector3.UnitY, 0f)` is a level floor at height 0. Set it to null to go back
to colliders.

## With other IK

Foot Placement always comes before [Limb IK](limb-ik.md), wherever it is in Properties, because lowering the hips moves
the whole body. Hands stay on their targets on any slope. When a leg has a Limb IK too, for a foot on a pedal, the Limb IK
has the last word.

The Animator's **Solve IK** setting decides [when it runs](limb-ik.md#when-it-runs), the same as for Limb IK.

## From scripts

| Method | Description |
| --- | --- |
| `GetGround(list)` | Fills a list with the ground under each foot: `Foot`, `HasGround`, `Point`, `Normal`, `IsDown` (standing, not lifted) and `Collider`. |
| `IsLocked(foot)` | Whether `LockFeet` holds a foot in place now. |

This finds out what a character steps on, for footstep sounds or footprints:

```csharp
using Mantra.Engine;

// Says what each foot comes down on. Beside a Foot Placement.
public class Footsteps : Component
{
    private readonly List<FootGround> _ground = new();
    private readonly HashSet<Transform> _down = new();
    private FootPlacement? _feet;

    protected override void Start() => _feet = GameObject.GetComponent<FootPlacement>();

    protected override void LateUpdate()
    {
        _feet?.GetGround(_ground);
        foreach (FootGround foot in _ground)
        {
            if (!foot.IsDown)
                _down.Remove(foot.Foot);
            else if (_down.Add(foot.Foot))
                Debug.Log($"{foot.Foot.GameObject.Name} stepped on {foot.Collider?.GameObject.Name}");
        }
    }
}
```

## Speed

It costs two rays for each foot in every frame, and nothing for characters further away than **Max Distance**, off, or in
the air. For a crowd, lower that distance first.
