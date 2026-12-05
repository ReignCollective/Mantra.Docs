# Interface size and high-DPI displays

The editor draws itself at the size your display asks for. On a laptop set to 150%, or a Retina display, every panel,
label and icon is 1.5 or 2 times as many pixels, so it is the same size to your eye as on a 100% display, and it stays
sharp: text and icons are drawn for the real pixel size, and borders and edges land on whole pixels, also at in-between
settings such as 125% and 175%.

Each window follows the display it is on. Drag a torn-off panel's window to a monitor with another setting and it
redraws at that monitor's size straight away. Changing the setting in your desktop's display options works the same.

## Making the interface bigger or smaller

On top of the display's own setting, you can zoom the whole interface:

| Keys | What they do |
| --- | --- |
| Ctrl+= | Zoom in one step (110%, 125%, 150%, 175%, 200%) |
| Ctrl+- | Zoom out one step (down to 75%) |
| Ctrl+0 | Back to 100% |

On macOS use Cmd instead of Ctrl. The keys do nothing while the Game view has the keyboard during Play, so your game
can use them.

The same setting is in **File > Settings > Editor > Interface**:

- **UI Zoom** is the zoom above.
- **Text Size** makes only the text bigger (up to 150%), and leaves everything else as it is.

Both are saved for you on this computer, like the editor's other settings.

## The Scene and Game views

The Scene view renders at the full resolution of the screen area it covers, so a scene on a 4K monitor at 200% is as
sharp as the monitor allows. Its handles (move, rotate, scale, the rect tool, collider dots) keep the same size on
screen at every setting, and they are as easy to grab.

The Game view also renders at full resolution. What your game sees does not change with the editor's zoom: the mouse
position, `Screen` size and UI canvases are in the game's own pixels (see [Input](../scripting/input.md)), which is
what they will be in the built game.

## Trying another scale

To see the editor as it looks at another setting without changing your desktop, start it with the `MANTRA_UI_SCALE`
environment variable, for example:

    MANTRA_UI_SCALE=1.5 Mantra.Editor

It replaces the display's scale for every window (your UI Zoom still applies on top). It also helps on a setup that
reports a wrong scale.
