using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Dash.Client.ViewModels;
using Dash.Domain;
using Dash.WidgetSdk;

namespace Dash.Client.Views;

public partial class WidgetView : UserControl
{
    public static readonly StyledProperty<WidgetState> StateProperty =
        AvaloniaProperty.Register<WidgetView, WidgetState>(nameof(State));

    private readonly ScaleTransform _scaleTransform = new();
    private readonly TransformGroup _transformGroup = new();
    private readonly TranslateTransform _translateTransform = new();
    private readonly Transitions _translateTransitions;
    private PointerPoint _draggingOrigin;
    private Point _grabOffset;
    private bool _isDragging;
    private bool _isResizing;
    private bool _isPressed = false;
    private GridPlacement _newGridPlacement;
    private Point _position;
    private Control? _widgetHost;
    private DispatcherTimer _longPressTimer = new();

    public WidgetView()
    {
        InitializeComponent();

        _scaleTransform.Transitions = new Transitions
        {
            new DoubleTransition
                { Property = ScaleTransform.ScaleXProperty, Duration = TimeSpan.FromMilliseconds(150) },
            new DoubleTransition { Property = ScaleTransform.ScaleYProperty, Duration = TimeSpan.FromMilliseconds(150) }
        };

        // Only attached on drop, so the widget follows the pointer without lag while dragging
        _translateTransitions = new Transitions
        {
            new DoubleTransition
                { Property = TranslateTransform.XProperty, Duration = TimeSpan.FromMilliseconds(150) },
            new DoubleTransition { Property = TranslateTransform.YProperty, Duration = TimeSpan.FromMilliseconds(150) }
        };

        _transformGroup.Children.Add(_scaleTransform);
        _transformGroup.Children.Add(_translateTransform);
        RenderTransform = _transformGroup;

        PointerPressed += OnPointerPressed;
        PointerReleased += OnPointerReleased;
        PointerMoved += OnPointerMoved;
        PointerCaptureLost += OnPointerCaptureLost;

        _longPressTimer.Interval = TimeSpan.FromMilliseconds(3000);
        _longPressTimer.Tick += TestLongPress;
    }

    public WidgetState State
    {
        get => GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var view = GetView();

        _isPressed = true;
        _longPressTimer.Start();
        
        if (GetModel().MainModel.IsEditMode)
        {
            // We are either resizing or dragging, and the resizing flags are set in OnResizePressed that
            // calls this function after setting them
            if (!_isResizing) _isDragging = true;

            var grid = GetView().GetGrid();
            _draggingOrigin = e.GetCurrentPoint(grid);
            _grabOffset = e.GetPosition(this);
            _newGridPlacement = GetModel().Placement;
            _position = RelativeBounds().Position;

            _scaleTransform.ScaleX = 0.8;
            _scaleTransform.ScaleY = 0.8;
            _translateTransform.Transitions = null;

            var isValidPlacement = GetModel().MainModel.IsPlacementAvailable(_newGridPlacement, GetModel().Placement);

            view.ShowWidgetPreview(_newGridPlacement, isValidPlacement);

            e.Pointer.Capture(this);
        }
        else // Click outside of edit mode
        {
            if (State == WidgetState.Normal) view.MakeWidgetFullscreen(GetModel());
            else if (State == WidgetState.Fullscreen) view.ClearFullscreenWidget();
        }
    }

    public Rect RelativeBounds()
    {
        return this.GetVisualParent()!.Bounds;
    }

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!_isDragging && !_isResizing)
            return;

        var view = GetView();
        var grid = view.GetGrid();
        var pointerPosition = e.GetPosition(grid);
        var delta = pointerPosition - _draggingOrigin.Position;

        if (_isDragging)
        {
            _translateTransform.Y = delta.Y;
            _translateTransform.X = delta.X;
            _newGridPlacement =
                grid.GridPositionFromPixels(pointerPosition.X - _grabOffset.X, pointerPosition.Y - _grabOffset.Y,
                    Bounds.Width, Bounds.Height);
        }
        else if (_isResizing)
        {
            _newGridPlacement =
                grid.GridPositionFromPixels(_position.X, _position.Y,
                    Bounds.Width + delta.X, Bounds.Height + delta.Y);
        }

        var isValidPlacement = GetModel().MainModel.IsPlacementAvailable(_newGridPlacement, GetModel().Placement);
        view.ShowWidgetPreview(_newGridPlacement, isValidPlacement);
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (!_isDragging && !_isResizing) return;

        EndPress();
        EndDrag();
        EndResize();

        e.Pointer.Capture(null);
    }

    private void OnPointerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        EndPress();
        EndDrag();
        EndResize();
    }

    private void EndDrag()
    {
        if (!_isDragging) return;

        _isDragging = false;

        // Glides back together with the panel's cell transition, so the drop is one motion
        _translateTransform.Transitions = _translateTransitions;
        ResetTransforms();

        var view = GetView();
        view.HideWidgetPreview();

        var isValidPlacement = GetModel().MainModel.IsPlacementAvailable(_newGridPlacement, GetModel().Placement);
        if (isValidPlacement) view.MoveWidget(this, _newGridPlacement);
    }

    private void EndPress()
    {
        _isPressed = false;
        _longPressTimer.Stop();
    }

    private void EndResize()
    {
        if (!_isResizing) return;

        _isResizing = false;

        ResetTransforms();

        var view = GetView();
        view.HideWidgetPreview();

        var isValidPlacement = GetModel().MainModel.IsPlacementAvailable(_newGridPlacement, GetModel().Placement);
        if (isValidPlacement) view.MoveWidget(this, _newGridPlacement);
    }

    private DashboardView GetView()
    {
        var view = this.FindAncestorOfType<DashboardView>();
        return view ?? throw new InvalidOperationException("DashboardView not found");
    }

    public WidgetViewModel GetModel()
    {
        return DataContext as WidgetViewModel ??
               throw new InvalidOperationException("WidgetViewModel not found");
    }

    public void OnResizePressed(object? sender, PointerPressedEventArgs e)
    {
        if (!GetModel().MainModel.IsEditMode) return;
        if (_isDragging || _isResizing || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        _isResizing = true;

        OnPointerPressed(sender, e);
        e.Handled = true;
    }

    private void ResetTransforms()
    {
        _translateTransform.X = 0;
        _translateTransform.Y = 0;
        _scaleTransform.ScaleX = 1;
        _scaleTransform.ScaleY = 1;
    }

    public void SetMode(WidgetState mode, WidgetState previousMode)
    {
        Console.WriteLine($"{this} {previousMode} -> {mode}");

        if (mode == WidgetState.Normal)
        {
            ResetTransforms();
        }
        else if (mode == WidgetState.Hidden)
        {
            _scaleTransform.ScaleX = 0;
            _scaleTransform.ScaleY = 0;
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == StateProperty)
            SetMode(change.GetNewValue<WidgetState>(), change.GetOldValue<WidgetState>());
    }

    /// <summary>
    ///     We are using ItemsControl, which injects a ContentPresenter above us, so for certain properties, like z-ordering
    ///     or position, we have to address the ContentPresenter instead of self.
    /// </summary>
    public Control ContentPresenter()
    {
        return this.GetVisualAncestors().First() as Control ??
               throw new InvalidOperationException("DashboardView's visual ascendant not found");
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        _widgetHost = GetModel().Widget.Build();
        WidgetHost.Content = _widgetHost;
    }

    private void TestLongPress(object sender, EventArgs e)
    {
        if(!_isPressed) return;
        
        Console.WriteLine("Long press detected");
    }
}