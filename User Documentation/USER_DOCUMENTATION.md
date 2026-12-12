# JayCo413.AvaloniaMdi user guide

## What you get

- **MdiDesktop**: a panel that hosts document windows. Put it wherever the documents go (usually the middle of a
  `DockPanel` under the menu and toolbars).
- **MdiWindow**: one document window. Its `Content` is any Avalonia control.
- **Theme**: `avares://JayCo413.AvaloniaMdi/Themes/MdiTheme.axaml`. Merge it into the application resources.

## Using the mouse and keyboard

| To | Do |
|---|---|
| Move a window | Drag its title bar. A window always keeps part of its title bar on the desktop. |
| Resize | Drag any edge or corner. |
| Bring a window to the front | Click anywhere in it. |
| Maximize or restore | The middle caption button, or double-click the title bar. |
| Minimize | The left caption button. Minimized windows line up along the bottom of the desktop. |
| Close | The X button, or Ctrl+F4. |
| Switch windows | Ctrl+Tab (next), Ctrl+Shift+Tab (previous). |

## Programming it

```csharp
MdiWindow window = new() { Title = "Report", Content = new ReportView(), Width = 600, Height = 400 };
desktop.Show(window);            // default size and a cascade position when you set neither, then activates it
window.Maximize(); window.Minimize(); window.Restore(); window.Activate();
bool closed = window.Close();    // false when a Closing handler cancelled, or CanClose is false

desktop.Cascade();               // the active window ends in front
desktop.Tile(MdiTileOrientation.Vertical);   // side by side; Horizontal stacks them
desktop.CloseAll();              // false when some window refused
desktop.ActivateNext(backwards: false);
```

**MdiWindow properties:** `Title`, `Icon`, `WindowState` (`Normal`, `Minimized`, `Maximized`), `Left`, `Top`
(position on the desktop; leave unset for a cascade position), `Width`, `Height`, `CanResize`, `CanMinimize`,
`CanMaximize`, `CanClose`, `IsActive` (read only), `NormalBounds` (where it goes on restore), `Desktop`.

**MdiWindow events:** `Closing` (set `Cancel` to keep it open, for example to ask about unsaved changes), `Closed`,
`Activated`, `Deactivated`.

**MdiDesktop:** `Windows` (in the order they were opened), `ActiveWindow`, `DefaultWindowSize` (480×360),
`MinimizedWindowSize` (180×28), and the events `WindowOpened`, `WindowClosed`, `ActiveWindowChanged`. Use them to keep
a Window menu up to date (see the sample).

When the desktop shrinks (the main window is resized), windows are pulled back so their title bars stay reachable.
Minimizing the active window activates the front-most window that is still open.

## Changing the look

Override any of these keys in your application resources: `MdiDesktopBackground`, `MdiWindowFrameBrush`,
`MdiWindowOuterBorderBrush`, `MdiWindowHighlightBrush`, `MdiWindowShadowBrush`, `MdiWindowBackground`,
`MdiWindowForeground`, `MdiTitleBarActiveBackground`, `MdiTitleBarInactiveBackground`, `MdiTitleBarActiveForeground`,
`MdiTitleBarInactiveForeground`, `MdiCaptionButtonBackground`, `MdiCaptionButtonGlyph`. The caption glyphs are
`MdiMinimizeGlyph`, `MdiMaximizeGlyph`, `MdiRestoreGlyph` and `MdiCloseGlyph` geometries.

For a different layout, write your own `ControlTheme` for `MdiWindow`. Name the parts `PART_TitleBar`,
`PART_MinimizeButton`, `PART_MaximizeButton`, `PART_CloseButton` and `PART_ResizeLeft` ... `PART_ResizeBottomRight`
(constants on `MdiWindow`); any part you leave out simply isn't available. The window sets the pseudo-classes
`:active`, `:minimized` and `:maximized`.

## Accessibility

Each window appears to screen readers and UI Automation as a window named after its `Title`, and the caption buttons
are named Minimize, Maximize and Close.

## Running the sample

```powershell
dotnet run --project samples\JayCo413.AvaloniaMdi.Sample
```

File > New window (Ctrl+N) opens windows; the Window menu cascades, tiles, closes all and lists the open windows.
