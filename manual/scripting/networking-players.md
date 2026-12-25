# Networking: who a player is

A server knows its players when they come back. Each player has a **player ID** that stays the same every time they join,
on every server of your game, so you can save a character under it, keep a ban list, or give someone admin rights.

Players don't sign in or make an account, and you don't have to set anything up. The first time a player joins a server,
their game makes a secret key and keeps it in a file. Joining proves to the server that the player holds that key, and the
player ID is the key's fingerprint.

## Saving a character

```csharp
using System.IO;
using System.Text.Json;
using Mantra.Engine;
using Mantra.Networking;

// On the server: every player's coins are there again the next time they join.
public class CharacterSaves : Component
{
    private class Character
    {
        public int Coins { get; set; }
    }

    private readonly Dictionary<PlayerId, Character> _characters = new();

    private static string FileOf(PlayerId player) => Path.Combine(Application.UserDataFolder, "Characters", $"{player}.json");

    public void Host()
    {
        Directory.CreateDirectory(Path.Combine(Application.UserDataFolder, "Characters"));
        NetworkSession server = Network.StartServer();

        server.ClientJoined += client =>
        {
            string file = FileOf(client.PlayerId);
            _characters[client.PlayerId] = File.Exists(file)
                ? JsonSerializer.Deserialize<Character>(File.ReadAllText(file))!
                : new Character();
        };

        server.ClientLeft += (client, info) =>
        {
            Save(client.PlayerId);
            _characters.Remove(client.PlayerId);
        };
    }

    private void Save(PlayerId player)
    {
        if (!_characters.TryGetValue(player, out Character? character))
            return;

        // Beside the old save first, so a full disk or a crash halfway can't spoil it.
        string file = FileOf(player);
        File.WriteAllText(file + ".new", JsonSerializer.Serialize(character));
        File.Move(file + ".new", file, overwrite: true);
    }
}
```

`ClientLeft` doesn't run for players who are still there when the server stops, so save them all in `Stopped` too, and
every few minutes in case the server crashes.

By the time `ClientLeft` runs, the player's object is gone and `client.PlayerObject` is null. To save where a player was, keep
it in the character while they play. The example is for one connection per player, so not for **Same Player: Allow**.

| Member | What it is |
| --- | --- |
| `client.PlayerId` | On a server: who a client is. A host's own player has one too. |
| `request.PlayerId` | The same in `ClientJoining`, to turn somebody away before they are in. |
| `session.LocalPlayerId` | On a client or host: its own player's. On a dedicated server, `PlayerId.None`. |
| `PlayerIdentity.Id` | The same, also without a session, for a menu. |

A player ID looks like `key-bbg7dk0x2ng8v67y4k8sep3ppx3bm84s`. Its text is safe as a file name, and `PlayerId.Parse` reads
it back. The server writes it in its log when a player joins.

An ID isn't a secret: nobody can join as a player by knowing it. Other players' games don't get it unless your game sends it.

## The recovery code

The key is in `player.key`, in [Application.UserDataFolder](application.md). Updating or reinstalling the game doesn't touch
it. But if the file is gone, because of a new computer or a wiped disk, the player is a stranger to every server.

A **recovery code** brings them back. It is 30 letters and digits, such as `04106-1050R-3GG28-A1C60-T3GF2-0KMMS`, and makes the
same key again on any computer. One code covers every server. Show it to new players, and ask them to write it down:

```csharp
using Mantra.Engine;
using Mantra.Networking;

public class RecoveryCodeMenu : Component
{
    // The text to show once a player has joined a server, or null.
    public string? Message { get; private set; }

    public void Join(string address)
    {
        NetworkSession session = Network.StartClient(address);
        session.Connected += () =>
        {
            if (PlayerIdentity.IsNew)
                Message = "Write down this code. It brings your character back on another computer:\n" + PlayerIdentity.RecoveryCode;
        };
    }

    // The settings menu's "I have a code" button.
    public void Restore(string typed)
    {
        try
        {
            PlayerIdentity.Restore(typed);
            Message = "Welcome back! Join a server to play your character.";
        }
        catch (Exception e) when (e is FormatException or NetworkException)
        {
            Message = e.Message;   // What is wrong with the code, or why the key couldn't be saved.
        }
    }
}
```

- `PlayerIdentity.IsNew` is true when the key was made since the game was started. A player who quits before writing the
  code down isn't new the next time, so also show the code in your settings menu, when they ask for it.
- `PlayerIdentity.Restore` counts from the next time the player joins. A copy of the key they had before is kept in a file
  beside the new one. Capitals, spaces and dashes don't matter, and it notices typing mistakes. `PlayerIdentity.IsRecoveryCode`
  checks a code without using it.
- **Whoever has the code can play as that player.** Treat it like a password: don't log it, don't send it to a server, and
  don't leave it on screen, where a stream could show it.

If a player lost both the file and the code, the character is still on the server. Its owner can rename the save to the
player's new ID.

## The same player twice

**Same Player** (Settings > Networking, or `NetworkOptions.SamePlayer`) says what a server does when somebody joins who is
already playing on it:

| Choice | What happens |
| --- | --- |
| **Replace** | The new connection takes the old one's place. The old one stops with `Kicked`: *You joined from somewhere else.* After a crash, a player can come straight back. |
| **Refuse** | The new one is turned away: *You are already playing on this server.* After a crash, a player has to wait until the server notices, up to the **Timeout**. |
| **Allow** | Both play, with the same `PlayerId`. |

With **Replace**, `ClientLeft` runs for the old connection before `ClientJoining` runs for the new one, so a character is
saved before it is loaded again. A host's own player is never replaced.

## Several players on one computer

Copies of the game on one computer, for the same user, share the file and so are the same player. In the editor, each player
window has a key of its own, the same one every time: Player 2 is the same Player 2 after the next **Play**. In the editor
the keys are in the project's `Library/UserData`.

To try a built game with more players, or to let two people share a computer, start it with `--profile <name>`:

```
./MyGame --connect 127.0.0.1 --profile anna
```

[Bots](networking-large-worlds.md) are new players every time.

## What it doesn't do

- **It doesn't stop somebody from having several IDs.** A new key costs nothing, so a banned player can come back as someone
  new. For a server among friends, a password or a list of allowed IDs works better than a ban list.
- **It doesn't say who somebody is.** It only says that they are the same player as before.
- **It doesn't protect a player's computer.** Whoever can read their files can copy the key.
