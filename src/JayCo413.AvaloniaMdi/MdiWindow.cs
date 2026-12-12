using System.ComponentModel;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace JayCo413.AvaloniaMdi
{
    /// <summary>
    /// A child window that lives on an <see cref="MdiDesktop"/>: it has a title bar that moves it, edges and corners
    /// that resize it, and minimize, maximize/restore and close buttons. Its look comes from the control theme in
    /// <c>avares://JayCo413.AvaloniaMdi/Themes/MdiTheme.axaml</c> (or one of your own with the same template parts).
    /// </summary>
    [TemplatePart(PartTitleBar, typeof(Control))]
    [TemplatePart(PartMinimizeButton, typeof(Button))]
    [TemplatePart(PartMaximizeButton, typeof(Button))]
    [TemplatePart(PartCloseButton, typeof(Button))]
    [PseudoClasses(PseudoClassActive, PseudoClassMinimized, PseudoClassMaximized)]
    public class MdiWindow : ContentControl
    {
        /// <summary>Template part: the area that moves the window when dragged and maximizes it on a double click.</summary>
        public const string PartTitleBar = "PART_TitleBar";

        /// <summary>Template part: the minimize button.</summary>
        public const string PartMinimizeButton = "PART_MinimizeButton";

        /// <summary>Template part: the maximize/restore button.</summary>
        public const string PartMaximizeButton = "PART_MaximizeButton";

        /// <summary>Template part: the close button.</summary>
        public const string PartCloseButton = "PART_CloseButton";

        /// <summary>
        /// Template parts that resize the window: any element whose name starts with <c>PART_Resize</c> followed by
        /// one or two of <c>Left</c>, <c>Top</c>, <c>Right</c>, <c>Bottom</c> (for example <c>PART_ResizeTopLeft</c>).
        /// </summary>
        public const string PartResizePrefix = "PART_Resize";

        private const string PseudoClassActive = ":active";
        private const string PseudoClassMinimized = ":minimized";
        private const string PseudoClassMaximized = ":maximized";

        /// <summary>Defines the <see cref="Title"/> property.</summary>
        public static readonly StyledProperty<string?> TitleProperty =
            AvaloniaProperty.Register<MdiWindow, string?>(nameof(Title));

        /// <summary>Defines the <see cref="Icon"/> property.</summary>
        public static readonly StyledProperty<IImage?> IconProperty =
            AvaloniaProperty.Register<MdiWindow, IImage?>(nameof(Icon));

        /// <summary>Defines the <see cref="WindowState"/> property.</summary>
        public static readonly StyledProperty<MdiWindowState> WindowStateProperty =
            AvaloniaProperty.Register<MdiWindow, MdiWindowState>(nameof(WindowState));

        /// <summary>Defines the <see cref="CanResize"/> property.</summary>
        public static readonly StyledProperty<bool> CanResizeProperty =
            AvaloniaProperty.Register<MdiWindow, bool>(nameof(CanResize), true);

        /// <summary>Defines the <see cref="CanMinimize"/> property.</summary>
        public static readonly StyledProperty<bool> CanMinimizeProperty =
            AvaloniaProperty.Register<MdiWindow, bool>(nameof(CanMinimize), true);

        /// <summary>Defines the <see cref="CanMaximize"/> property.</summary>
        public static readonly StyledProperty<bool> CanMaximizeProperty =
            AvaloniaProperty.Register<MdiWindow, bool>(nameof(CanMaximize), true);

        /// <summary>Defines the <see cref="CanClose"/> property.</summary>
        public static readonly StyledProperty<bool> CanCloseProperty =
            AvaloniaProperty.Register<MdiWindow, bool>(nameof(CanClose), true);

        /// <summary>Defines the <see cref="Left"/> property.</summary>
        public static readonly StyledProperty<double> LeftProperty =
            AvaloniaProperty.Register<MdiWindow, double>(nameof(Left), double.NaN);

        /// <summary>Defines the <see cref="Top"/> property.</summary>
        public static readonly StyledProperty<double> TopProperty =
            AvaloniaProperty.Register<MdiWindow, double>(nameof(Top), double.NaN);

        /// <summary>Defines the <see cref="IsActive"/> property.</summary>
        public static readonly DirectProperty<MdiWindow, bool> IsActiveProperty =
            AvaloniaProperty.RegisterDirect<MdiWindow, bool>(nameof(IsActive), w => w.IsActive);

        private Control? _titleBar;
        private Button? _minimizeButton;
        private Button? _maximizeButton;
        private Button? _closeButton;
        private readonly List<(Control Part, MdiResizeEdges Edges)> _resizeParts = [];
        private bool _isActive;
        private DragState? _drag;
        private Size? _normalSize;

        static MdiWindow()
        {
            WindowStateProperty.Changed.AddClassHandler<MdiWindow>((w, e) => w.OnWindowStateChanged((MdiWindowState)e.OldValue!, (MdiWindowState)e.NewValue!));
            LeftProperty.Changed.AddClassHandler<MdiWindow>((w, _) => w.Desktop?.InvalidateArrange());
            TopProperty.Changed.AddClassHandler<MdiWindow>((w, _) => w.Desktop?.InvalidateArrange());
            FocusableProperty.OverrideDefaultValue<MdiWindow>(true);
        }

        /// <summary>Creates a window. Give it a <see cref="Title"/> and <see cref="ContentControl.Content"/>, then pass it to <see cref="MdiDesktop.Show(MdiWindow)"/>.</summary>
        public MdiWindow()
        {
            AddHandler(PointerPressedEvent, OnAnyPointerPressed, RoutingStrategies.Tunnel, handledEventsToo: true);
        }

        /// <summary>Raised before the window closes; set <see cref="CancelEventArgs.Cancel"/> to keep it open.</summary>
        public event EventHandler<CancelEventArgs>? Closing;

        /// <summary>Raised after the window has been removed from its desktop.</summary>
        public event EventHandler? Closed;

        /// <summary>Raised when the window becomes the active window of its desktop.</summary>
        public event EventHandler? Activated;

        /// <summary>Raised when another window becomes active or this one is minimized or closed.</summary>
        public event EventHandler? Deactivated;

        /// <summary>Gets or sets the title shown in the title bar and in window lists.</summary>
        public string? Title
        {
            get => GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        /// <summary>Gets or sets the small icon shown at the left of the title bar.</summary>
        public IImage? Icon
        {
            get => GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        /// <summary>Gets or sets whether the window is normal, minimized or maximized.</summary>
        public MdiWindowState WindowState
        {
            get => GetValue(WindowStateProperty);
            set => SetValue(WindowStateProperty, value);
        }

        /// <summary>Gets or sets whether the edges and corners resize the window.</summary>
        public bool CanResize
        {
            get => GetValue(CanResizeProperty);
            set => SetValue(CanResizeProperty, value);
        }

        /// <summary>Gets or sets whether the window can be minimized.</summary>
        public bool CanMinimize
        {
            get => GetValue(CanMinimizeProperty);
            set => SetValue(CanMinimizeProperty, value);
        }

        /// <summary>Gets or sets whether the window can be maximized.</summary>
        public bool CanMaximize
        {
            get => GetValue(CanMaximizeProperty);
            set => SetValue(CanMaximizeProperty, value);
        }

        /// <summary>Gets or sets whether the close button and <see cref="Close"/> close the window.</summary>
        public bool CanClose
        {
            get => GetValue(CanCloseProperty);
            set => SetValue(CanCloseProperty, value);
        }

        /// <summary>Gets or sets the left edge of the window on the desktop in its normal state; NaN lets the desktop place it.</summary>
        public double Left
        {
            get => GetValue(LeftProperty);
            set => SetValue(LeftProperty, value);
        }

        /// <summary>Gets or sets the top edge of the window on the desktop in its normal state; NaN lets the desktop place it.</summary>
        public double Top
        {
            get => GetValue(TopProperty);
            set => SetValue(TopProperty, value);
        }

        /// <summary>Gets whether this is the active window of its desktop.</summary>
        public bool IsActive
        {
            get => _isActive;
            internal set
            {
                if (SetAndRaise(IsActiveProperty, ref _isActive, value))
                {
                    PseudoClasses.Set(PseudoClassActive, value);
                    if (value)
                    {
                        Activated?.Invoke(this, EventArgs.Empty);
                    }
                    else
                    {
                        Deactivated?.Invoke(this, EventArgs.Empty);
                    }
                }
            }
        }

        /// <summary>Gets the desktop the window is shown on, or null before it is shown or after it is closed.</summary>
        public MdiDesktop? Desktop => Parent as MdiDesktop;

        /// <summary>Gets the bounds the window has in its normal state (used to restore it after minimize or maximize).</summary>
        public Rect NormalBounds
        {
            get
            {
                Size size = _normalSize ?? new Size(double.IsNaN(Width) ? 0 : Width, double.IsNaN(Height) ? 0 : Height);
                return new Rect(double.IsNaN(Left) ? 0 : Left, double.IsNaN(Top) ? 0 : Top, size.Width, size.Height);
            }
        }

        /// <summary>Gets the height the theme gives the title bar, used to keep it reachable; 24 before the template is applied.</summary>
        public double TitleBarHeight => _titleBar is { Bounds.Height: > 0 } bar ? bar.Bounds.Height : 24;

        /// <summary>Makes this the active window of its desktop and brings it to the front.</summary>
        public void Activate() => Desktop?.Activate(this);

        /// <summary>Minimizes the window, if <see cref="CanMinimize"/>.</summary>
        public void Minimize()
        {
            if (CanMinimize)
            {
                WindowState = MdiWindowState.Minimized;
            }
        }

        /// <summary>Maximizes the window, if <see cref="CanMaximize"/>.</summary>
        public void Maximize()
        {
            if (CanMaximize)
            {
                WindowState = MdiWindowState.Maximized;
            }
        }

        /// <summary>Returns the window to its normal position and size.</summary>
        public void Restore() => WindowState = MdiWindowState.Normal;

        /// <summary>
        /// Closes the window: raises <see cref="Closing"/> (which may cancel), removes it from the desktop and raises
        /// <see cref="Closed"/>. Returns false when <see cref="CanClose"/> is false or a handler cancelled.
        /// </summary>
        public bool Close()
        {
            if (!CanClose)
            {
                return false;
            }

            CancelEventArgs args = new();
            Closing?.Invoke(this, args);
            if (args.Cancel)
            {
                return false;
            }

            Desktop?.Remove(this);
            Closed?.Invoke(this, EventArgs.Empty);
            return true;
        }

        /// <inheritdoc />
        protected override AutomationPeer OnCreateAutomationPeer() => new MdiWindowAutomationPeer(this);

        /// <inheritdoc />
        protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
        {
            base.OnApplyTemplate(e);
            if (_titleBar is not null)
            {
                _titleBar.PointerPressed -= OnTitleBarPressed;
                _titleBar.PointerMoved -= OnDragMoved;
                _titleBar.PointerReleased -= OnDragReleased;
                _titleBar.PointerCaptureLost -= OnDragCaptureLost;
            }

            UnhookButton(_minimizeButton, OnMinimizeClick);
            UnhookButton(_maximizeButton, OnMaximizeClick);
            UnhookButton(_closeButton, OnCloseClick);
            foreach ((Control part, _) in _resizeParts)
            {
                part.PointerPressed -= OnResizePressed;
                part.PointerMoved -= OnDragMoved;
                part.PointerReleased -= OnDragReleased;
                part.PointerCaptureLost -= OnDragCaptureLost;
            }

            _resizeParts.Clear();

            _titleBar = e.NameScope.Find<Control>(PartTitleBar);
            if (_titleBar is not null)
            {
                _titleBar.PointerPressed += OnTitleBarPressed;
                _titleBar.PointerMoved += OnDragMoved;
                _titleBar.PointerReleased += OnDragReleased;
                _titleBar.PointerCaptureLost += OnDragCaptureLost;
            }

            _minimizeButton = HookButton(e, PartMinimizeButton, OnMinimizeClick);
            _maximizeButton = HookButton(e, PartMaximizeButton, OnMaximizeClick);
            _closeButton = HookButton(e, PartCloseButton, OnCloseClick);

            foreach (string name in ResizePartNames)
            {
                if (e.NameScope.Find<Control>(name) is { } part)
                {
                    _resizeParts.Add((part, ParseEdges(name)));
                    part.PointerPressed += OnResizePressed;
                    part.PointerMoved += OnDragMoved;
                    part.PointerReleased += OnDragReleased;
                    part.PointerCaptureLost += OnDragCaptureLost;
                }
            }
        }

        /// <inheritdoc />
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!e.Handled && e.Key == Key.F4 && e.KeyModifiers == KeyModifiers.Control)
            {
                e.Handled = true;
                Close();
            }
        }

        /// <summary>The names of the resize parts the window looks for in its template.</summary>
        internal static readonly string[] ResizePartNames =
        [
            "PART_ResizeLeft", "PART_ResizeTop", "PART_ResizeRight", "PART_ResizeBottom",
            "PART_ResizeTopLeft", "PART_ResizeTopRight", "PART_ResizeBottomLeft", "PART_ResizeBottomRight",
        ];

        /// <summary>Returns the edges a resize part name stands for.</summary>
        internal static MdiResizeEdges ParseEdges(string partName)
        {
            string edges = partName.StartsWith(PartResizePrefix, StringComparison.Ordinal) ? partName[PartResizePrefix.Length..] : partName;
            MdiResizeEdges result = MdiResizeEdges.None;
            if (edges.Contains("Left", StringComparison.Ordinal))
            {
                result |= MdiResizeEdges.Left;
            }

            if (edges.Contains("Top", StringComparison.Ordinal))
            {
                result |= MdiResizeEdges.Top;
            }

            if (edges.Contains("Right", StringComparison.Ordinal))
            {
                result |= MdiResizeEdges.Right;
            }

            if (edges.Contains("Bottom", StringComparison.Ordinal))
            {
                result |= MdiResizeEdges.Bottom;
            }

            return result;
        }

        private void OnWindowStateChanged(MdiWindowState oldState, MdiWindowState newState)
        {
            // Outside the normal state the desktop decides the size, so the window's own size is parked and restored.
            if (oldState == MdiWindowState.Normal && newState != MdiWindowState.Normal)
            {
                _normalSize = new Size(double.IsNaN(Width) ? Bounds.Width : Width, double.IsNaN(Height) ? Bounds.Height : Height);
                Width = double.NaN;
                Height = double.NaN;
            }
            else if (newState == MdiWindowState.Normal && _normalSize is { } size)
            {
                _normalSize = null;
                Width = size.Width;
                Height = size.Height;
            }

            PseudoClasses.Set(PseudoClassMinimized, newState == MdiWindowState.Minimized);
            PseudoClasses.Set(PseudoClassMaximized, newState == MdiWindowState.Maximized);
            Desktop?.OnWindowStateChanged(this, oldState, newState);
        }

        private void OnAnyPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (Desktop is { } desktop && !IsActive)
            {
                desktop.Activate(this);
            }
        }

        private void OnTitleBarPressed(object? sender, PointerPressedEventArgs e)
        {
            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed || Desktop is not { } desktop)
            {
                return;
            }

            if (e.ClickCount == 2 && WindowState != MdiWindowState.Minimized && CanMaximize)
            {
                WindowState = WindowState == MdiWindowState.Maximized ? MdiWindowState.Normal : MdiWindowState.Maximized;
                e.Handled = true;
                return;
            }

            if (e.ClickCount == 2 && WindowState == MdiWindowState.Minimized)
            {
                Restore();
                e.Handled = true;
                return;
            }

            if (WindowState != MdiWindowState.Normal)
            {
                return;
            }

            StartDrag(e, desktop, MdiResizeEdges.None);
        }

        private void OnResizePressed(object? sender, PointerPressedEventArgs e)
        {
            if (!CanResize || WindowState != MdiWindowState.Normal || Desktop is not { } desktop
                || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed || sender is not Control part)
            {
                return;
            }

            MdiResizeEdges edges = _resizeParts.FirstOrDefault(p => ReferenceEquals(p.Part, part)).Edges;
            if (edges != MdiResizeEdges.None)
            {
                StartDrag(e, desktop, edges);
            }
        }

        private void StartDrag(PointerPressedEventArgs e, MdiDesktop desktop, MdiResizeEdges edges)
        {
            Rect start = new(Left, Top, Bounds.Width, Bounds.Height);
            _drag = new DragState(e.GetPosition(desktop), start, edges);
            e.Pointer.Capture((IInputElement?)e.Source ?? this);
            e.Handled = true;
        }

        private void OnDragMoved(object? sender, PointerEventArgs e)
        {
            if (_drag is not { } drag || Desktop is not { } desktop)
            {
                return;
            }

            Vector delta = e.GetPosition(desktop) - drag.StartPoint;
            Rect bounds = drag.Edges == MdiResizeEdges.None
                ? drag.StartBounds.Translate(delta)
                : MdiLayout.Resize(drag.StartBounds, delta, drag.Edges, new Size(EffectiveMinWidth, EffectiveMinHeight));
            if (drag.Edges == MdiResizeEdges.None)
            {
                bounds = MdiLayout.KeepReachable(bounds, desktop.Bounds.Size, TitleBarHeight);
            }

            Left = bounds.X;
            Top = bounds.Y;
            if (drag.Edges != MdiResizeEdges.None)
            {
                Width = bounds.Width;
                Height = bounds.Height;
            }

            e.Handled = true;
        }

        private void OnDragReleased(object? sender, PointerReleasedEventArgs e)
        {
            if (_drag is not null)
            {
                _drag = null;
                e.Pointer.Capture(null);
                e.Handled = true;
            }
        }

        private void OnDragCaptureLost(object? sender, PointerCaptureLostEventArgs e) => _drag = null;

        private double EffectiveMinWidth => Math.Max(MinWidth, 120);

        private double EffectiveMinHeight => Math.Max(MinHeight, TitleBarHeight + 24);

        private void OnMinimizeClick(object? sender, RoutedEventArgs e)
        {
            e.Handled = true;
            if (WindowState == MdiWindowState.Minimized)
            {
                Restore();
            }
            else
            {
                Minimize();
            }
        }

        private void OnMaximizeClick(object? sender, RoutedEventArgs e)
        {
            e.Handled = true;
            if (WindowState == MdiWindowState.Maximized || WindowState == MdiWindowState.Minimized)
            {
                Restore();
            }
            else
            {
                Maximize();
            }
        }

        private void OnCloseClick(object? sender, RoutedEventArgs e)
        {
            e.Handled = true;
            Close();
        }

        private static Button? HookButton(TemplateAppliedEventArgs e, string name, EventHandler<RoutedEventArgs> handler)
        {
            Button? button = e.NameScope.Find<Button>(name);
            if (button is not null)
            {
                button.Click += handler;
            }

            return button;
        }

        private static void UnhookButton(Button? button, EventHandler<RoutedEventArgs> handler)
        {
            if (button is not null)
            {
                button.Click -= handler;
            }
        }

        private sealed record DragState(Point StartPoint, Rect StartBounds, MdiResizeEdges Edges);
    }
}
