using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace JayCo413.AvaloniaMdi
{
    /// <summary>
    /// The surface that hosts <see cref="MdiWindow"/>s, like the client area of a classic multiple-document-interface
    /// application: windows are shown with <see cref="Show(MdiWindow)"/>, one of them is active (and in front), and the
    /// desktop can cascade or tile them. Ctrl+Tab and Ctrl+Shift+Tab cycle the windows; Ctrl+F4 closes the active one.
    /// </summary>
    public class MdiDesktop : Panel
    {
        /// <summary>Defines the <see cref="ActiveWindow"/> property.</summary>
        public static readonly DirectProperty<MdiDesktop, MdiWindow?> ActiveWindowProperty =
            AvaloniaProperty.RegisterDirect<MdiDesktop, MdiWindow?>(nameof(ActiveWindow), d => d.ActiveWindow);

        /// <summary>Defines the <see cref="MinimizedWindowSize"/> property.</summary>
        public static readonly StyledProperty<Size> MinimizedWindowSizeProperty =
            AvaloniaProperty.Register<MdiDesktop, Size>(nameof(MinimizedWindowSize), new Size(180, 28));

        /// <summary>Defines the <see cref="DefaultWindowSize"/> property.</summary>
        public static readonly StyledProperty<Size> DefaultWindowSizeProperty =
            AvaloniaProperty.Register<MdiDesktop, Size>(nameof(DefaultWindowSize), new Size(480, 360));

        private readonly List<MdiWindow> _windows = [];
        private readonly List<MdiWindow> _minimized = [];
        private MdiWindow? _activeWindow;
        private int _nextZIndex = 1;
        private int _nextCascade;

        static MdiDesktop()
        {
            FocusableProperty.OverrideDefaultValue<MdiDesktop>(true);
            MinimizedWindowSizeProperty.Changed.AddClassHandler<MdiDesktop>((d, _) => d.InvalidateMeasure());
        }

        /// <summary>Raised after a window has been added to the desktop.</summary>
        public event EventHandler<MdiWindowEventArgs>? WindowOpened;

        /// <summary>Raised after a window has been removed from the desktop.</summary>
        public event EventHandler<MdiWindowEventArgs>? WindowClosed;

        /// <summary>Raised when the active window changes (the new one may be null).</summary>
        public event EventHandler<MdiWindowEventArgs>? ActiveWindowChanged;

        /// <summary>Gets the windows on the desktop in the order they were opened.</summary>
        public IReadOnlyList<MdiWindow> Windows => _windows;

        /// <summary>Gets the active window, or null when there is none.</summary>
        public MdiWindow? ActiveWindow
        {
            get => _activeWindow;
            private set => SetAndRaise(ActiveWindowProperty, ref _activeWindow, value);
        }

        /// <summary>Gets or sets the size of a minimized window (its title bar).</summary>
        public Size MinimizedWindowSize
        {
            get => GetValue(MinimizedWindowSizeProperty);
            set => SetValue(MinimizedWindowSizeProperty, value);
        }

        /// <summary>Gets or sets the size given to a shown window that has no Width or Height of its own.</summary>
        public Size DefaultWindowSize
        {
            get => GetValue(DefaultWindowSizeProperty);
            set => SetValue(DefaultWindowSizeProperty, value);
        }

        /// <summary>
        /// Adds <paramref name="window"/> to the desktop and activates it. A window without a position is placed in the
        /// next cascade position; one without a size gets <see cref="DefaultWindowSize"/>.
        /// </summary>
        /// <param name="window">A window that is not on a desktop.</param>
        /// <exception cref="InvalidOperationException">The window is already on a desktop.</exception>
        public void Show(MdiWindow window)
        {
            ArgumentNullException.ThrowIfNull(window);
            if (window.Parent is not null)
            {
                throw new InvalidOperationException("The window is already shown.");
            }

            if (double.IsNaN(window.Width))
            {
                window.Width = Math.Max(DefaultWindowSize.Width, window.MinWidth);
            }

            if (double.IsNaN(window.Height))
            {
                window.Height = Math.Max(DefaultWindowSize.Height, window.MinHeight);
            }

            if (double.IsNaN(window.Left) || double.IsNaN(window.Top))
            {
                Size desktop = Bounds.Size.Width > 0 ? Bounds.Size : new Size(1024, 768);
                Rect slot = MdiLayout.Cascade(_nextCascade++, desktop, new Size(window.Width, window.Height));
                window.Left = slot.X;
                window.Top = slot.Y;
            }

            _windows.Add(window);
            Children.Add(window);
            if (window.WindowState == MdiWindowState.Minimized)
            {
                _minimized.Add(window);
            }

            WindowOpened?.Invoke(this, new MdiWindowEventArgs(window));
            Activate(window);
        }

        /// <summary>Makes <paramref name="window"/> the active window and brings it to the front.</summary>
        /// <param name="window">A window on this desktop.</param>
        public void Activate(MdiWindow window)
        {
            ArgumentNullException.ThrowIfNull(window);
            if (!ReferenceEquals(window.Parent, this))
            {
                throw new InvalidOperationException("The window is not on this desktop.");
            }

            window.ZIndex = _nextZIndex++;
            if (ReferenceEquals(ActiveWindow, window))
            {
                return;
            }

            MdiWindow? previous = ActiveWindow;
            ActiveWindow = window;
            if (previous is not null)
            {
                previous.IsActive = false;
            }

            window.IsActive = true;
            if (!window.IsKeyboardFocusWithin)
            {
                window.Focus();
            }

            ActiveWindowChanged?.Invoke(this, new MdiWindowEventArgs(window));
        }

        /// <summary>Activates the next window (or the previous one) in opening order, restoring it if it is minimized.</summary>
        /// <param name="backwards">True to go to the previous window.</param>
        public void ActivateNext(bool backwards = false)
        {
            if (_windows.Count == 0)
            {
                return;
            }

            int index = ActiveWindow is null ? -1 : _windows.IndexOf(ActiveWindow);
            int next = backwards
                ? (index <= 0 ? _windows.Count - 1 : index - 1)
                : (index + 1) % _windows.Count;
            Activate(_windows[next]);
        }

        /// <summary>Closes every window; stops at the first one whose <see cref="MdiWindow.Closing"/> handler cancels.</summary>
        /// <returns>True when all windows closed.</returns>
        public bool CloseAll()
        {
            foreach (MdiWindow window in _windows.ToArray())
            {
                if (!window.Close())
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Restores every window that isn't minimized and arranges them in a cascade, front window last.</summary>
        public void Cascade()
        {
            Size desktop = UsableArea();
            Size size = new(Math.Max(320, desktop.Width * 0.6), Math.Max(240, desktop.Height * 0.6));
            int index = 0;
            foreach (MdiWindow window in ArrangeableWindows())
            {
                Rect slot = MdiLayout.Cascade(index++, desktop, size);
                Place(window, slot);
                window.ZIndex = _nextZIndex++;
            }

            _nextCascade = index;
            if (ActiveWindow is { } active)
            {
                active.ZIndex = _nextZIndex++;
            }
        }

        /// <summary>Restores every window that isn't minimized and tiles them to fill the desktop.</summary>
        /// <param name="orientation">Side by side or stacked.</param>
        public void Tile(MdiTileOrientation orientation)
        {
            List<MdiWindow> windows = [.. ArrangeableWindows()];
            IReadOnlyList<Rect> tiles = MdiLayout.Tile(windows.Count, UsableArea(), orientation);
            for (int i = 0; i < windows.Count; i++)
            {
                Place(windows[i], tiles[i]);
            }
        }

        /// <summary>Lines the minimized windows up again along the bottom of the desktop.</summary>
        public void ArrangeMinimized() => InvalidateArrange();

        /// <summary>Removes a window that is closing; called by <see cref="MdiWindow.Close"/>.</summary>
        internal void Remove(MdiWindow window)
        {
            bool wasActive = ReferenceEquals(ActiveWindow, window);
            _windows.Remove(window);
            _minimized.Remove(window);
            Children.Remove(window);
            if (wasActive)
            {
                window.IsActive = false;
                ActiveWindow = null;
                MdiWindow? next = _windows.Where(w => w.WindowState != MdiWindowState.Minimized).MaxBy(w => w.ZIndex)
                    ?? _windows.MaxBy(w => w.ZIndex);
                if (next is not null)
                {
                    Activate(next);
                }
                else
                {
                    ActiveWindowChanged?.Invoke(this, new MdiWindowEventArgs(null));
                }
            }

            WindowClosed?.Invoke(this, new MdiWindowEventArgs(window));
        }

        /// <summary>Keeps the minimized list in step and lays the desktop out again; called by <see cref="MdiWindow"/>.</summary>
        internal void OnWindowStateChanged(MdiWindow window, MdiWindowState oldState, MdiWindowState newState)
        {
            if (oldState == MdiWindowState.Minimized)
            {
                _minimized.Remove(window);
            }

            if (newState == MdiWindowState.Minimized)
            {
                _minimized.Add(window);

                // Like classic MDI: minimizing the active window hands activation to the front-most open window.
                if (ReferenceEquals(ActiveWindow, window)
                    && _windows.Where(w => !ReferenceEquals(w, window) && w.WindowState != MdiWindowState.Minimized).MaxBy(w => w.ZIndex) is { } next)
                {
                    Activate(next);
                }
            }

            if (newState != MdiWindowState.Minimized)
            {
                Activate(window);
            }

            InvalidateMeasure();
            InvalidateArrange();
        }

        /// <inheritdoc />
        protected override Size MeasureOverride(Size availableSize)
        {
            Size desktop = new(
                double.IsInfinity(availableSize.Width) ? 0 : availableSize.Width,
                double.IsInfinity(availableSize.Height) ? 0 : availableSize.Height);
            foreach (MdiWindow window in _windows)
            {
                window.Measure(window.WindowState switch
                {
                    MdiWindowState.Maximized => desktop,
                    MdiWindowState.Minimized => MinimizedWindowSize,
                    _ => Size.Infinity,
                });
            }

            return desktop;
        }

        /// <inheritdoc />
        protected override Size ArrangeOverride(Size finalSize)
        {
            foreach (MdiWindow window in _windows)
            {
                window.Arrange(WindowRect(window, finalSize));
            }

            return finalSize;
        }

        /// <inheritdoc />
        protected override void OnSizeChanged(SizeChangedEventArgs e)
        {
            base.OnSizeChanged(e);
            foreach (MdiWindow window in _windows.Where(w => w.WindowState == MdiWindowState.Normal))
            {
                Rect kept = MdiLayout.KeepReachable(new Rect(window.Left, window.Top, window.Width, window.Height), e.NewSize, window.TitleBarHeight);
                window.Left = kept.X;
                window.Top = kept.Y;
            }
        }

        /// <inheritdoc />
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Handled)
            {
                return;
            }

            if (e.Key == Key.Tab && e.KeyModifiers.HasFlag(KeyModifiers.Control))
            {
                ActivateNext(e.KeyModifiers.HasFlag(KeyModifiers.Shift));
                e.Handled = true;
            }
            else if (e.Key == Key.F4 && e.KeyModifiers == KeyModifiers.Control && ActiveWindow is { } active)
            {
                active.Close();
                e.Handled = true;
            }
        }

        /// <summary>Returns where a window is drawn on a desktop of the given size.</summary>
        internal Rect WindowRect(MdiWindow window, Size desktop)
        {
            switch (window.WindowState)
            {
                case MdiWindowState.Maximized:
                    return new Rect(desktop);
                case MdiWindowState.Minimized:
                    return MdiLayout.MinimizedSlot(Math.Max(0, _minimized.IndexOf(window)), desktop, MinimizedWindowSize);
                default:
                    double width = double.IsNaN(window.Width) ? window.DesiredSize.Width : window.Width;
                    double height = double.IsNaN(window.Height) ? window.DesiredSize.Height : window.Height;
                    return new Rect(double.IsNaN(window.Left) ? 0 : window.Left, double.IsNaN(window.Top) ? 0 : window.Top, width, height);
            }
        }

        private IEnumerable<MdiWindow> ArrangeableWindows()
        {
            return _windows.Where(w => w.WindowState != MdiWindowState.Minimized).OrderBy(w => w.ZIndex);
        }

        private Size UsableArea()
        {
            Size desktop = Bounds.Size;
            if (_minimized.Count == 0)
            {
                return desktop;
            }

            int perRow = Math.Max(1, (int)Math.Floor(desktop.Width / MinimizedWindowSize.Width));
            int rows = (_minimized.Count + perRow - 1) / perRow;
            return new Size(desktop.Width, Math.Max(MinimizedWindowSize.Height, desktop.Height - rows * MinimizedWindowSize.Height));
        }

        private static void Place(MdiWindow window, Rect bounds)
        {
            window.WindowState = MdiWindowState.Normal;
            window.Left = bounds.X;
            window.Top = bounds.Y;
            window.Width = bounds.Width;
            window.Height = bounds.Height;
        }
    }
}
