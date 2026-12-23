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
| Input | The arrow beside **+ Binding** puts back the bindings of one of Mantra's own actions, such as Jump. **Reset All** brings back Mantra's actions and removes the ones you added. |
| Sorting Layers | **Reset All** removes every layer but Default. What was in them is drawn in Default. |
| Plugins | **Reset All** turns every plugin off for this project. |

Resetting while the game plays works like any other change on the page: what applies at once is seen at once, and the rest
waits for the next Play.
