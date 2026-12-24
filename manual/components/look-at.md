# Look At

**Look At** turns a character's head and eyes to something while the animation plays: people who watch the player, a
guard who follows a noise, someone who looks at whoever is talking. It can turn the whole upper body too, to lean into a
look or to aim a weapon, and the parts of a turret or a camera.

It works on any character that has an [Animator](animator.md) with an [avatar](retargeting.md), whatever its bones are
called and whichever way it faces, animals included.

## Setting it up

1. Select the character's object, the one with the Animator, and pick **Add Component > Animation > Look At**.
2. Set **Target** to what it should look at, or click **Create Target** for an empty object straight ahead that you can
   move. For another person, pick their head bone, because a character's own object is at its feet.
3. Press Play.

While the character or the target is selected, the Scene view shows a line to the target and, as a window ahead of the
face, how far it turns.

Without a target, and with one that is behind it, the character goes back to its animation by itself.

## Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Bones` | `LookAtBones` | `Head` | What turns: `Head` (the neck and head), `UpperBody` (the spine and chest too), or `Custom` for [bones you pick](#turrets-cameras-and-characters-without-an-avatar). |
| `BodyShare` | `float` | `0.5` | With `UpperBody`: how much of the turn the spine and chest do, from 0 to 1. The neck and head do the rest. |
| `CustomBones` | `List<Transform?>` | empty | With `Custom`: the bones that turn, from the body to the head. |
| `Shares` | `List<float>` | empty | With `Custom`: how much each of those turns compared to the others. One without a number counts 1. |
| `Pointer` | `Transform?` | none | What has to point at the target with its blue arrow, such as [a gun's muzzle](#aiming-a-weapon). Empty: the face. |
| `Target` | `Transform?` | none | What to look at. |
| `SideLimit` | `float` | `75` | How far it turns to either side of where the body faces, in degrees. 180 turns all the way around. |
| `UpLimit`, `DownLimit` | `float` | `45` | How far it looks up and down, in degrees. |
| `EyeLimit` | `float` | `20` | How far the eyes turn in the head, in degrees, when the avatar has eyes. 0 leaves them alone. |
| `Speed` | `float` | `270` | How fast it turns at most, in degrees a second. 0 turns at once. |
| `Weight` | `float` | `1` | How much of it shows. 0 gives the head back to the animation. |
| `WeightParameter` | `string` | none | A Float or Bool parameter of the [Animator graph](animator-graphs.md) that `Weight` is multiplied by. |
| `RunOnServers` | `bool` | `false` | Whether it also runs on a dedicated server. Turn it on when something there depends on where it looks. |
| `Problem` | `string?` | | Why it can't work (no avatar, a missing bone), or null. Properties shows it too. Read only. |
| `IsOnTarget` | `bool` | | Whether it points at its target now, to within a degree. False while it still turns or can't turn that far. Read only. |

## How it turns

Each bone does a part of the turn, so the neck bends with the head. The head stays level. The eyes get to the target
first and the head follows.

When the target is a bit further to the side than the limit, the head stays at the limit. When it goes on toward the
back, the head lets go of it gently and returns to the animation. So nobody's head flips around when you walk past
behind them.

**Speed** is for turning to something new. A target that moves along smoothly is followed without falling behind.

## From scripts

| Method | Description |
| --- | --- |
| `LookAtPosition(position)` | Looks at a place in the world. |
| `LookInDirection(direction)` | Looks in a direction, such as the camera's. |
| `StopLooking()` | Goes back to the animation. |
| `LookAtTarget()` | Goes back to looking at `Target`. |
| `TryGetView(out position, out rotation)` | Where it looks from, and which way is straight ahead (Z) for its limits. |

The last one called counts, until you call another or set `Target`. This makes a character look at the player who comes
close:

```csharp
using System.Numerics;
using Mantra.Engine;

// Watches the player while they are near. Beside a Look At.
public class Greeter : Component
{
    public Transform? PlayerHead { get; set; }
    public float Distance { get; set; } = 5f;

    private LookAt? _look;

    protected override void Start() => _look = GameObject.GetComponent<LookAt>();

    protected override void Update()
    {
        if (_look is null || PlayerHead is null)
            return;
        bool near = Vector3.Distance(PlayerHead.Position, Transform.Position) < Distance;
        _look.Target = near ? PlayerHead : null;
    }
}
```

`IK.SolveLookAt` turns once, right away, without a component. Call it in `LateUpdate`, after the clips:

| Method | Description |
| --- | --- |
| `IK.SolveLookAt(animator, target, bones, weight, limit)` | Turns a character's head to a place in the world. Only the first two are needed. `limit` is how far it turns, in degrees. False when its avatar has no head. |
| `IK.SolveLookAt(bone, target, forward, weight)` | Turns one bone or object. `forward` is which way it points in its own space; without it, its blue arrow. |

## Aiming a weapon

1. On the character, add a Look At with **Bones** set to **Upper Body**.
2. Set **Pointer** to an empty object at the gun's muzzle, with its blue arrow along the barrel. The gun is in the
   character's hand, or somewhere else under its chest.
3. Set **Target**, or call `LookInDirection` with the camera's forward.

The spine turns until the muzzle points at the target, whatever the clip does. Only the bones that the pointer hangs on
turn: with a gun in the hand that is the spine and chest, and the head can have a Look At of its own. The other hand
follows with a [Limb IK](limb-ik.md) whose target is on the gun. Put that one below the Look At in Properties, because
they run from top to bottom.

Check `IsOnTarget` before a shot that has to hit.

## Turrets, cameras and characters without an avatar

Set **Bones** to **Custom** and list the parts that turn, each somewhere under the one before: a turret's mount, then its
barrel. The last one's blue arrow points at the target, or the **Pointer**'s. The limits are measured from where that
points in the scene as you made it, so place the parts pointing straight ahead. For a turret that turns all the way
around, set **Side Limit** to 180.

There has to be an Animator on the object or above it, even when it plays no clip.

## With other IK

[Foot Placement](foot-placement.md) always comes first. Look At, [Limb IK](limb-ik.md) and [Chain IK](chain-ik.md) run in the
order they have in Properties. The Animator's **Solve IK** setting decides [when they run](limb-ik.md#when-it-runs), the same as for Limb IK.

To try it on a character without making a scene, use the
[Animator Preview](animator-graphs.md#trying-hands-feet-and-looking).
