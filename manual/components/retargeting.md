# Avatars and retargeting

**Retargeting** plays a clip made for one character on another one with a different skeleton: other bone names, more
or fewer spine bones, shoulders or no shoulders, a tail, arms in an A-pose instead of a T-pose, a different height.
It works through **roles**. An **avatar** says which of a model's bones play which role (Hips, Spine, Left Arm...),
and a clip plays on any character whose avatar shares roles with the clip's. You pick which bones drive which by
clicking them, and Mantra fills in what it can on its own.

There is nothing to switch on. Give a character a clip made for another skeleton and the Animator retargets it.
Every project also has a humanoid with clips to try this with: the built-in [Mannequin](mannequin.md), whose clips play
on any humanoid character.

## Avatars

When you import a model with a skeleton, Mantra makes an **avatar file** beside it (`Hero.fbx` gets `Hero.avatar`)
and fills its roles from the bones' names and the skeleton's shape (**Auto Map**). It understands common names and
sides (`L`, `Left`, `_l`, `.L`, `Left_`, prefixes like `rig:` or `mixamorig:`), and where names don't help it uses
the shape: the chest is where the arms hang from, the spine runs from the hips up to it, the neck from it to the
head. The model's clips are made for this avatar.

Select an avatar file to see it in Properties: its model in the reference pose in the preview, and its roles under
**Roles** (each with its bones).

| Setting | Description |
| --- | --- |
| Model | The model whose bones it describes. Click to show the model. |
| Role Set | The roles it fills: **Humanoid**, **Quadruped**, **Bird**, **Custom** (none, you add your own), or a role set file of yours. Changing it fills the roles again. |
| Retarget View | Opens the [Retarget view](#the-retarget-view) with this avatar on the right. |
| Auto Map | Fills every role again from the bones. Roles you mapped by hand are replaced (undo brings them back). |
| Facing | Which way the character faces in its model. **From the legs** (the default) works it out from where the left and right legs (or arms) are; set it for a character with neither. |
| Root Role | The role that carries the character's movement through the world. Its height above the model's origin scales that movement between characters of different sizes. |
| Reference Pose | The pose the avatar's roles are measured from. See [reference poses](#reference-poses). |
| Tune Role | Fine-tuning for one role (below). |

Each role can be fine-tuned:

| Setting | Default | Description |
| --- | --- | --- |
| Rotation Offset | 0, 0, 0 | A turn added to the role's bones, in degrees (X, then Y, then Z, in the bone's own axes): for a shoulder that sits too high on this character, or feet that should point out more. |
| Twist | 1 | How much of the turn about the bone's own length it keeps. Lower it for forearms that twist like a candy wrapper. |
| Movement | Default | Whether the role's bones also move, not only turn. **Default**: the root role moves, scaled by height; the others only turn. **Rotation Only**, **Full** (movement as it is), **Scaled** (movement scaled by the two characters' heights). |

A model's Properties show its avatar under Rig. A model without one (made before avatars existed, or with
**Make Avatar** off in its `.meta`) shows a **Create Avatar** button there.

### Roles of any length

A role can be one bone or a **chain** of bones in a row: a spine, a neck, a tail, a finger. A chain plays on a chain
of any length. A three-bone spine drives a six-bone spine by spreading its bend along it (by the bones' lengths), and
a two-bone neck playing on a one-bone neck adds up to the same tilt of the head. So a clip made for a simple rig
plays on a detailed one and the other way round.

Roles are open: a role is a name. Two avatars share motion through every role they both have, whatever set they
come from. Roles one of them doesn't have stay in the character's reference pose (a tail stays still under a clip
made for a character without one).

### Reference poses

Retargeting moves each role by how far the clip's character turns it away from its own reference pose. Two
characters agree only if their reference poses mean the same: a character modeled in an A-pose (arms 45 degrees
down) playing a clip from a T-pose character holds its arms 45 degrees too low.

The reference pose is the model's own pose unless you change it, and changing it never touches the model:

| Button | Does |
| --- | --- |
| Straighten to T-Pose | Turns the arms straight out to the sides and the legs straight down (and wings out, four legs down). |
| Match Pose To | Turns each role to point the way another avatar's same role points in its reference pose. |
| Reset | Back to the model's own pose. |

## The Retarget view

**Retarget View** (in an avatar's Properties) opens a tab beside the Scene view with two avatars side by side: the
one a clip is made for on the left, the one it plays on at the right, and the clip playing on both at once, the
right one retargeted live. Under **Clip made for** pick the left avatar and one of its clips; under **Played on** the
right one. Drag the preview to turn it, scroll to zoom, double-click to reset.

Each side lists its model's bones as a tree, each bone with its role's color and name. To map a bone:

1. Click a bone on the left.
2. Click a bone on the right. It now plays that role (and leaves the role it had).

- **Shift**-click on the right adds the bone to the role's chain instead of replacing what the role holds.
- A left bone in no role gets a new role named after it, on both sides: that is how you map things no role set
  knows about (a cape, antennae, a prop bone).
- **Right-click** a bone to take it out of its role.
- Point at a bone to light up its role on both sides.

Every change saves the avatar at once and can be undone; the preview follows straight away. **Auto Map Right** fills
the right avatar's roles again. **Bake Retargeted Clip** saves the clip as it plays on the right as a clip of its own
(see below).

## Playing clips made for other characters

Give an Animator any clip. When the clip's avatar is not the character's, the Animator plays it through the roles
both have. The Animator's **Avatar** (set when the model is placed in a scene) names the character's avatar; clear it
to play clips without retargeting.

In a clip's Properties, **Preview On** plays it on another avatar's model in the preview, retargeted.

Blend shapes go by name, through the avatars' shared shape names: see
[Clips from other characters](blend-shapes.md#clips-from-other-characters).

### Baked clips

**Bake Retargeted Clip** (in a clip's Properties with Preview On set, or in the Retarget view) writes the clip as it
plays on the other avatar into a clip file of its own, `Walk (Hero).anim`, beside that model's clips. A baked clip
holds its keys in the file (it does not follow the original FBX any more), names the character's avatar so it plays
with no retargeting, and has Loop and Speed like any clip. Bake when a clip will play on many characters at once and
you want the last bit of speed, or to keep a version that won't change when you remap the avatar.

## Role sets and masks

Two small files, both from **Create > Animation** in the Assets panel:

- A **role set** (`.roles`) lists roles for skeletons the built-in sets don't fit: a robot, a vehicle, a creature.
  Each role has a name and whether it is a chain. Pick it as an avatar's Role Set.
- An **avatar mask** (`.mask`) says how much each role moves, from 0 to 1, for blending clips in layers (a wave on
  the upper body over a walk). A bone in no role goes with the role above it. Presets: All, None, Upper Body.
  Animator layers that use masks come with the Animator's state machines.

## Scripting

| Type | What for |
| --- | --- |
| `Avatar` | An avatar: `Avatar.Load(reference)`, its `File`, `RoleNames`, `SharedRoles(other)`, `Facing`, `ReferencePositionOf(bone)`. |
| `AvatarFile` | What a `.avatar` file says: `Model`, `RoleSet`, `RootRole`, `Roles`, `ReferencePose`, `Forward`. `WithRole`, `WithoutRole`, `Write`. |
| `AutoMap` | `AutoMap.Best(model)` and `AutoMap.Map(model, roleSet)`: roles filled from a model's bones. |
| `AvatarPoses` | `StraightenToTPose(avatar)`, `MatchPose(avatar, other)`, `Reset(avatar)`. |
| `Retargeter` | Turns one skeleton's pose into another's. `Evaluate` allocates nothing. |
| `RetargetedClip` | A clip played through a `Retargeter`, for posing a skeleton without an Animator. |
| `Retargeting` | `Retargeting.Bake(clip, from, to, toReference)`: a baked clip file. |
| `AvatarMask` | `WeightOf(avatar, bone)`, `WithRole`, `AvatarMask.UpperBody`. |
| `RoleSet`, `RoleSets` | Role set files and the built-in sets. |

The Animator adds:

| Property | Type | Description |
| --- | --- | --- |
| `Avatar` | `string` | The character's `.avatar` file. Clips made for another avatar play retargeted. |
| `IsRetargeted` | `bool` | Whether the clip playing now plays through a retarget table. Read only. |

### Example: borrowing another character's clips

```csharp
using Mantra.Engine;

// Plays a clip made for another character on this one, and says whether it was retargeted and through how many roles.
public class BorrowedDance : Component
{
    [Asset(".anim")] public string Dance { get; set; } = "";

    protected override void Start()
    {
        Animator? animator = GameObject.GetComponent<Animator>();
        if (animator is null || AnimationClip.Load(Dance) is not { } clip)
            return;

        animator.CrossFade(clip, 0.3f);

        if (clip.Avatar is { } theirs && Avatar.Load(theirs) is { } from && Avatar.Load(animator.Avatar) is { } mine)
            Debug.Log($"{clip.Name}: made for {from.Name}, played on {mine.Name} through {mine.SharedRoles(from).Count()} roles");
    }

    protected override void Update()
    {
        if (GameObject.GetComponent<Animator>() is { IsRetargeted: true, IsFinished: true } animator)
            animator.Stop();
    }
}
```

### Example: what a mask lets through

```csharp
using Mantra.Engine;

// Lists how much the built-in Upper Body mask moves each of this character's bones.
public class MaskReport : Component
{
    [Asset(".avatar")] public string Avatar { get; set; } = "";

    protected override void Start()
    {
        if (Mantra.Engine.Avatar.Load(Avatar) is not { } avatar)
            return;

        foreach (string bone in avatar.Nodes)
        {
            float weight = AvatarMask.UpperBody.WeightOf(avatar, bone);
            if (weight > 0f)
                Debug.Log($"{bone}: {weight:0.##}");
        }
    }
}
```
