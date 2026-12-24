# Chain IK

**Chain IK** bends any number of bones in a row so that their tip reaches a target while the animation plays: a tail that
curls around a branch, a tentacle that grabs, a long neck that bends down to eat, someone who leans over a table, the arm
of an excavator. Every bone bends a little, and none further than you allow.

For an arm or a leg, use [Limb IK](limb-ik.md), which knows elbows and knees. To turn a head or aim a weapon, use
[Look At](look-at.md).

## Setting it up

1. Select the character's object, the one with the Animator, and pick **Add Component > Animation > Chain IK**.
2. Set **Role** to the part of the [avatar](retargeting.md) that bends, such as `Spine`, `Neck` or `Tail`. For objects
   without an avatar, or for other bones, see [below](#bones-you-pick-yourself).
3. Click **Create Target** for an empty object at the chain's tip, or set **Target** to an object of your own.
4. Move the target to where the tip should be, and press Play.

While you edit, the Scene view shows the chain in green as it will reach for the target, and around each bone how far it
may bend.

Add one Chain IK for each chain.

## Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Selection` | `ChainSelection` | `FromAvatar` | Which bones bend: `FromAvatar` (those of one role) or `Custom` ([bones you pick](#bones-you-pick-yourself)). |
| `Role` | `string` | `Spine` | With `FromAvatar`: the role's name. When the avatar has no bones for it, Properties lists the roles it does have. |
| `First`, `Last` | `Transform?` | none | With `Custom`: the first and the last bone that bend. Everything between them bends too. |
| `Tip` | `Transform?` | none | What reaches the target, somewhere under the last bone: a claw, a hook. Empty: the end of the last bone. |
| `Target` | `Transform?` | none | What to reach. |
| `BendLimit` | `float` | `45` | How far each bone may bend on the one before it, in degrees. |
| `TwistLimit` | `float` | `20` | How far each bone may turn around its own length, in degrees. |
| `Stiffness` | `float` | `0` | 0 spreads the bend evenly. Toward 1 the base gets stiffer, and most of the bend is near the tip. |
| `Speed` | `float` | `720` | How fast each bone turns at most, in degrees a second, when the target is new or jumps. 0 turns at once. |
| `Weight` | `float` | `1` | How much of it shows. 0 gives the chain back to the animation. |
| `WeightParameter` | `string` | none | A Float or Bool parameter of the [Animator graph](animator-graphs.md) that `Weight` is multiplied by. |
| `RunOnServers` | `bool` | `true` | Whether it also runs on a dedicated server. Turn it off when nothing there depends on these bones. |
| `Problem` | `string?` | | Why it can't work (no avatar, a missing bone), or null. Properties shows it too. Read only. |

## How it bends

The chain starts from the pose the clip gives it, and each bone turns as little as it can. So a tail that wags keeps some
of its wag while it reaches, and the same target always gives the same pose.

- The base turns, but stays in its place.
- When the target is too far away, the chain stretches toward it.
- The limits count from the animation's pose. A lower **Bend Limit** keeps a chain from folding up, but it may then not get
  to a target that is close to its base. With few bones it needs a higher one than with many.
- A chain that is perfectly straight can bend to any side. It picks up or forward. To choose yourself, pose it a little
  bent.

## From scripts

This makes a tail take hold of whatever comes near, and let go when that is gone:

```csharp
using System.Numerics;
using Mantra.Engine;

// Reaches for an object while it is near. Beside a Chain IK.
public class Grabber : Component
{
    public Transform? Prey { get; set; }
    public float Distance { get; set; } = 2f;

    private ChainIK? _chain;

    protected override void Start() => _chain = GameObject.GetComponent<ChainIK>();

    protected override void Update()
    {
        if (_chain is null || Prey is null)
            return;
        bool near = Vector3.Distance(Prey.Position, Transform.Position) < Distance;
        _chain.Target = near ? Prey : null;   // null: back to the animation
    }
}
```

| Method | Description |
| --- | --- |
| `TryGetTip(out position)` | Where the tip is now. False when the chain can't be found. |
| `GetBones(list)` | Fills a list with the bones that bend, from the base to the tip. |

`IK.SolveChain` bends once, right away, without a component. Call it in `LateUpdate`, after the clips:

| Method | Description |
| --- | --- |
| `IK.SolveChain(animator, role, target, weight, bendLimit, stiffness)` | Bends the bones of one of the avatar's roles. Only the first three are needed. False when the avatar has no bones for the role. |
| `IK.SolveChain(first, last, target, tip, weight, bendLimit, stiffness)` | Bends everything from one bone, or any object, down to another. False when they aren't each under the one before. |

## Bones you pick yourself

Set **Selection** to **Custom**, and pick the **First** and the **Last** bone. The last one has to be somewhere under the
first. They can be plain objects too, such as the parts of a crane.

The tip is where the last bone ends: at the one object under it, or as far on as the bone before it is long. If that is
not right, put an empty object where the tip is and pick it as **Tip**.

There has to be an Animator on the object or above it, even when it plays no clip.

The avatar of a human has no tail. If your character has one, pick its bones here, or add a role to the avatar as in
[Retargeting](retargeting.md#roles-of-any-length).

## With other IK

[Foot Placement](foot-placement.md) always comes first. The others run in the order they have in Properties, from top to
bottom. Put a Chain IK that bends the spine **above** the hands' [Limb IK](limb-ik.md) and above the
[Look At](look-at.md), so that the hands stay on their targets and the head still looks where it should.

The Animator's **Solve IK** setting decides [when they run](limb-ik.md#when-it-runs), the same as for Limb IK.
