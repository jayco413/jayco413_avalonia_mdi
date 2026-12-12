using System.ComponentModel;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace JayCo413.AvaloniaMdi.Tests
{
    /// <summary>Drives a real desktop and its windows through the headless platform: pointer, keyboard and layout.</summary>
    public sealed class MdiInteractionTests
    {
        private static (Window Host, MdiDesktop Desktop) CreateDesktop()
        {
            MdiDesktop desktop = new();
            Window host = new() { Width = 1000, Height = 700, Content = desktop };
            host.Show();
            Pump();
            return (host, desktop);
        }

        private static MdiWindow NewWindow(string title, double left = double.NaN, double top = double.NaN, double width = 400, double height = 300)
        {
            return new MdiWindow { Title = title, Left = left, Top = top, Width = width, Height = height, Content = new TextBlock { Text = title } };
        }

        private static void Pump() => Dispatcher.UIThread.RunJobs();

        private static Rect BoundsOnDesktop(MdiWindow window, MdiDesktop desktop)
        {
            Point origin = window.TranslatePoint(new Point(0, 0), desktop)!.Value;
            return new Rect(origin, window.Bounds.Size);
        }

        private static Point CenterOf(Control control, Visual relativeTo)
        {
            return control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), relativeTo)!.Value;
        }

        private static T Part<T>(MdiWindow window, string name)
            where T : Control
        {
            return window.GetVisualDescendants().OfType<T>().First(c => c.Name == name);
        }

        [AvaloniaFact]
        public void ShownWindowsCascadeAndTheLastOneIsActive()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow first = NewWindow("First");
            MdiWindow second = NewWindow("Second");
            desktop.Show(first);
            desktop.Show(second);
            Pump();

            Assert.Equal([first, second], desktop.Windows);
            Assert.Same(second, desktop.ActiveWindow);
            Assert.True(second.IsActive);
            Assert.False(first.IsActive);
            Assert.True(second.ZIndex > first.ZIndex);
            Assert.Equal(new Rect(0, 0, 400, 300), BoundsOnDesktop(first, desktop));
            Assert.Equal(new Rect(MdiLayout.DefaultCascadeStep, MdiLayout.DefaultCascadeStep, 400, 300), BoundsOnDesktop(second, desktop));
            host.Close();
        }

        [AvaloniaFact]
        public void ClickingAWindowActivatesIt()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow first = NewWindow("First", 0, 0);
            MdiWindow second = NewWindow("Second", 500, 300);
            desktop.Show(first);
            desktop.Show(second);
            Pump();

            host.MouseDown(new Point(100, 150), MouseButton.Left);
            host.MouseUp(new Point(100, 150), MouseButton.Left);
            Pump();

            Assert.Same(first, desktop.ActiveWindow);
            Assert.True(first.ZIndex > second.ZIndex);
            host.Close();
        }

        [AvaloniaFact]
        public void DraggingTheTitleBarMovesTheWindow()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow window = NewWindow("Drag me", 100, 100);
            desktop.Show(window);
            Pump();
            Point start = CenterOf(Part<Border>(window, MdiWindow.PartTitleBar), host);

            host.MouseDown(start, MouseButton.Left);
            host.MouseMove(start + new Vector(60, 40));
            host.MouseMove(start + new Vector(150, 90));
            host.MouseUp(start + new Vector(150, 90), MouseButton.Left);
            Pump();

            Assert.Equal(250, window.Left);
            Assert.Equal(190, window.Top);
            Assert.Equal(new Rect(250, 190, 400, 300), BoundsOnDesktop(window, desktop));
            host.Close();
        }

        [AvaloniaFact]
        public void DraggingKeepsTheTitleBarOnTheDesktop()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow window = NewWindow("Drag me", 100, 100);
            desktop.Show(window);
            Pump();
            Point start = CenterOf(Part<Border>(window, MdiWindow.PartTitleBar), host);

            host.MouseDown(start, MouseButton.Left);
            host.MouseMove(start + new Vector(0, -500));
            host.MouseUp(start + new Vector(0, -500), MouseButton.Left);
            Pump();

            Assert.Equal(0, window.Top);
            host.Close();
        }

        [AvaloniaFact]
        public void DraggingTheBottomRightCornerResizes()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow window = NewWindow("Resize me", 100, 100);
            desktop.Show(window);
            Pump();
            Point start = CenterOf(Part<Border>(window, "PART_ResizeBottomRight"), host);

            host.MouseDown(start, MouseButton.Left);
            host.MouseMove(start + new Vector(80, 50));
            host.MouseUp(start + new Vector(80, 50), MouseButton.Left);
            Pump();

            Assert.Equal(new Rect(100, 100, 480, 350), BoundsOnDesktop(window, desktop));
            host.Close();
        }

        [AvaloniaFact]
        public void DraggingTheLeftEdgeMovesTheLeftEdgeOnly()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow window = NewWindow("Resize me", 100, 100);
            desktop.Show(window);
            Pump();
            Point start = CenterOf(Part<Border>(window, "PART_ResizeLeft"), host);

            host.MouseDown(start, MouseButton.Left);
            host.MouseMove(start + new Vector(-40, 0));
            host.MouseUp(start + new Vector(-40, 0), MouseButton.Left);
            Pump();

            Assert.Equal(new Rect(60, 100, 440, 300), BoundsOnDesktop(window, desktop));
            host.Close();
        }

        [AvaloniaFact]
        public void MaximizeFillsTheDesktopAndRestoreGoesBack()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow window = NewWindow("Big", 120, 80);
            desktop.Show(window);
            Pump();

            Point maximize = CenterOf(Part<Button>(window, MdiWindow.PartMaximizeButton), host);
            host.MouseDown(maximize, MouseButton.Left);
            host.MouseUp(maximize, MouseButton.Left);
            Pump();
            Assert.Equal(MdiWindowState.Maximized, window.WindowState);
            Assert.Equal(new Rect(desktop.Bounds.Size), BoundsOnDesktop(window, desktop));

            window.Restore();
            Pump();
            Assert.Equal(new Rect(120, 80, 400, 300), BoundsOnDesktop(window, desktop));
            host.Close();
        }

        [AvaloniaFact]
        public void DoubleClickingTheTitleBarMaximizes()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow window = NewWindow("Double", 120, 80);
            desktop.Show(window);
            Pump();
            Point title = CenterOf(Part<Border>(window, MdiWindow.PartTitleBar), host);

            host.MouseDown(title, MouseButton.Left);
            host.MouseUp(title, MouseButton.Left);
            host.MouseDown(title, MouseButton.Left);
            host.MouseUp(title, MouseButton.Left);
            Pump();

            Assert.Equal(MdiWindowState.Maximized, window.WindowState);
            host.Close();
        }

        [AvaloniaFact]
        public void MinimizeParksTheTitleBarAtTheBottomAndActivatesAnother()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow first = NewWindow("First", 0, 0);
            MdiWindow second = NewWindow("Second", 300, 200);
            desktop.Show(first);
            desktop.Show(second);
            Pump();

            Point minimize = CenterOf(Part<Button>(second, MdiWindow.PartMinimizeButton), host);
            host.MouseDown(minimize, MouseButton.Left);
            host.MouseUp(minimize, MouseButton.Left);
            Pump();

            Assert.Equal(MdiWindowState.Minimized, second.WindowState);
            Assert.Same(first, desktop.ActiveWindow);
            Size slot = desktop.MinimizedWindowSize;
            Assert.Equal(new Rect(0, desktop.Bounds.Height - slot.Height, slot.Width, slot.Height), BoundsOnDesktop(second, desktop));

            second.Restore();
            Pump();
            Assert.Equal(new Rect(300, 200, 400, 300), BoundsOnDesktop(second, desktop));
            Assert.Same(second, desktop.ActiveWindow);
            host.Close();
        }

        [AvaloniaFact]
        public void TheCloseButtonClosesAndTheNextWindowBecomesActive()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow first = NewWindow("First", 0, 0);
            MdiWindow second = NewWindow("Second", 300, 200);
            desktop.Show(first);
            desktop.Show(second);
            Pump();
            MdiWindow? closedWindow = null;
            desktop.WindowClosed += (_, e) => closedWindow = e.Window;
            bool closedRaised = false;
            second.Closed += (_, _) => closedRaised = true;

            Point close = CenterOf(Part<Button>(second, MdiWindow.PartCloseButton), host);
            host.MouseDown(close, MouseButton.Left);
            host.MouseUp(close, MouseButton.Left);
            Pump();

            Assert.Equal([first], desktop.Windows);
            Assert.Same(second, closedWindow);
            Assert.True(closedRaised);
            Assert.Null(second.Desktop);
            Assert.Same(first, desktop.ActiveWindow);
            Assert.True(first.IsActive);
            host.Close();
        }

        [AvaloniaFact]
        public void AClosingHandlerCanKeepTheWindowOpen()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow window = NewWindow("Unsaved");
            window.Closing += (_, e) => e.Cancel = true;
            desktop.Show(window);
            Pump();

            Assert.False(window.Close());
            Assert.False(desktop.CloseAll());
            Assert.Single(desktop.Windows);
            host.Close();
        }

        [AvaloniaFact]
        public void ClosingTheLastWindowLeavesNoActiveWindow()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow window = NewWindow("Only");
            desktop.Show(window);
            Pump();
            int changes = 0;
            desktop.ActiveWindowChanged += (_, e) => { changes++; Assert.Null(e.Window); };

            Assert.True(window.Close());

            Assert.Null(desktop.ActiveWindow);
            Assert.Equal(1, changes);
            host.Close();
        }

        [AvaloniaFact]
        public void ControlTabCyclesAndControlF4Closes()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow first = NewWindow("First");
            MdiWindow second = NewWindow("Second");
            MdiWindow third = NewWindow("Third");
            desktop.Show(first);
            desktop.Show(second);
            desktop.Show(third);
            Pump();

            host.KeyPress(Key.Tab, RawInputModifiers.Control, PhysicalKey.Tab, null);
            Pump();
            Assert.Same(first, desktop.ActiveWindow);

            host.KeyPress(Key.Tab, RawInputModifiers.Control | RawInputModifiers.Shift, PhysicalKey.Tab, null);
            Pump();
            Assert.Same(third, desktop.ActiveWindow);

            host.KeyPress(Key.F4, RawInputModifiers.Control, PhysicalKey.F4, null);
            Pump();
            Assert.Equal([first, second], desktop.Windows);
            host.Close();
        }

        [AvaloniaFact]
        public void TileVerticalPutsWindowsSideBySide()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow first = NewWindow("First");
            MdiWindow second = NewWindow("Second");
            desktop.Show(first);
            desktop.Show(second);
            second.Maximize();
            Pump();

            desktop.Tile(MdiTileOrientation.Vertical);
            Pump();

            double half = desktop.Bounds.Width / 2;
            Assert.Equal(MdiWindowState.Normal, second.WindowState);
            Assert.Equal(new Rect(0, 0, half, desktop.Bounds.Height), BoundsOnDesktop(first, desktop));
            Assert.Equal(new Rect(half, 0, half, desktop.Bounds.Height), BoundsOnDesktop(second, desktop));
            host.Close();
        }

        [AvaloniaFact]
        public void CascadeLinesWindowsUpWithTheActiveOneInFront()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow first = NewWindow("First", 500, 300);
            MdiWindow second = NewWindow("Second", 10, 10);
            desktop.Show(first);
            desktop.Show(second);
            desktop.Activate(first);
            Pump();

            desktop.Cascade();
            Pump();

            Assert.Equal(0, second.Left);
            Assert.Equal(MdiLayout.DefaultCascadeStep, first.Left);
            Assert.True(first.ZIndex > second.ZIndex);
            Assert.Same(first, desktop.ActiveWindow);
            host.Close();
        }

        [AvaloniaFact]
        public void ShowingAWindowTwiceIsRefused()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow window = NewWindow("Once");
            desktop.Show(window);
            Assert.Throws<InvalidOperationException>(() => desktop.Show(window));
            host.Close();
        }

        [AvaloniaFact]
        public void ShrinkingTheDesktopPullsWindowsBackIntoReach()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow window = NewWindow("Far", 900, 650);
            desktop.Show(window);
            Pump();

            host.Width = 500;
            host.Height = 400;
            Pump();

            Assert.True(window.Left <= 500 - 48, $"left {window.Left}");
            Assert.True(window.Top <= 400 - window.TitleBarHeight, $"top {window.Top}");
            host.Close();
        }

        [AvaloniaFact]
        public void TheThemeGivesTheActiveTitleBarTheActiveBrush()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow first = NewWindow("First");
            MdiWindow second = NewWindow("Second");
            desktop.Show(first);
            desktop.Show(second);
            Pump();

            object? active = host.FindResource("MdiTitleBarActiveBackground");
            Assert.NotNull(active);
            Assert.Same(active, Part<Border>(second, MdiWindow.PartTitleBar).Background);
            Assert.NotSame(active, Part<Border>(first, MdiWindow.PartTitleBar).Background);
            host.Close();
        }

        [AvaloniaFact]
        public void WindowsOpenedEventFiresOncePerWindow()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            List<string?> opened = [];
            desktop.WindowOpened += (_, e) => opened.Add(e.Window?.Title);
            desktop.Show(NewWindow("A"));
            desktop.Show(NewWindow("B"));
            Assert.Equal(["A", "B"], opened);
            host.Close();
        }

        [AvaloniaFact]
        public void CanCloseFalseKeepsTheWindow()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow window = NewWindow("Pinned");
            window.CanClose = false;
            desktop.Show(window);
            Pump();
            Assert.False(window.Close());
            Assert.False(Part<Button>(window, MdiWindow.PartCloseButton).IsVisible);
            host.Close();
        }

        [AvaloniaFact]
        public void ClosingEventArgsAreCancelEventArgs()
        {
            MdiWindow window = NewWindow("Args");
            CancelEventArgs? seen = null;
            window.Closing += (_, e) => seen = e;
            Assert.True(window.Close());
            Assert.NotNull(seen);
        }

        [AvaloniaFact]
        public void AutomationSeesAWindowNamedAfterItsTitleWithNamedCaptionButtons()
        {
            (Window host, MdiDesktop desktop) = CreateDesktop();
            MdiWindow window = NewWindow("Report");
            desktop.Show(window);
            Pump();

            AutomationPeer peer = ControlAutomationPeer.CreatePeerForElement(window);
            Assert.Equal("Report", peer.GetName());
            Assert.Equal(AutomationControlType.Window, peer.GetAutomationControlType());
            string[] buttons = [.. window.GetVisualDescendants().OfType<Button>().Select(b => ControlAutomationPeer.CreatePeerForElement(b).GetName() ?? string.Empty)];
            Assert.Equal(["Minimize", "Maximize", "Close"], buttons);
            host.Close();
        }
    }
}
