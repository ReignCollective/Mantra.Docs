# Playing your game in the editor

The three buttons at the top middle of the editor window run the open scenes as a game, right inside the editor.
Hold the pointer over a button to see its name.

| Button | What it does |
| --- | --- |
| Play (triangle) | Starts the game. It stays highlighted while the game runs. |
| Pause (two bars) | Freezes the game and keeps it where it is. Click again to carry on. |
| Stop (square) | Ends the game and puts the scenes back the way they were before Play. |

The game runs in the **Game** view. Changes you make while playing are thrown away at Stop, so you can experiment
freely.

## Knowing you are playing

While the game runs, the gaps around and between the panels turn blue, and a line beside the buttons reads
**Playing: changes go back on Stop**. It is easy to start tuning a light while playing and forget; the tint is there
so you notice before the values are lost. **Settings > Editor > Play Mode** turns the tint off or changes its color.

## Keeping values after Stop

Some values are easiest to tune while the game runs: a light, the fog, a camera's exposure, how fast something moves.
To keep them when you press Stop:

- **One component:** open its menu (the three dots on its header in the Properties panel) and choose **Keep Values
  After Stop**. At Stop its values are written into the scene you are editing. Choose it again to change your mind.
- **Scene lighting and fog:** tick **Keep after Stop** at the top of the **Scene Lighting** panel.
- **Anything, later:** choose **Copy Component** on its menu, press Stop, then **Paste Component Values** on the same
  component. The copy is on the clipboard, so it survives Stop (see [Copying and pasting](copy-paste.md)).

The banner counts what will be kept. Kept values are an ordinary edit: the scene shows unsaved changes, and
**Edit > Undo** puts the old values back. Objects that were made while playing have nothing to go back to, so they
cannot be kept.

## Where the keyboard goes

The dropdown in the Game view's toolbar decides what happens to the keyboard when you press Play:

- **Focus on Play** (the default): the Game view comes to the front, and opens if it was closed, and the game gets
  your keys straight away. Editor shortcuts stay out of the way while the Game view has the keyboard.
- **Play Unfocused**: the keyboard stays where it was, and the panel showing in front stays in front. Click the Game
  view when you want the game to get your keys.

## Maximize on Play

**Maximize on Play** in the Game view's toolbar turns it on or off. When it is on (highlighted), Play makes the Game
view fill the editor window, and Stop puts the layout back. It sits in the toolbar, not over the game, so it is never
in the way of the game's own corner or in a screenshot.

Any panel can also be maximized by hand from its tab's right-click menu.
