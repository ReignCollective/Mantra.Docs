# Prediction and lag compensation

Over the internet, a message takes time to reach the server and come back: the **round trip**, often 30 to 150 ms. In
a [networked game](networking.md) where the server is in charge, that delay shows up in two places:

- **Your own movement.** If your player only moved once the server answered, every key press would feel late.
  **Prediction** fixes this: your game runs your player's moves at once, and the server runs the same moves with the
  same inputs a moment later. When the two agree, which is almost always, nothing more happens. When they don't, your
  game quietly takes the server's answer.
- **Your shots.** You see other players a little in the past, so you aim at where they were. **Lag compensation**
  fixes this: the server checks your shot against where the targets were on your screen when you fired.

This page covers:

- [Predicted scripts](#predicted-scripts): writing a script whose object its owner's game runs ahead of the server.
- [Corrections](#corrections): what happens when the server disagrees.
- [Vehicles](#vehicles-and-other-objects-the-server-runs): objects the server runs with a player's inputs.
- [Seeing it work](#seeing-it-work): the Stats lines and the server's outline.
- [Lag compensation](#lag-compensation): **Network Hitbox**, and checking shots where the shooter saw them.
- [Settings](#settings), and [testing with bots](#bots) at the scale of your game.

## Predicted scripts

A predicted script moves its object one physics step at a time, from its owner's input. Derive it from
`PredictedBehaviour<TInput>`, where `TInput` is a small struct that holds one step's input:

```csharp
using System.Numerics;
using Mantra.Engine;
using Mantra.Networking;

// One step's input: what the player pressed. Keep it small: each one travels several times.
public struct WalkInput : INetworkSerializable
{
    public Vector2 Move;
    public bool Jump;

    public void Write(NetworkWriter writer)
    {
        writer.WriteVector2(Move);
        writer.WriteBool(Jump);
    }

    public void Read(ref NetworkReader reader)
    {
        Move = reader.ReadVector2();
        Jump = reader.ReadBool();
    }
}

// A player that walks and jumps, predicted.
public class Walker : PredictedBehaviour<WalkInput>
{
    public float Speed { get; set; } = 5f;

    // On the owner's machine, once a physics step: this step's input.
    protected override WalkInput GatherInput() => new()
    {
        Move = Input.Action("Move").ReadVec2(),
        Jump = Input.Action("Jump").WasPressedThisStep,
    };

    // On the owner's machine at once, and on the server with the same input.
    protected override void Simulate(in WalkInput input, float deltaTime)
    {
        CharacterController character = GameObject.GetComponent<CharacterController>()!;
        character.Move(new Vector3(input.Move.X, 0f, input.Move.Y) * Speed);
        if (input.Jump && character.IsGrounded && !IsInputRepeated)
            character.Jump(5f);
        character.Simulate(deltaTime);
    }
}
```

Put it on the [Player Prefab](networking.md#players), next to its **Network Object**, a **Network Transform** with
**Server** authority, and a [Character Controller](../components/character-controller.md). The owner's game runs
`Simulate` as soon as the player presses a key, and other players see the object through its Network Transform as
usual.

- **`GatherInput`** runs on the owner's machine, once a physics step. Read presses with `WasPressedThisStep`, not
  `WasPressedThisFrame`, so each press reaches exactly one step (see [Input](input.md#actions)).
- **`Simulate`** runs on the server, and on the owner's machine ahead of it. Without an owner, it gets the default
  input.
- A **Character Controller** on the object is moved only by `Simulate`: call its `Simulate(deltaTime)` once in your
  `Simulate`, after `Move` and `Jump`. Prediction turns its own stepping off while the script runs it.
- To **crouch or lie down**, call its
  [`TrySetShape`](../components/character-controller.md#crouching-and-lying-down) in `Simulate` too, from the input. The
  shape is part of the predicted state. Other players' copies don't get it: send them the stance as a
  [synced value](networking.md#synced-values), and set the shape from that.

### The one rule: the same result on both sides

The server runs your `Simulate` again with the same input, and its result is the truth. So `Simulate` must give the
same result from the same input on both machines. Use only:

- the input and `deltaTime`;
- the object's own state: its place and rotation, its Character Controller (with its shape), and its [Predicted] values;
- the world around it (walls, the ground).

Never use random numbers, the time of day, `Time.DeltaTime` or the frame's input inside `Simulate`. Something that only
the server changes, such as damage that slows a player down, is fine: the owner's game learns of it from a
[correction](#corrections).

### Predicted values

Mark a field or property `[Predicted]` when `Simulate` changes it, such as stamina or ammunition:

<!-- fragment -->
```csharp
[Predicted] public float Stamina { get; set; } = 100;
```

It's kept with each step, compared with the server's, and put back on a correction. It can hold what a
[synced value](networking.md#synced-values) can. A value can't be both `[Predicted]` and `[Synced]`.

### What Simulate can ask

| Property | What it says |
| --- | --- |
| `Step` | The step it runs, as `Session.Time.Step` counts. While replaying, the step being replayed. |
| `IsReplaying` | True on the owner's machine while it replays steps after a correction. Play no sounds and start no effects then: they already happened when the step first ran. |
| `IsInputRepeated` | True on the server when this step's input didn't arrive in time, so it runs with the owner's last input again. Don't start one-time actions (a shot, a jump) on a repeated input: they would happen twice. |
| `IsPredicted` | True on the machine that runs it ahead of the server: the owner's game, on a client. |
| `ViewTime` | The server time the player's screen showed when they gave this step's input. For [lag compensation](#checking-a-shot). |

### How inputs travel

Each machine counts physics steps the same way (`Session.Time.Step`). A player's game runs a little **ahead** of the
server, by about half the round trip plus a small buffer, so each step's input reaches the server just before the
server runs that step. The game speeds up or slows down by a step now and then to keep that lead, and it only leaves
out steps in which no action was pressed or released, so no press is lost.

Each input message also repeats the inputs of the last few steps (**Input Redundancy**, 4 by default), so a lost
message costs nothing. When an input still arrives too late, the server runs the step with the player's newest input
and marks it `IsInputRepeated`.

## Corrections

After each step it runs, the server sends the owner its result. The owner's game compares it with what it predicted
for that step. They agree when the object is within 1 cm, 1 degree and 0.1 m/s of the server's, its character
has the same shape, and its [Predicted] values are the same.

When they don't agree:

1. The owner's game puts the object back where the server had it, at that step.
2. It runs `Simulate` again for every step since, with the inputs it kept (`IsReplaying` is true).
3. The player sees no jump: the object is drawn where it was and eases to its new place over **Correction
   Smoothing** (0.1 s by default). A correction over 4 m, or a [teleport](networking.md#teleporting), jumps at once.

On an even connection there are no corrections at all. They come from lost inputs, from something only the server
did, or from two predicted players bumping into each other (each sees the other a little in the past).

## Vehicles and other objects the server runs

Some objects shouldn't be predicted, but should still move from a player's input. Turn a predicted script's
**Prediction** off for them, before the object spawns. Then only the server runs `Simulate`, with the inputs of the
object's owner, and the owner sees it a round trip late, like everyone else.

This suits a vehicle moved by its **Rigidbody**: give the driver [ownership](networking.md#owners) of the car while
they drive, and the car's script reads their inputs. Predicting physics vehicles is planned for later.

## Seeing it work

### Stats

With something predicted, the Game view's [Stats](networking.md#stats) get these lines in the Networking group:

| Line | Where | What it shows |
| --- | --- | --- |
| **Steps ahead** | Player | How many steps (and ms) this game runs ahead of the server, and how early its inputs arrive. |
| **Corrections** | Player | Corrections a second, and steps replayed a second. |
| **Last correction** | Player | How far off the last correction was. |
| **Predicted objects** | Server | How many predicted objects the server runs. |
| **Steps without input** | Server | Steps a second that ran with a repeated input, and how many of those had their input arrive too late. |

### The server's outline

**Networking > Show Server Position** gives each of your predicted objects an orange outline where the server last
had it: a capsule for characters, a box for everything else. Try it with **Lag: Bad** in the Game view's toolbar.
**Hide Server Position** turns it off.

### The test scenes

The [Network Test](networking.md#the-network-test) player is predicted and its shots use lag compensation, so playing
it with a **Lag** preset shows both. The [Network Load Test](networking-large-worlds.md#the-network-load-test)
players are predicted characters too.

## Lag compensation

### Network Hitbox

Add **Networking > Network Hitbox** to what can be shot. The server keeps where each hitbox was at each network tick,
for the last **Max Rewind** seconds.

| Property | Default | What it does |
| --- | --- | --- |
| **Shape** | Capsule | **Sphere**, **Capsule** (along the object's up) or **Box**. |
| **Center** | (0, 0, 0) | Its middle, in the object's own space. |
| **Radius** | 0.4 | A sphere's or capsule's radius. |
| **Height** | 1.8 | A capsule's length, end to end. |
| **Size** | (1, 1, 1) | A box's size. |

- Put one on a networked object, or several on objects under it: a head, the arms, a car's body. Each belongs to the
  nearest Network Object above it.
- A hitbox follows its own object's position, rotation and scale. On a bone of an animated character it moves with the
  animation, so a shot at a head is checked against the head as it was animated.
- When an object is selected, the Scene view shows its hitboxes as green outlines.

### Checking a shot

Every call to the server carries the time the caller's screen showed: `RpcInfo.ViewTime`. Pass it to
`LagCompensation.Raycast`:

```csharp
using System.Numerics;
using Mantra.Engine;
using Mantra.Networking;

public class Rifle : NetworkBehaviour
{
    // The player's own input code calls this.
    public void PullTrigger() => CallOnServer(Fire, Transform.Position, Transform.Forward);

    [ServerRpc]
    private void Fire(Vector3 from, Vector3 direction, RpcInfo info)
    {
        // Hitboxes where the shooter saw them, walls as they are now. The shooter's own hitboxes are passed through.
        if (!LagCompensation.Raycast(from, direction, 200f, info.ViewTime, out LagHit hit, ignore: NetworkObject))
            return;
        if (hit.Hitbox is { } hitbox)
            Debug.Log($"Client {OwnerId} hit {hit.NetworkObject!.GameObject.Name} ({hitbox.GameObject.Name}).");
        else
            Debug.Log($"The shot hit {hit.Collider!.GameObject.Name}.");
    }
}
```

A shot fired from a predicted script's `Simulate` uses its `ViewTime` instead, the view time of the step being run:

<!-- fragment -->
```csharp
if (input.Fire && !IsInputRepeated && IsServer)
    LagCompensation.Raycast(Transform.Position, Transform.Forward, 200f, ViewTime, out LagHit hit, ignore: NetworkObject);
```

- **Hitboxes** are checked where they were at the view time, blended between ticks. A hitbox doesn't blend across a
  teleport, or while it was switched off.
- **Walls and the ground** are checked as they are now, so a target that was behind a wall is still hidden by it.
  Nothing is moved to do the check, so physics and the rest of the frame are untouched.
- **Colliders** of objects that have hitboxes are passed through: their hitboxes stand in for them. `ignore` passes
  through one object's hitboxes and colliders, usually the shooter's own.
- **`SphereCast(origin, radius, direction, maxDistance, viewTime, out hit, ...)`** checks a ball moved along the ray,
  for thick shots. It hits hitboxes the ball touches. Walls stop it along its middle line, so it doesn't catch on
  edges.
- **On a player's game**, the same calls check against where things are now, so you can show an effect at once,
  before the server's answer.

`LagHit` says what was hit:

| Property | What it holds |
| --- | --- |
| `Point`, `Normal`, `Distance` | Where the cast hit, the surface's normal there, and how far it went. |
| `Hitbox` | The hitbox hit, or `null` when a collider was nearer. |
| `Collider` | The collider hit, when it wasn't a hitbox. |
| `NetworkObject` | The networked object hit: the hitbox's, or the collider's when it's on one. `null` for the level itself. |
| `Time` | The server time the hitboxes were checked at. |
| `HitboxPosition` | For a hitbox: where its middle was at `Time`. |

### Max Rewind

A view time further back than **Max Rewind** (0.2 s by default) is checked at Max Rewind instead. This keeps a player
with a very slow connection from hitting someone who has long since reached cover.

It counts the whole look back: the round trip, plus how far behind the server other players are shown (the
[interpolation delay](networking.md#smooth-on-every-machine), 67 ms at 30 ticks a second, plus a little for uneven
lag). On a good connection that comes to about 90 ms more than the round trip. So the default fully covers round
trips up to about 100 ms. A player further away still hits what they aim at, but has to lead a moving target a
little. Raise it if many of your players are far from your servers.

### Seeing the checks

**Networking > Show Lag Compensation Hits** draws each check for a moment: the shot, the hitboxes near it where they
were checked (yellow, the one hit in red), and where they are now (gray). It draws where the checks run, so use
**Play as Host**, or **Play as Server** with the editor as the server. **Hide Lag Compensation Hits** turns it off.

The profiler shows the server's time keeping and checking hitboxes as **Network.LagCompensation**. Each hitbox's past
takes a few hundred bytes. With about 1,000 hitboxes, keeping their past takes about 0.14 ms a tick.

## Settings

These are in **Settings > Networking** with the [rest](networking.md#settings):

| Setting | Default | What it does |
| --- | --- | --- |
| **Input Redundancy** | 4 | How many earlier steps' inputs each input message repeats, so a lost message costs nothing. More rides out worse loss, for a few more bytes. |
| **Input Buffer (steps)** | 2 | How many steps early a player's inputs aim to reach the server, on top of the wait between two input messages. More is steadier on a bad network, but the server's answers come later. |
| **Correction Smoothing (s)** | 0.1 | How long a player's own object takes to ease to where a correction put it. 0: it jumps. |
| **Max Rewind (s)** | 0.2 | How far back a shot is checked at most. See [Max Rewind](#max-rewind). |

A dedicated server's `server.json` takes `MaxRewind`, in milliseconds.

## Bots

[Bots](networking-large-worlds.md#testing-with-many-players) run none of your game's scripts, so they can't call your
`GatherInput`. To let them drive a predicted player, override `BotInput` on the Player Prefab's script. It gets which
way the bot wants to walk (X right, Y forward, length 1 or zero to stand) and returns an input that walks that way:

<!-- fragment -->
```csharp
protected override WalkInput BotInput(Vector2 move) => new() { Move = move };
```

The server then runs your `Simulate` with it, so the load test measures what prediction costs your server. Without
it, bots' players stand still.

## What prediction costs

Measured with the [12 km Network Load Test](networking-large-worlds.md#the-network-load-test): a dedicated server with
48 predicted players walking on 12 x 12 km of hills.

- The server's network work stayed around 2 ms a tick. Prediction's own bookkeeping is about 0.06 ms a step. Moving
  the 48 characters takes about 0.6 ms a step, which any game with 48 characters pays, networked or not.
- Each player sends about 1.5 KB/s in all, inputs included. Prediction adds about 2 KB/s to what each player
  receives in a crowded world.

## Not here yet

- **Predicting physics objects**, such as a vehicle moved by its Rigidbody. For now, turn **Prediction** off for them
  (see [Vehicles](#vehicles-and-other-objects-the-server-runs)).
- **Predicted spawns**, such as a projectile that appears on the shooter's screen at once. Spawn it on the server, or
  show a local effect on the owner's machine while the real one arrives.
