# Hosting and finding games

A [networked game](networking.md) needs a server. It can be a [dedicated server](networking.md#dedicated-servers), a
copy of the game with no window that nobody plays on. Or one player's game can be the server while that player plays:
a **host**. Friends then join the host, and nobody needs a machine of their own for the server. This page covers:

- [Hosting a game](#hosting-a-game): starting a host, and what it means for your scripts.
- [Finding games on the local network](#finding-games-on-the-local-network): players see the games on their network
  and pick one, without typing an address.
- [Host or dedicated server?](#host-or-dedicated-server), to help you choose.

## Hosting a game

`Network.StartHost()` starts a host in the world of the script that calls it, with the project's Networking settings.
It listens for players like a server does, on the project's **Port**. Its own player joins at once, as client 1, and
gets the **Player Prefab** like any other player. Other players join it with `Network.StartClient(address)`, as they
would join a server.

```csharp
using Mantra.Engine;
using Mantra.Networking;

// A main menu's buttons: Host plays and lets friends join; Join joins a friend's game.
public class FriendsMenu : Component
{
    public string Address { get; set; } = "192.168.1.20";

    public void Host()
    {
        NetworkSession host = Network.StartHost();
        host.ClientJoined += client => Debug.Log(client.IsHost ? "You're in." : $"{client} joined your game.");
    }

    public void Join()
    {
        NetworkSession session = Network.StartClient(Address);
        session.Stopped += info => Debug.Log(info.Message);   // "The host stopped." when the host quits
    }
}
```

The **Network Manager**'s `StartHost()` does the same, and a built game started with `--host` hosts as its start scene
begins playing.

### Scripts on a host

A host is a server and a client at once, so code written for a dedicated server and its players works on it as it
is:

| On a host | What it is |
| --- | --- |
| `IsServer`, `IsClient` | Both `true`. Server code runs, and so does code that shows things to the player. |
| `IsHost` | `true` (on `Network`, `NetworkSession` and every Network Behaviour). |
| `LocalClientId`, `LocalPlayer` | Its own player's id (1) and player object. |
| `Clients`, `HostClient` | `Clients` holds the host's own player first, then the others. `HostClient` is the host's own; its `IsHost` is `true` and its `Address` is "this machine". It can't be kicked. |
| `IsOwner` | `true` for objects its own player owns. |
| Calls to clients | `CallOnClients` also runs on the host, for its own player. `CallOnOwner` and `CallOnClient` run on the host when they're meant for its player. |
| Calls to the server | `CallOnServer` from the host runs at once. Its `RpcInfo` says it came from the host's player, so `Sender` checks work. |
| Synced values | `OnSyncedChanged` runs on the host too, at the start of the next frame. |
| When it stops | Its players are told *The host stopped.* |

One thing to watch: server code and client code both run in the host's game. If the server plays a sound when a shot
hits, and a call to clients plays it too, the host hears it twice. Play effects in the client code only.

The Game view's **Stats** say `Host (client 1), 2 clients` on a host.

### Movement on a host

Objects the server moves look the same on a host as on a server. Objects other players move themselves (a
[Network Transform](networking.md#players-that-move-themselves) with **Owner** authority) arrive in steps, one for each
network tick. A client blends between them, a little in the past, so they move smoothly. A host does the same: other
players move smoothly on its screen, a little behind (the **Interpolation** setting), even a player with a slow
connection.

The rest of the game still uses where each player last put its object. That position goes on to the other players
at once, and it's what the [Transform History](networking-large-worlds.md#where-things-were) keeps. A host's server code
can read it with `TryGetPastPose` at the current time:

<!-- fragment -->
```csharp
NetworkTransform target = player.GetComponent<NetworkTransform>()!;
if (target.TryGetPastPose(Network.Session!.Time.Time, out Vector3 position, out Quaternion rotation))
    Debug.Log($"The latest position its owner sent: {position}");
```

### Trying it in the editor

In the Game view, choose **Play As > Play as Host** and press **Play**. The editor is the host and player 1, and a
window opens for each other player (**Players**). Or press **Play** with **Networking Off** and choose
**Networking > Start Host**. See [Trying it in the editor](networking.md#trying-it-in-the-editor).

## Finding games on the local network

Servers and hosts answer players who search their local network (LAN), so players can see the games around them and
pick one. Only games with the same **Game Name** answer.

`Network.SearchLan()` starts a search and returns a `LanSearch`. Its `Games` list fills as games answer, and stays up
to date while the search runs: it asks again every second, and forgets a game that stops answering.

```csharp
using Mantra.Engine;
using Mantra.Networking;

// A list of the games on the local network. Join(game) joins one; Close() stops looking.
public class GameBrowser : Component
{
    private LanSearch? _search;

    protected override void Start()
    {
        _search = Network.SearchLan();
        _search.Found += game => Debug.Log($"Found {game}");
        _search.Changed += game => Debug.Log($"{game.Name} now has {game.Players} of {game.MaxPlayers} players.");
        _search.Lost += game => Debug.Log($"{game.Name} is gone.");
    }

    public void Join(LanGame game)
    {
        if (!game.CanJoin)
        {
            Debug.Log(game.IsFull ? "That game is full." : $"That game runs version {game.GameVersion}.");
            return;
        }

        Close();
        Network.StartClient(game.Address);
    }

    public void Close() => _search?.Stop();

    protected override void OnDestroy() => Close();
}
```

| `LanSearch` | What it is |
| --- | --- |
| `Games` | The games found, oldest first. |
| `Found`, `Changed`, `Lost` | A game answered for the first time; answered with something new (players, info); stopped answering. |
| `Refresh()` | Ask again now. |
| `Stop()` | Stop searching. It also stops when its world stops playing. |

| `LanGame` | What it is |
| --- | --- |
| `Address` | Where to join it: pass it to `Network.StartClient`. |
| `Name` | Its name: the server's `ServerName`, or its computer's name. |
| `Info` | A line the game sets, such as the map and the mode. Often empty. |
| `Players`, `MaxPlayers`, `IsFull` | How many are playing (a host's own player counts), and how many it lets in. |
| `HasPassword` | It asks for a password. Set `Password` in the options you pass to `StartClient`. |
| `IsHost` | A player's game (`true`) or a dedicated server (`false`). |
| `GameVersion`, `SameVersion` | The version of the game it runs, and whether it's yours. Another version would refuse you. |
| `CanJoin` | The same version, and not full. |
| `Ping` | Milliseconds from asking to hearing back. |

### Naming a game

A server or host is listed under its computer's name. To give it another, set `ServerName` in its options. Its
`ServerInfo` is a line players see beside the name. Set it whenever it changes:

```csharp
using Mantra.Engine;
using Mantra.Networking;

// Hosts a game named after the player, and keeps its line up to date.
public class NamedHost : Component
{
    public string PlayerName { get; set; } = "Sam";

    public void Host(string map)
    {
        NetworkOptions options = NetworkOptions.FromSettings();
        options.ServerName = $"{PlayerName}'s game";
        NetworkSession host = Network.StartHost(options);
        host.ServerInfo = $"{map}, waiting for players";
    }

    public void RoundStarted(string map)
    {
        if (Network.Session is { IsServer: true } server)
            server.ServerInfo = $"{map}, round in progress";
    }
}
```

A name is cut at 96 bytes and the info at 256 bytes (UTF-8).

### In the editor

While the game plays with no session, **Networking > Join LAN Game** joins the first game of the project that answers
within 3 seconds. A game of another version is listed in the Console, and skipped.

### Settings and built games

| Setting (Settings > Networking) | Default | What it does |
| --- | --- | --- |
| **LAN Discovery** | On | Servers and hosts answer players searching the local network. |
| **LAN Port** | 7776 | The UDP port searches use. Servers and players must use the same one, and it must differ from **Port**. |

A built game takes `--server-name <text>`, `--no-lan` (don't answer searches) and `--lan-port <n>`, and its
[server.json](networking.md#serverjson) takes `"ServerName"`, `"LanDiscovery"` and `"LanPort"`.

### What it can't find

- **Games beyond the local network.** Searches don't cross routers, so a friend's game over the internet isn't
  listed. Join it by its address instead. A host at home also has to forward its **Port** (UDP) on its router, until
  Mantra can [relay games](not-yet.md).
- **Games behind a firewall.** A computer's firewall may need to allow the game's UDP **Port** and **LAN Port**.

## Host or dedicated server?

| | Host | Dedicated server |
| --- | --- | --- |
| Costs | Nothing: a player's computer runs it. | A computer (or a rented server) that stays on. |
| When it stops | When the host quits, the game ends for everyone. | It keeps running as players come and go. |
| Fairness | The host's own player has no lag. | Every player has their own connection's lag. |
| Size | A few players: the host's connection carries everyone. | Many players and big worlds (see [Large worlds and many players](networking-large-worlds.md)). |

Both run the same game code, so a game can offer both: a **Host** button for friends, and dedicated servers for
public games.
