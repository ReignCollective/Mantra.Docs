# Pulling changes from git

When your project is in a git repository, two buttons show at the top right of the editor, after the scene's name: a
small one that chooses a branch, and one that gets new commits.

- **Gray Fetch:** you have everything there is. Clicking it looks for new commits now, without changing your project.
- **Blue Pull:** the server has something new. The number says how many commits, and the tooltip lists them. Click it to
  get them.

The project's folder can be the repository itself or a folder inside it. The editor uses the **git** program on your
computer, with the sign-in it already has, so if `git pull` works in a terminal without asking for a password, the button
works too.

## Choosing a branch

Click the branch button and pick a branch, or type to search. Nothing in your project changes yet: **Pull** turns blue,
and clicking it switches the project to that branch with its newest commits. To go back, pick the branch you came from
and pull again.

## Your own work is safe

Pull never overwrites your work:

- **Unsaved scenes:** the editor asks whether to save them first. With **Don't Save**, a scene the pull changes is read
  again from its new file, without your edits.
- **Files you changed and didn't commit** stay as they are. If the pull would have to overwrite one, nothing is pulled and
  the editor names the files. Commit them, or undo your changes to them, in your git program, then pull again.
- **Commits you haven't pushed** are merged with the new ones. If both change the same parts of a file, nothing is pulled
  and the editor names the files, for you to merge in your git program.

The editor only pulls. To commit, push or look at the history, use your git program.

## What happens after a pull

Textures, materials, models and scripts that changed are read again by themselves. If the pull changed a scene you have
open or the project's settings, the editor opens the project again in place, which also clears the undo history. If it
changed the project's plugins, the editor offers to restart.

You can't pull while the game plays, or while light bakes or a build runs.

## How often it looks

The editor looks for new commits every 3 minutes, and when you come back to its window from another program. It doesn't look
while the game plays. **Settings > Editor > Git > Check Every (min)** changes the time; with 0 it only looks when the project
opens or its branch changes, and when you click **Fetch**.

If it can't reach the server, the button's tooltip says why.
