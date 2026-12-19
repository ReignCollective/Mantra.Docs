# Large worlds and many players

In a big world, or with many players, a server can't send every player everything. [Networking](networking.md) uses
three things to send each player only what it needs:

- [Relevance](#who-gets-what): each player gets only the objects near it, or the ones your game says it should have.
- A [bandwidth budget](#the-bandwidth-budget): the most the server sends each player. When moving objects need more,
  the most important ones go first.
- [Slower updates far away](#far-objects-update-less-often): moving objects far from a player reach it less often.

All three are on by default, and the defaults suit a world of about a square kilometer with 64 players. This page says
how they work and how to tune them. It also covers [testing with bots](#testing-with-many-players),
[measuring a server](#measuring-a-server) and [sizing one](#sizing-a-server) for your game.

## Who gets what

Each **Network Object** has a **Relevance**, which says which clients get it:

| Relevance | Which clients get it | For |
| --- | --- | --- |
| **Distance** (the default) | Those whose player is within its **Range (m)**. | Players, vehicles, pickups: anything in the world. |
| **Always** | Every client. | Scores, weather, the state of the game. |
| **Owner Only** | Only the client that owns it. | An inventory, or other private state. |
| **Custom** | The clients its scripts pick. See [Your own rule](#your-own-rule). | Teams, fog of war. |

Its owner always gets it, whatever the Relevance says.

**Range (m)** is 0 by default, which uses the project's **Relevance Range** (400 m). Give each kind of object the range
it needs. A player may need to see other players from far away, but only see a coin when it's close. The
[Network Load Test](#the-network-load-test) gives its people 150 m and its crates 100 m.

While the game isn't playing, a Network Object's section in **Properties** says who will get it, such as *Exists on
the server once networking runs, and on each client whose player is within 150 m.* When you select one, the Scene view
shows its range as a circle on the ground.

### Coming into sight and going out of it

- **Coming into sight:** an object comes into a player's sight when the player gets within its range. The client gets
  the whole object, with its synced values, as if it had just been spawned, and its scripts' `OnNetworkSpawn` runs.
- **Going out of sight:** the object stays in sight until the player is a little farther than its range (10% more, plus
  2 m), so an object at the edge doesn't flicker in and out. Once it's out of sight:
  - A **spawned** object is removed from that client, and its scripts' `OnNetworkDespawn` runs there. It's made again
    when it comes back into sight. Nothing changes on the server, or for other players.
  - An object **placed in the scene** stays on the client. Its **When Not Relevant** setting says what happens to it:
    **Stay** leaves it as it was last seen, and **Hide** switches it off until it comes back into sight.
- **While it's out of sight:** the client gets no synced values, movement or
  [calls](networking.md#calls-between-scripts) for the object. When the object comes back into sight, the client gets its synced values as they are then.

On the server, a Network Object's `Observers` holds the ids of the clients that have it, and `IsObservedBy(clientId)`
asks about one client.

### Where a player sees from

A client sees from its [player](networking.md#players)'s position. A client with no player, such as one in a lobby,
gets every object, near or far.

To have it see from somewhere else, call `SetViewpoint(position)` on its `NetworkClient`, on the server. For example,
you might use it for a spectator's camera, or a player who's out of the round and watching someone else.
`SetViewpoint(null)` goes back to its player:

<!-- fragment -->
```csharp
foreach (NetworkClient client in Network.Session!.Clients)
    client.SetViewpoint(arenaCenter);   // everyone sees from the middle while the round is over
```

### Your own rule

With **Custom**, the server asks the object's networked scripts which clients get it. Each script that overrides
`IsRelevantTo` must say yes. `IsInRange(client)` on the Network Object tells you whether the client is within range,
so a rule can add to distance instead of replacing it:

```csharp
using Mantra.Networking;

// On a player prefab whose Network Object has Relevance: Custom.
// Teammates always get each other, wherever they are; others only when they're near.
public class Teammate : NetworkBehaviour
{
    [Synced] public int Team { get; set; }

    protected override bool IsRelevantTo(NetworkClient client)
    {
        bool sameTeam = client.PlayerObject?.GameObject.GetComponent<Teammate>() is { } theirs && theirs.Team == Team;
        return sameTeam || NetworkObject!.IsInRange(client);
    }
}
```

The server asks once a network tick for each client, so keep the rule quick.

### Relevance settings

These are in **Settings > Networking**:

| Setting | Default | What it does |
| --- | --- | --- |
| **Relevance** | On | Send each player only what's relevant to it. Off: every player gets every **Distance** object, near or far. That suits small games, where every player sees the whole map anyway. |
| **Relevance Range (m)** | 400 | The range of Network Objects whose own **Range** is 0. |
| **Grid Cell (m)** | 64 | To find what's near each player quickly, the server sorts objects into squares on the ground. This is how wide a square is. About a third of the usual range works well. |

On a [dedicated server](networking.md#options), `--relevance-range <m>` and `--no-relevance` change them for one run,
and `server.json` takes `Relevance`, `RelevanceRange` and `GridCell`.

## The bandwidth budget

**Bandwidth Budget (KB/s)** is the most the server sends each player a second: 64 KB/s by default, and 0 means no
limit. It holds even when a crowd moves at once, so a player on a slow connection doesn't fall behind.

- **What always goes:** synced values, calls, spawns and objects coming into sight are sent every time, and count
  against the budget first.
- **What can wait:** moving objects fill the rest of the budget. When they don't all fit, they go in this order:
  1. the player's own objects;
  2. the rest, by how near they are, their **Priority**, and how long they've waited.
- **What happens to the rest:** what doesn't fit waits a tick or more, and goes up the order each tick it waits. So
  far objects still move, just less often. When it goes, it carries every change since the player last got it, so
  nothing is lost.
- **Saving up:** budget a player didn't use is kept for the next tick, up to one tick's worth. So the odd busy tick
  fits.

Each Network Object's **Priority** (1 by default, from 0.1 to 10) says how much its movement matters next to other
objects at the same distance. Give something that must move smoothly, such as a ball in a sports game, a higher
Priority. At Priority 2, an object goes about twice as often as one at 1, when the budget is tight. Objects within
10 m of the player all count as near.

Most of the time the budget isn't reached. Each player on the [Network Load Test](#the-network-load-test) gets about
10 KB/s, well under 64. Lower the budget for players on mobile networks (16 to 32 KB/s). The profiler's
`Network.Held` counter shows when the budget holds updates back (see [Measuring a server](#measuring-a-server)).

On a dedicated server, `--bandwidth-budget <KB/s>` changes it for one run, and `server.json` takes `BandwidthBudget`.

## Far objects update less often

A player can't see a far object move as clearly as a near one, so it doesn't need every update:

| Setting | Default | What it does |
| --- | --- | --- |
| **Half Rate Beyond (m)** | 100 | Moving objects farther than this from a player go to it every 2nd network tick. 0: never. |
| **Quarter Rate Beyond (m)** | 200 | Moving objects farther than this go every 4th network tick. 0: never. |

- A player's own objects always go every tick.
- Each update carries every change since the last one that player got. So a far object that turned on a tick in
  between still ends up facing the right way.
- Far objects still move smoothly. Clients show other machines' objects a little in the past, and keep them going at
  their last speed between updates (see [Smooth on every machine](networking.md#smooth-on-every-machine)).

On the Network Load Test, slower updates far away take each player from 16 KB/s to 10 KB/s. `server.json` takes
`HalfRateDistance` and `QuarterRateDistance`.

## Where things were

When a player fires at someone, the player aims at where they saw the target, a little in the past. By the time the
call reaches the server, the target has moved on. To be fair to the shooter, the server can check the shot against
where the target was on the shooter's screen. This is called **lag compensation**.

For shots, the **Network Hitbox** component and `LagCompensation.Raycast` do this for you, against hitboxes on bones
too: see [Lag compensation](networking-prediction.md#lag-compensation). The history below is for your own checks.

To help with this, the server keeps where each **Network Transform** was at each network tick, for **Transform
History (s)** seconds (1 by default; 0 keeps none). `TryGetPastPose(time, out position, out rotation)` gives where it
was at a server time, blended between ticks. A client sends the time it's showing, `Session.Time.InterpolationTime`,
with its call:

```csharp
using System;
using System.Numerics;
using Mantra.Engine;
using Mantra.Networking;

// A player's blaster that hits what the player saw, not where things are by the time the call arrives.
public class FairBlaster : NetworkBehaviour
{
    // The player's own input code calls this.
    public void PullTrigger()
    {
        if (IsOwner && Session is { } session)
            CallOnServer(Fire, Transform.Forward, session.Time.InterpolationTime);
    }

    [ServerRpc]
    private void Fire(Vector3 direction, double shownAt)
    {
        NetworkSession session = Session!;
        // A client could send any time, so don't look further back than half a second.
        shownAt = Math.Max(shownAt, session.Time.Time - 0.5);
        Vector3 from = Transform.Position;

        foreach (NetworkObject other in session.SpawnedObjects)
        {
            if (!other.IsPlayerObject || other == NetworkObject)
                continue;
            if (other.GameObject.GetComponent<NetworkTransform>() is not { } moved)
                continue;
            if (!moved.TryGetPastPose(shownAt, out Vector3 was, out _))
                continue;
            // How close the shot passed to where the other player was.
            float along = Vector3.Dot(was - from, direction);
            if (along > 0 && Vector3.Distance(from + direction * along, was) < 0.5f)
                Debug.Log($"Client {OwnerId} hit client {other.OwnerId}.");
        }
    }
}
```

- **Times:** a time at or after the latest tick gives where the object is now. `TryGetPastPose` returns `false` on a
  client, with the history off, and for a time older than the history keeps.
- **Teleports:** it doesn't blend across a [teleport](networking.md#teleporting). A time before one gives where the
  object was before it.
- **Cost:** a second of history takes about 1.2 KB for each Network Transform. That's 2.5 MB for 2,000 moving objects.

`server.json` takes `TransformHistory`.

## Testing with many players

### The Network Load Test

**Debug > New Network Load Test** makes a scene for trying a server with many players, and opens it:

- A floor a kilometer square, with a landmark in the middle.
- When its server starts, 400 people who walk about (**Range** 150 m) and 1,600 crates that change color now and then
  (**Range** 100 m), spread over the square.
- A player prefab that walks from place to place by itself, or with WASD or the arrow keys. It's a
  [predicted](networking-prediction.md) character with a [hitbox](networking-prediction.md#network-hitbox). Each
  player's camera follows it.

**Debug > New Network Load Test (12 km)** makes a bigger one, with the same prefabs:

- 12 x 12 km of hills instead of the floor, 1 m between samples. They're made once, the first time you choose the menu
  item (about half a minute), and saved as `Assets/Network Load Test/Network Load Test 12 km.terrain` (about 420 MB).
  Every machine [streams](../components/terrain-streaming.md) them from that file, so a server and each player only
  keep the part around them.
- 1,000 people and 4,000 crates on the ground, spread over the whole square. Players walk on the hills.
- Each player's camera has a [Floating Origin](../components/floating-origin.md), so positions stay precise to the
  edges of the map.

Like the [Network Test](networking.md#the-network-test), its scene is saved in `Assets/Scenes` and its prefabs in
`Assets/Network Load Test`, only while it's open: they (and the 12 km test's hills) are deleted when it closes. The **Network Load Test** component on its Network Manager sets the size of the square and
how many people and crates there are. Press **Play** with a few players to walk about in it, or add bots.

### Bots

Bots are light test players. Many of them run in one program, so one computer can fill a server:

```text
./MyGame --headless --net-bots 64 --connect 127.0.0.1
```

- **What they do:** each bot joins the server like a player and keeps track of what the server tells it. It doesn't
  run your game's scripts or draw anything. So bots test the server and the network, not the client's own scripts.
- **How they move:** each bot walks its player from place to place, if the [Player Prefab](networking.md#players) has
  a Network Transform with **Owner** authority, or a [predicted script](networking-prediction.md#bots) that says what
  a bot's input looks like. A bot goes up to 250 m from where it starts (`--net-bot-range <m>` changes this), at 5 m/s,
  or slower when the player's **Max Speed** is lower. When it can't get somewhere (a wall, a cliff), it picks another
  place. Otherwise bots stand where the server puts them.
- **What they report:** every 10 seconds, and when they stop, the log says how they're doing:

  ```text
  Networking: bots: 64 of 64 in the game. Each receives 10.0 KB/s (1.3 to 15.6) and sends 0.6 KB/s, and knows 92 objects (8 to 129) and hears 710 moves a second.
  ```

- **When they stop:** they quit when the server stops. They join with the game's **Game Name**, version and password,
  as a player would.

To measure a server with 64 players on one computer:

1. Start the server, in the [server build](networking.md#making-one)'s folder: `./MyGame --max-players 80`.
2. Start the bots in a second terminal: `./MyGame --headless --net-bots 64 --connect 127.0.0.1`.
3. Join yourself to look around: in the editor, choose **Networking Off**, press **Play**, then
   **Networking > Start Client**.

The bots share the computer with the server, so on a small machine they take some of its time.

## Measuring a server

The profiler has a **Networking** category. A server records it like any other part of the game, so
`--profile-run` measures it (see [Profiling a built game](../editor/building.md#profiling-a-built-game)):

```text
./MyGame --max-players 80 --profile-run 1800 --profile-warmup 900
```

| Marker | What it times |
| --- | --- |
| `Network.Receive` | Reading what arrived. |
| `Network.Relevance` | On a server: working out what each client gets. |
| `Network.Send` | Writing and sending each network tick. |
| `Network.Interpolate` | On a client: placing other machines' objects between the states that arrived. |
| `Network.Bots` | Running [bots](#bots). |
| `Network.LagCompensation` | On a server: keeping [hitboxes](networking-prediction.md#network-hitbox)' past, and checking shots against them. |

| Counter | What it counts |
| --- | --- |
| `Network.TickWork` | Milliseconds of networking work in the last network tick, all of it. This is the number to watch on a server. |
| `Network.Clients`, `Network.Objects` | Clients joined, and networked objects. |
| `Network.Sent`, `Network.Received` | Kilobytes a second, all clients added up. |
| `Network.SentPerClient` | Kilobytes a second each client gets, on average. |
| `Network.InSight` | On a server: how many objects each client has, on average. |
| `Network.Held` | On a server: updates the [bandwidth budget](#the-bandwidth-budget) held back at the last tick, all clients added up. |
| `Network.BotsJoined`, `Network.BotReceived` | Bots in the game, and what each receives in kilobytes a second. |

In the editor, the Game view's **Stats** also counts the **Network objects** this machine has. On a client, that's
only the ones relevant to it.

## Sizing a server

These are from the Network Load Test on a 4-core cloud machine. The server, the bots and one more player all ran on
the same machine, at 30 ticks a second, with 2,000 objects and the default settings:

| Players | Networking time per tick | Each player receives | The server sends in all | Objects each player has |
| --- | --- | --- | --- | --- |
| 4 | 0.3 ms | 9 KB/s | 44 KB/s | 84 |
| 16 | 0.5 ms | 8.5 KB/s | 140 KB/s | 83 |
| 64 | 1.2 ms | 10 KB/s | 650 KB/s (5 Mbit/s) | 94 |
| 128 | 2.1 ms | 13 KB/s | 1.7 MB/s (14 Mbit/s) | 116 |

A tick lasts 33 ms at 30 ticks a second, so even with 128 players, networking took about 6% of each tick. The rest
is free for your game's own scripts and physics. Players get more as they crowd together, because each sees more of the
others.

Starting points for other games:

| Game | Players | Try |
| --- | --- | --- |
| Small, one arena | 2 to 8 | Turn **Relevance** off: everyone sees everything anyway. Raise **Tick Rate** to 60 for a fast game. |
| Medium | 16 to 32 | The defaults. |
| Large world, about a square kilometer | 64 | The defaults. Give each kind of object its own **Range**: people from far away, small things only up close. |
| Very large | 128 or more | **Tick Rate** 20, smaller ranges, and a **Bandwidth Budget** of 32. Check the host's upload speed: the server sends about 13 KB/s for each player. |

### A 12 km world with 48 players

The 12 km Network Load Test, with 48 bots driving [predicted](networking-prediction.md) characters over the hills,
5,000 objects, and the same machine and settings:

| | Result |
| --- | --- |
| Networking time per tick | 1.3 to 1.5 ms |
| Moving the 48 characters | about 0.45 ms a physics step |
| Each player receives | about 3 KB/s (spread out, each has about 2 objects in sight) |
| Each player sends | 1.2 to 1.5 KB/s |
| Server memory | about 1.1 GB; about 560 MB with only the 48 players |
| Server start | under a second |

The hills are 146 million height samples, 1 m apart, [streamed](../components/terrain-streaming.md) from a 418 MB
file. The server keeps only the tiles near players and moving things: about 550 tiles (175 MB) for 48 players spread
over the map, and about 1,000 tiles (325 MB) with the 1,000 walkers too. Collision is built only within 160 m of each
character, which costs about 0.1 ms a frame. Kept whole, the same hills take 1.3 GB plus their collision, and a server
generating them took 31 s to start and 1.7 GB of memory.

A 16 x 16 km world (1 m, a 757 MB file) runs the same way: with 48 players the server kept the same 175 MB of tiles.

A dedicated server keeps its origin at zero: centred on it, a 16 km map is at most 8 km away, where positions are
still precise to better than a millimeter. Each player's [Floating Origin](../components/floating-origin.md) follows
their own camera; see [Multiplayer](../components/floating-origin.md#multiplayer).

Every game is different, so measure your own with [bots](#bots) before choosing a host.
