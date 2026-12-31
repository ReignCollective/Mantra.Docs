# The Settings panel

**File > Settings** holds the editor's own settings and the project's. Pick a page on the left. Changes are saved as you
make them; hover a section's title to see where: for you on this computer, or with the project.

## Going back to the defaults

A setting that isn't at its default has a small round arrow before its field. Click it to put that one setting back.
Hover the arrow to see what the default is. Settings that are at their default show no arrow, so you can also see at a
glance what a project has changed.

**Reset All**, at the top of each page, puts everything on that page back to Mantra's defaults. It lists what will change
and asks first, because settings have no undo. It's greyed out when there's nothing to reset.

A few pages hold lists instead of single settings:

| Page | What resetting does |
| --- | --- |
| Physics | The arrow beside **Collision Matrix** makes every pair of layers collide again. **Reset All** also clears the names of the layers you added. |
| Input | The arrow beside the name of one of Mantra's own actions, such as Jump, puts back its controls. **Reset All** brings back Mantra's actions and removes the ones you added. |
| Sorting Layers | **Reset All** removes every layer but Default. What was in them is drawn in Default. |
| Plugins | **Reset All** turns every plugin off for this project. |

Resetting while the game plays works like any other change on the page: what applies at once is seen at once, and the rest
waits for the next Play.

## How often the editor draws

While you aren't playing, the editor draws at your monitor's refresh rate. When you switch to another program it slows down
to 10 frames a second, so an editor left open doesn't keep the graphics card (and its fans) busy. Click back into it, or just
move the pointer over it, and it's at full speed again. Minimized, it draws nothing.

It stays at full speed without the focus while the game plays or is paused, and while it bakes light, builds a game or opens
a scene.

**Settings > Editor > Frame Rate** changes this:

- **Unfocused Cap** turns the slowdown on or off. Turn it off if you watch moving water or clouds in the Scene view while
  you work in another window.
- **Cap (fps)** below it is how often the editor draws then (1 to 60).
- **Frame Rate Cap** limits the editor while vsync is off, which only happens while a game plays.
