# Animator and animation clips

An **animation clip** moves a model's objects over time: a walk, a wave, a door swinging open. Clips come from the
animations in your FBX files, and each one is a small `.anim` file in your project that you can rename, trim and
reference like any other asset. The **Animator** component plays clips on a model, and blends from one to the next.

This page covers clips and playing them. Playing one character's clips on another skeleton is
[Avatars and retargeting](retargeting.md). For 2D, a clip can flip a sprite through the frames of a sprite sheet
instead: see [Sprite animation](sprite-animation.md). To let a graph of states and transitions decide what plays, give the
Animator an [Animator graph](animator-graphs.md). To have clips walk the character across the ground or call your scripts at
chosen moments, see [Root motion and animation events](root-motion-and-events.md).

## Getting animations from an FBX

Put an `.fbx` with animations in the `Assets` folder. Mantra imports each animation in the file (FBX calls them
*takes*; Blender calls them *actions*) and makes one clip file for each, in a folder beside the model:

```
Characters/
    Hero.fbx
    Hero Animations/
        Idle.anim
        Walk.anim
        Wave.anim
```

The clip files are made once. Rename them, move them, delete the ones you don't need: Mantra remembers which takes
already have a clip and does not make them again. A take added to the FBX later gets a new clip the next time the
file changes.

Select the model in the Assets panel to see its animations in Model Info: each take's length and frame count. Click
one to play it in the preview under the panel. Under the preview, the player has a Play/Pause button, a timeline you
can drag to scrub, and the time and frame. Previewing never changes the scene: nothing in the Scene view moves. Drag
the grip above Model Info to resize the preview (see [Imported models](mesh-renderer.md#imported-models)).

The model's import settings are at the top of its Properties:

| Setting | Default | Description |
| --- | --- | --- |
| Import Animations | on | Off ignores the file's animations (the model comes in still, and no clip files are made). |
| Make Avatar | on | Makes an [avatar](retargeting.md) beside a model with a skeleton when it is imported (once: an avatar it already has is kept). |
| Key Reduction | on | Drops keys that a straight line between their neighbors already gives (within 0.5 mm, 0.05 degrees and 0.1% scale), so clips take less memory. Off keeps every key as exported. |

The [level of detail](level-of-detail.md#generated-levels) settings (**Generate LODs**, **LOD Levels**, each level's
size and **Cull Below**) are under them.

Changing a setting reimports the model.

## Clip files

Select a `.anim` file to see its settings and play it in the preview:

| Setting | Description |
| --- | --- |
| Model | The model the clip's keys come from. |
| Take | Which of the model's animations it plays. |
| First Frame, Last Frame | The part of the take it plays, in frames of the take. Use them to split one long take into several clips: duplicate the clip file, then give each copy its own frames. |
| Loop | Whether it starts over at the end. A new clip loops when its take ends in the pose it starts in. |
| Speed | Plays it faster (2), slower (0.5) or backwards (-1). |
| Preview On | Plays it in the preview on another avatar's model, retargeted (see [retargeting](retargeting.md)). |
| Root Motion | Horizontal, Height and Rotation: whether each part of the root's movement stays in the animation (Bake Into Pose) or moves the character (Extract). See [Root motion](root-motion-and-events.md#root-motion). |
| Events | Methods the clip calls as it plays, shown as marks on a strip under the player's timeline. See [Animation events](root-motion-and-events.md#animation-events). |

A clip file holds only these settings: its keys stay in the model (a [baked clip](retargeting.md#baked-clips) is the
exception: it holds its own keys). Export the FBX again from your modeling program
and every clip made from it plays the new animation, with its own settings kept.

Undo works on clip and import settings like on any other edit.

## The Animator

A model with animations or a skeleton gets an **Animator** on its root object when you drag it into a scene. Its
**Clip** is the model's first animation. Add one yourself from **Add Component > Animation > Animator**.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Controller` | `string` | none | The [Animator graph](animator-graphs.md) (`.animator`) or Animator variant (`.animvariant`) it plays. With one, `Clip` is not used. |
| `Clip` | `string` | the model's first clip | The `.anim` file it plays when the game starts, when it has no `Controller`. |
| `PlayOnStart` | `bool` | `true` | Whether `Clip` plays by itself when the game starts. |
| `Speed` | `float` | `1` | Multiplies the speed of everything it plays: 1 as made, 0 holds the pose, 2 twice as fast. |
| `Avatar` | `string` | the model's avatar | The character's `.avatar` file. Clips made for another avatar play [retargeted](retargeting.md). |
| `UpdateMode` | `AnimatorUpdateMode` | `Normal` | `Normal` follows game time (it stops when the time scale is 0). `Unscaled` keeps going while the game is paused. |
| `ApplyRootMotion` | `bool` | `false` | Moves the object by the clips' extracted [root motion](root-motion-and-events.md#root-motion): through its Character Controller, else its Rigidbody, else its Transform. |
| `Culling` | `AnimatorCulling` | `AlwaysAnimate` | `CullWhenOffscreen` stops posing the bones while no camera sees the character; time, states, events and root motion go on. See [Culling](root-motion-and-events.md#culling-off-screen-characters). |
| `BothStatesFireEvents` | `bool` | `false` | During a crossfade, both states fire their clips' [events](root-motion-and-events.md#animation-events) (otherwise only the one that counts more). |
| `IKTiming` | `IKTiming` | `Automatic` | When [Limb IK](limb-ik.md#when-it-runs), [Foot Placement](foot-placement.md), [Look At](look-at.md) and [Chain IK](chain-ik.md) move the bones: right after the clips, or when a script calls `SolveIK` (`FromScript`). Called **Solve IK** in Properties, under Advanced. |
| `CurrentClip` | `AnimationClip?` | | The clip playing now. Read only. |
| `IsPlaying` | `bool` | | Whether a clip is playing. A clip that does not loop still counts once it holds its last frame. Read only. |
| `IsFinished` | `bool` | | True when the clip playing does not loop and has reached its end. Read only. |
| `IsInTransition` | `bool` | | True during a crossfade. Read only. |
| `IsRetargeted` | `bool` | | Whether the clip playing now plays through a retarget table. Read only. |
| `Time` | `float` | | Seconds into the current clip. Set it to jump. |
| `NormalizedTime` | `float` | | How far into the current clip, as a fraction of its length (1.5 is half way through its second loop). Read only. |

| Method | Description |
| --- | --- |
| `Play(clip, time = 0, layer = 0)` | Plays a clip at once, from `time` seconds. `clip` is an `AnimationClip`, or a `.anim` file's path (from the `Assets` folder) or asset ID. With a `Controller`, it can also be a state's name. |
| `CrossFade(clip, duration, time = 0, layer = 0)` | Blends from what plays now to `clip` over `duration` seconds. Both play meanwhile, the new one weighing more and more. A crossfade that interrupts another starts from the pose on screen. |
| `Stop()` | Stops. The objects keep the pose they are in. |
| `GetBone(role, index = 0)` | The bone that plays a role in the character's [avatar](retargeting.md) (`"Left Hand"`, `"Head"`), or null when it has none. |
| `SolveIK()` | Moves the bones by the character's [Limb IK](limb-ik.md#when-it-runs), [Foot Placement](foot-placement.md), [Look At](look-at.md) and [Chain IK](chain-ik.md) components now, for `IKTiming.FromScript`. |

The members for parameters, layers and states are on the [Animator graphs](animator-graphs.md#scripting) page. Root motion and events (`DeltaPosition`, `DeltaRotation`, `IsCulled`, `EventFired`) are on the
[Root motion and animation events](root-motion-and-events.md#scripting) page.

The Animator only plays in Play mode and in builds. In the editor the scene stays in its saved pose, and clips play
in the Properties preview instead.

### How it finds the objects

A clip moves objects (and flips [sprites](sprite-animation.md) and blends [blend shapes](blend-shapes.md)) by their path under the model's root (`Armature/Hips/Spine`, for example). The Animator looks
for each path under its own object; when an object was moved elsewhere, it looks for one with the same name anywhere
under it. Objects the clip names but the model doesn't have are skipped. Clips play after every script's `Update`
and before `LateUpdate`, so a `LateUpdate` can still adjust a bone the clip moved. To keep a hand or foot on
something, use [Limb IK](limb-ik.md); to keep the feet on slopes and stairs, [Foot Placement](foot-placement.md); to turn
the head to something, [Look At](look-at.md); to bend a tail, neck or spine to something, [Chain IK](chain-ik.md).

An object that no clip moves keeps whatever you or your scripts give it.

In a multiplayer game, a **Network Animator** beside the Animator plays its animation the same on every machine. See
[Networking: animation](../scripting/networking-scenes-animation.md#animation).

## Builds

A build takes the clip files your scenes and prefabs reference, and the models they come from. A clip that only a
script names by path is not found that way: reference it from a component field (a `string` with
`[Asset(".anim")]`), as in the examples below.

## Exporting animations from Blender

- Make each animation an action. To export several, either push each one into the NLA editor as its own track, or
  keep them as actions with a fake user.
- **File > Export > FBX**: under **Object Types** keep **Armature** and **Mesh**. Under **Bake Animation**, keep
  **All Actions** on (one take per action) and **NLA Strips** on. Turn **Force Start/End Keying** on.
- Keep **Apply Transform** off and the default **Forward** and **Up**, as for any model (see
  [exporting skinned models from Blender](skinned-mesh-renderer.md#exporting-from-blender)).
- Blender names each take `Armature|Walk` (the armature's name, then the action's). The clip file takes the part
  after the bar: `Walk.anim`.

Mantra reads the keys at the times Blender wrote them. Curves are played linearly between keys, so export with
Blender's default (a key on every frame) for smooth curves.

## Example: walking and idling

```csharp
using System.Numerics;
using Mantra.Engine;

// Crossfades between an idle and a walk clip as the character starts and stops moving.
public class WalkOrIdle : Component
{
    [Asset(".anim")] public string Idle { get; set; } = "";
    [Asset(".anim")] public string Walk { get; set; } = "";
    public float Fade { get; set; } = 0.25f;

    private Animator? _animator;
    private Vector3 _last;
    private bool _walking;

    protected override void Start()
    {
        _animator = GameObject.GetComponent<Animator>();
        _last = Transform.Position;
        _animator?.Play(Idle);
    }

    protected override void Update()
    {
        if (_animator is null || Time.DeltaTime <= 0f)
            return;

        float speed = Vector3.Distance(Transform.Position, _last) / Time.DeltaTime;
        _last = Transform.Position;

        bool walking = speed > 0.2f;
        if (walking != _walking)
        {
            _walking = walking;
            _animator.CrossFade(walking ? Walk : Idle, Fade);
        }
    }
}
```

## Example: a one-shot clip

```csharp
using Mantra.Engine;

// Plays a wave once when the player presses Interact, then fades back to the clip that was playing.
public class WaveOnInteract : Component
{
    [Asset(".anim")] public string Wave { get; set; } = "";

    private Animator? _animator;
    private AnimationClip? _before;
    private bool _waving;

    protected override void Start() => _animator = GameObject.GetComponent<Animator>();

    protected override void Update()
    {
        if (_animator is null)
            return;

        if (!_waving && Input.Action("Interact").WasPressedThisFrame)
        {
            _before = _animator.CurrentClip;
            _animator.CrossFade(Wave, 0.2f);
            _waving = true;
        }
        else if (_waving && _animator.IsFinished)
        {
            if (_before is not null)
                _animator.CrossFade(_before, 0.3f);
            _waving = false;
        }
    }
}
```

## Example: a clip made in code

Clips can also be built from curves in a script, for small motions that don't need a modeling program.

```csharp
using System.Numerics;
using Mantra.Engine;

// Bobs and spins a pickup with a clip built in code: no .anim file needed.
public class PickupBob : Component
{
    protected override void Start()
    {
        var bob = new Curve<Vector3>([0f, 0.5f, 1f], [Vector3.Zero, new Vector3(0f, 0.15f, 0f), Vector3.Zero]);
        var spin = new Curve<Quaternion>(
            [0f, 0.5f, 1f],
            [Quaternion.Identity, Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathF.PI), Quaternion.CreateFromAxisAngle(Vector3.UnitY, 2f * MathF.PI)]);

        // "Gem" is the path of the child object it moves, under this one.
        AnimationClip clip = AnimationClip.Create("Bob", [new AnimationTrack("Gem", bob, spin, null)], length: 1f);

        Animator animator = GameObject.GetComponent<Animator>() ?? GameObject.AddComponent<Animator>();
        animator.Play(clip);
    }
}
```

`Curve<T>` holds keys (rising times and their values) for `Vector3`, `Quaternion` or `float`. Between keys it is
linear (rotations take the short way round); give a key `KeyInterpolation.Constant` to hold its value until the next
one.
