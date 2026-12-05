# Projects and bringing in files

A Mantra project is a folder with an `Assets` folder (your scenes, models, textures, scripts and other assets) and a
`ProjectSettings` folder (input actions, graphics, physics and the other project settings). The editor opens the
project you used last.

## Opening a project

Choose **File > Open Project...**. Your system's own folder browser opens: the Explorer dialog on Windows, and your
desktop's file picker on Linux. Go to the project's folder (the one that holds `Assets` and `ProjectSettings`) and
click **Open**. The browser starts in the folder that holds the current project, so another project next to it is one
click away.

If the scene has unsaved changes, the editor asks whether to save them first. A folder that isn't a Mantra project is
not opened, and the editor says why.

## Which scene opens with a project

A project opens with the scene you had open last time, along with any scenes you had open alongside it. Saving a scene
or opening one counts; starting a new, unsaved scene doesn't, so the last saved scene still opens next time.

This is remembered for you alone, on your computer, in the project's `Library/LastScene.json` (never in the scene files
or `ProjectSettings`, so it doesn't change anything for others working on the project). Scenes are remembered by their
asset ID, so a scene you rename in the **Assets** panel still opens.

When nothing is remembered, for example in a project you just copied or cloned without its `Library` folder, the editor
opens the scene in `Assets/Scenes` that was saved most recently. A project with no saved scenes opens a new, unsaved
scene.

## Making a new project

Choose **File > New Project...** and fill in:

| Field | What it is |
| --- | --- |
| **Name** | The project's name. The project is made in a new folder with this name. |
| **Location** | The folder the project's folder goes in. Click **Browse...** to choose it with the system's folder browser, or type it. |

**Create** stays greyed out, with the reason shown, while the name can't be used or a non-empty folder with that name is
already there.

## Importing files

To copy files from elsewhere on your computer into the project, either:

- drag them from your file manager onto a folder in the **Assets** panel (or onto the Scene view or Hierarchy, for a
  model), or
- right-click in the **Assets** panel, choose **Import Files...**, and pick one or more files in the system's file
  browser. They are copied into the folder you right-clicked, or the folder the panel shows.

The next **Import Files...** starts in the folder you last imported from.

## On Linux: which file browser opens

On Linux the editor asks the desktop for its file picker through the *XDG desktop portal*, so GNOME, KDE and most other
desktops show their own. Most desktop installs already have it. When no portal is running, the editor uses
[zenity](https://help.gnome.org/users/zenity/stable/) instead.

On a minimal system with neither (for example a bare window manager), no file browser can open. Then:

- **Open Project...** asks for the project's folder as a path you type, and the status bar says why.
- **Browse...** buttons leave the path to be typed in their field.
- **Import Files...** suggests dropping the files on the Assets panel instead.

To get the file browser, install `xdg-desktop-portal` with the portal for your desktop (such as
`xdg-desktop-portal-gtk` or `xdg-desktop-portal-kde`), or install `zenity`.
