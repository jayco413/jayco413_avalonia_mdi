using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace JayCo413.AvaloniaMdi.Sample
{
    public partial class MainWindow : Window
    {
        private readonly string? _statePath = Environment.GetEnvironmentVariable("MDI_SAMPLE_STATE");
        private int _count;

        public MainWindow()
        {
            InitializeComponent();
            KeyBindings.Add(new KeyBinding { Gesture = new KeyGesture(Key.N, KeyModifiers.Control), Command = new SimpleCommand(() => OpenWindow()) });
            // A menu without items does not open, so the Window menu is rebuilt whenever the window list changes.
            Desktop.WindowOpened += (_, _) => RebuildWindowMenu();
            Desktop.WindowClosed += (_, _) => RebuildWindowMenu();
            Desktop.ActiveWindowChanged += (_, _) => RebuildWindowMenu();
            RebuildWindowMenu();
            if (_statePath is not null)
            {
                // For GUI tests on real desktops: a test script reads where each window is and aims real input at it.
                DispatcherTimer.Run(() => { WriteState(_statePath); return true; }, TimeSpan.FromMilliseconds(250));
            }

            Opened += (_, _) =>
            {
                for (int i = 0; i < 3; i++)
                {
                    OpenWindow();
                }
            };
        }

        private void OpenWindow()
        {
            _count++;
            Desktop.Show(new MdiWindow
            {
                Title = $"Document {_count}",
                Content = new TextBox { Text = $"Window {_count}. Drag the title bar, resize from any edge, double-click the title.", AcceptsReturn = true, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
            });
        }

        private void WriteState(string path)
        {
            double scale = RenderScaling;
            var windows = Desktop.Windows.Select(w =>
            {
                Control? title = w.GetVisualDescendants().OfType<Control>().FirstOrDefault(c => c.Name == MdiWindow.PartTitleBar);
                PixelPoint origin = title is null ? default : title.PointToScreen(new Point(0, 0));
                PixelPoint corner = w.PointToScreen(new Point(0, 0));
                return new
                {
                    title = w.Title,
                    state = w.WindowState.ToString(),
                    active = w.IsActive,
                    left = w.Left,
                    top = w.Top,
                    width = w.Bounds.Width,
                    height = w.Bounds.Height,
                    screen = new[] { corner.X, corner.Y, (int)(w.Bounds.Width * scale), (int)(w.Bounds.Height * scale) },
                    titleBarScreen = title is null ? null : new[] { origin.X, origin.Y, (int)(title.Bounds.Width * scale), (int)(title.Bounds.Height * scale) },
                };
            });
            string json = JsonSerializer.Serialize(new { scale, desktop = new[] { Desktop.Bounds.Width, Desktop.Bounds.Height }, windows });
            File.WriteAllText(path + ".tmp", json);
            File.Move(path + ".tmp", path, overwrite: true);
        }

        private void OnNewWindow(object? sender, RoutedEventArgs e) => OpenWindow();

        private void OnExit(object? sender, RoutedEventArgs e) => Close();

        private void RebuildWindowMenu()
        {
            List<object> items =
            [
                Item("_Cascade", Desktop.Cascade),
                Item("Tile _side by side", () => Desktop.Tile(MdiTileOrientation.Vertical)),
                Item("Tile _stacked", () => Desktop.Tile(MdiTileOrientation.Horizontal)),
                Item("Close _all", () => Desktop.CloseAll()),
            ];
            if (Desktop.Windows.Count > 0)
            {
                items.Add(new Separator());
            }

            int number = 1;
            foreach (MdiWindow window in Desktop.Windows)
            {
                MdiWindow target = window;
                MenuItem item = Item($"_{number++} {window.Title}", () =>
                {
                    if (target.WindowState == MdiWindowState.Minimized)
                    {
                        target.Restore();
                    }

                    target.Activate();
                });
                item.ToggleType = MenuItemToggleType.CheckBox;
                item.IsChecked = window.IsActive;
                items.Add(item);
            }

            WindowMenu.ItemsSource = items;
        }

        private static MenuItem Item(string header, Action action)
        {
            MenuItem item = new() { Header = header };
            item.Click += (_, _) => action();
            return item;
        }
    }
}
