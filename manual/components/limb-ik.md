# Limb IK

**Limb IK** puts a character's hand or foot exactly where you want it, on top of the animation: the second hand on a
rifle, a hand on a door handle, a foot on a pedal. The clip still plays; the arm or leg bends so that its end reaches a
target. (IK is short for *inverse kinematics*: working out the joints from where the hand has to be.)

It works on any character that has an [Animator](animator.md) with an [avatar](retargeting.md), whatever its bones are
called, and on [any three bones](#characters-without-an-avatar) you pick by hand.

## Setting it up

1. Select the character's object, the one with the Animator, and pick **Add Component > Animation > Limb IK**.
2. Choose the **Limb**: an arm or a leg.
3. Click **Create Target**. It makes an empty object where the hand or foot is now, and sets it as the **Target**.
4. Move and turn the target. In the Scene view, green lines show where the limb will be. The character itself moves
   when the game plays, so setting this up never changes its pose in the scene.

Add one Limb IK for each hand or foot that needs one.

### Which way the target points

The hand or foot turns like its target. In the Scene view a target shows three arrows:

| Arrow | Hand | Foot |
| --- | --- | --- |
| Blue (Z) | Where the fingers point | Where the toes point |
| Green (Y) | Out of the back of the hand | Up, out of the top of the foot |

This is the same for every character, however its bones are turned, so a target placed for one character works for
another. To let the hand keep the rotation the animation gives it, set **Rotation Weight** to 0.

## Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Limb` | `Limb` | `LeftArm` | Which limb it moves: `LeftArm`, `RightArm`, `LeftLeg`, `RightLeg`, or `Custom` for bones you pick. |
| `Upper`, `Lower`, `End` | `Transform?` | none | The three bones, when `Limb` is `Custom`. |
| `Target` | `Transform?` | none | What the hand or foot reaches for. With none, the component does nothing. |
| `PositionWeight` | `float` | `1` | How far it goes to the target, from 0 (stays where the animation has it) to 1. |
| `RotationWeight` | `float` | `1` | How far it turns like the target, from 0 to 1. |
| `BendToward` | `Transform?` | none | What the elbow or knee points at. With none, it bends the way the animation has it. |
| `SoftReach` | `float` | `0.02` | Slows the limb down over the last part of its length (2%) before it is straight, so the elbow or knee doesn't snap when a target is almost out of reach. 0 reaches as far as it can. |
| `Weight` | `float` | `1` | How much of all of it shows. 0 gives the limb back to the animation. |
| `WeightParameter` | `string` | none | A Float or Bool parameter of the [Animator graph](animator-graphs.md) that `Weight` is multiplied by. |
| `RunOnServers` | `bool` | `true` | Whether it also runs on a dedicated server. Turn it off when nothing there depends on where these bones are. |
| `Problem` | `string?` | | Why it can't work (no avatar, a missing bone), or null. Properties shows it too. Read only. |

`TryGetEnd(out position, out rotation)` gives the place and rotation a target needs to leave the hand or foot where it
is now.

A target that is too far away is not reached: the limb points at it, stretched out. Bones never get longer.

## Fading in and out

Change `Weight` over a moment instead of all at once. This character reaches for a handle while it is near it:

```csharp
using System.Numerics;
using Mantra.Engine;

// Put this on the character, beside its Animator and a Limb IK. Its hand goes to Handle when that is close enough.
public class ReachForHandle : Component
{
    public Transform? Handle { get; set; }
    public float Distance { get; set; } = 0.9f;
    public float Seconds { get; set; } = 0.25f;

    private LimbIK? _hand;

    protected override void Start()
    {
        _hand = GameObject.GetComponent<LimbIK>();
        if (_hand is null)
            return;
        _hand.Target = Handle;
        _hand.Weight = 0f;
    }

    protected override void Update()
    {
        if (_hand is null || Handle is null)
            return;

        bool near = Vector3.Distance(Transform.Position, Handle.Position) < Distance;
        float step = Time.DeltaTime / MathF.Max(Seconds, 0.01f);
        _hand.Weight = Math.Clamp(_hand.Weight + (near ? step : -step), 0f, 1f);
    }
}
```

To let an Animator graph decide instead, give the graph a Float parameter, type its name in **Weight Parameter**, and
set it like any other parameter (`animator.SetFloat("Reach", 1f)`).

## Two hands on one thing

Put the weapon under the right hand's bone, and make an empty object on it where the left hand holds it. A Limb IK for
the left arm with that object as its target keeps the hand there through every animation.

When the right arm has a Limb IK too, put it **above** the left one. They run in order, from the top of Properties down
and then on to child objects, and a target on the character moves with whatever has been bent before it. So the
left hand stays on the weapon in the same frame. [Foot Placement](foot-placement.md) always
comes before all of them, and [Look At](look-at.md) and [Chain IK](chain-ik.md) take their turns in the same order.

## When it runs

Each frame goes: scripts' `Update`, then clips, then [root motion](root-motion-and-events.md#root-motion), then Limb IK, then `LateUpdate`. So the
targets it uses are where they were after `Update`.

When a script puts a target in its place in `LateUpdate` (a weapon that follows the camera, for example), set the
Animator's **Solve IK** (`IKTiming`, under Advanced) to **From Script**, and call `SolveIK` after that:

```csharp
using Mantra.Engine;

// Keeps a weapon in front of the camera, then puts the character's hands on it. The Animator's Solve IK is From Script.
public class HoldWeapon : Component
{
    public Transform? Weapon { get; set; }
    public Transform? Mount { get; set; }   // an empty object under the camera

    private Animator? _animator;

    protected override void Start() => _animator = GameObject.GetComponent<Animator>();

    protected override void LateUpdate()
    {
        if (Weapon is null || Mount is null)
            return;
        Weapon.Position = Mount.Position;
        Weapon.Rotation = Mount.Rotation;
        _animator?.SolveIK();
    }
}
```

Characters that [Culling](root-motion-and-events.md#culling-off-screen-characters) stops posing skip Limb IK as well. In
a multiplayer game each machine bends the limbs itself, so make sure the targets are in the same place on all of them.

## From scripts

`IK.SolveLimb` bends a limb once, right away, without a component. Call it in `LateUpdate`, after the clips:

| Method | Description |
| --- | --- |
| `IK.SolveLimb(animator, limb, target, rotation, bendToward, weight)` | Puts a character's hand or foot at a place in the world. Only the first three are needed. False when its avatar doesn't have the limb. |
| `IK.SolveLimb(upper, lower, end, target, rotation, bendToward, weight)` | The same for three bones of your own. `rotation` is then the end bone's own rotation. |
| `animator.GetBone(role)` | The bone that plays a [role](retargeting.md) in the avatar (`"Left Hand"`, `"Head"`), or null. |

```csharp
using System.Numerics;
using Mantra.Engine;

// Rests the character's left hand on a wall beside it.
public class HandOnWall : Component
{
    public float Reach { get; set; } = 0.6f;

    private Animator? _animator;

    protected override void Start() => _animator = GameObject.GetComponent<Animator>();

    protected override void LateUpdate()
    {
        if (_animator?.GetBone("Left Arm") is not { } shoulder)
            return;
        Vector3 left = -Transform.Right;
        if (Scene.Physics.Raycast(shoulder.Position, left, out RaycastHit hit, Reach, ignore: GameObject))
            IK.SolveLimb(_animator, Limb.LeftArm, hit.Point + hit.Normal * 0.05f);
    }
}
```

## Characters without an avatar

Set **Limb** to **Custom** and pick the three bones: **Upper** (a thigh), **Lower** (a shin) and **End** (a foot). Each has
to be somewhere under the one before, and all of them under the Animator's object. Other bones in between stay straight.
The end then turns so that its own axes match the target's, and the limb bends the way it is bent in the scene. If it is
perfectly straight there, use **Bend Toward** to say which way.

An Animator is needed even when no clip plays: it can be empty.
