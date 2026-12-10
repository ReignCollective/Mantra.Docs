# Playing your game in the editor

The three buttons at the top middle of the editor window run the open scenes as a game, right inside the editor.
Hold the pointer over a button to see its name.

| Button | What it does |
| --- | --- |
| Play (triangle) | Starts the game. It stays highlighted while the game runs. |
| Pause (two bars) | Freezes the game and keeps it where it is. Click again to carry on. |
| Stop (square) | Ends the game and puts the scenes back the way they were before Play. |

The game runs in the **Game** view. Changes you make while playing are thrown away at Stop, so you can experiment
freely, and you can undo them while you play (see [Undo while playing](#undo-while-playing)).

## Knowing you are playing

While the game runs, the gaps around and between the panels turn blue. It is easy to start tuning a light while
playing and forget; the tint is there so you notice before the values are lost.

Each time you change the scene while playing (a value in Properties, a move in the Scene view, an Undo), a line beside
the Stop button reads **Playing: changes go back on Stop** for a few seconds, then fades, the same way status bar
messages do. Pressing **Ctrl+S** while playing shows **Can't save while playing: press Stop first** in the same place,
since the scene can only be saved once the game has stopped.

**Settings > Editor > Play Mode** sets the tint:

- **Always Tint While Playing** on (the default): the tint stays for as long as the game runs.
- **Always Tint While Playing** off: the tint shows only for a moment when you change the scene while playing, or press
  Ctrl+S, and fades with the line beside Stop.
- **Tint Color** changes its color.

## Undo while playing

**Edit > Undo** (Ctrl+Z) and **Edit > Redo** (Ctrl+Y or Ctrl+Shift+Z) work while the game runs. Edits made while
playing get an undo history of their own, which starts empty at Play: Undo takes back only what you changed since
Play, in the running game, and never reaches the edits you made before it.

At Stop the play history is thrown away with the rest of the play changes, and the history from before Play is back
exactly as you left it, so the next Undo takes back your last edit from before Play.

- **Asset edits stay.** Materials and other asset files are not part of the play copy, so a change to one made while
  playing is still there after Stop. Those steps (the ones you did not undo while playing) move into the history from
  before Play, so you can still undo them after Stop.
- **The game keeps its keys.** While the Game view has focus, Ctrl+Z goes to the game, not to Undo. Click another
  panel first, or use the Edit menu.
- **Scripts change things too.** Undo puts back the value you edited, but a script that sets it every frame will set
  it again at once.
- Terrain sculpting, painting and foliage are not available while playing, as before.

## Keeping values after Stop

Some values are easiest to tune while the game runs: a light, the fog, a camera's exposure, how fast something moves.
To keep them when you press Stop:

- **One component:** open its menu (the three dots on its header in the Properties panel) and choose **Keep Values
  After Stop**. At Stop its values are written into the scene you are editing. Choose it again to change your mind.
- **Scene lighting and fog:** tick **Keep after Stop** at the top of the **Scene Lighting** panel.
- **Anything, later:** choose **Copy Component** on its menu, press Stop, then **Paste Component Values** on the same
  component. The copy is on the clipboard, so it survives Stop (see [Copying and pasting](copy-paste.md)).

The line beside Stop counts what will be kept. Kept values are an ordinary edit: the scene shows unsaved changes, and
**Edit > Undo** puts the old values back. Objects that were made while playing have nothing to go back to, so they
cannot be kept.

## Where input goes

While you play in the editor, the game only gets input while the Game view has focus: its tab is the one showing, it
is the panel you clicked last, and the editor window is in front. Then the keyboard, the mouse and the gamepad are all
the game's, and editor shortcuts stay out of the way.

- **Click another panel** (or its tab, or another window) to take input away from the game. The game sees every key
  and button come up and the gamepad's sticks go back to rest, so the player stops walking and the camera stops
  turning while you use the Properties panel or the Hierarchy.
- **Press Escape** while the game has locked or hidden the cursor to do the same without clicking anything: the
  cursor comes back and the mouse is yours. The game still gets that Escape press, so a pause menu that opens on Escape
  works as in a build. While the cursor is free, Escape is just a key for the game.
- **Click the Game view** to give input back to the game. That click only gives focus: the game does not see it, so
  clicking back in never fires a shot or presses a button in the game's menu.

The dropdown in the Game view's toolbar decides where focus goes when you press Play:

- **Focus on Play** (the default): the Game view comes to the front, and opens if it was closed, and the game gets
  your input straight away.
- **Play Unfocused**: focus stays where it was, and the panel showing in front stays in front. The game gets no
  keyboard, mouse or gamepad until you click the Game view.

A built game is not affected: it gets input whenever its window has focus.

## Maximize on Play

**Maximize on Play** in the Game view's toolbar turns it on or off. When it is on (highlighted), Play makes the Game
view fill the editor window, and Stop puts the layout back. It sits in the toolbar, not over the game, so it is never
in the way of the game's own corner or in a screenshot.

Any panel can also be maximized by hand from its tab's right-click menu.
