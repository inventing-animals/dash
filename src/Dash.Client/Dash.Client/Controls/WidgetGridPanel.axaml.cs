using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Dash.Client.Controls;
using Dash.Domain;

namespace Dash.Client.Views;

public partial class WidgetGridPanel : Panel
{
    public static readonly StyledProperty<int> RowsProperty =
        AvaloniaProperty.Register<WidgetGridPanel, int>(nameof(Rows), 1);

    public static readonly StyledProperty<int> ColumnsProperty =
        AvaloniaProperty.Register<WidgetGridPanel, int>(nameof(Columns), 1);

    public static readonly StyledProperty<double> RowSpacingProperty =
        AvaloniaProperty.Register<WidgetGridPanel, double>(nameof(RowSpacing));

    public static readonly StyledProperty<double> ColumnSpacingProperty =
        AvaloniaProperty.Register<WidgetGridPanel, double>(nameof(ColumnSpacing));

    public static readonly StyledProperty<bool> DebugShowGridLinesProperty =
        AvaloniaProperty.Register<WidgetGridPanel, bool>(nameof(DebugShowGridLines));

    public static readonly AttachedProperty<double> ColumnProperty =
        AvaloniaProperty.RegisterAttached<WidgetGridPanel, Control, double>("Column");

    public static readonly AttachedProperty<double> RowProperty =
        AvaloniaProperty.RegisterAttached<WidgetGridPanel, Control, double>("Row");

    public static readonly AttachedProperty<double> ColumnSpanProperty =
        AvaloniaProperty.RegisterAttached<WidgetGridPanel, Control, double>("ColumnSpan");

    public static readonly AttachedProperty<double> RowSpanProperty =
        AvaloniaProperty.RegisterAttached<WidgetGridPanel, Control, double>("RowSpan");

    private WidgetGridDebugOverlay? _debugOverlay;

    static WidgetGridPanel()
    {
        AffectsParentArrange<WidgetGridPanel>(ColumnProperty, RowProperty, ColumnSpanProperty, RowSpanProperty);
        AffectsArrange<WidgetGridPanel>(RowsProperty, ColumnsProperty, RowSpacingProperty, ColumnSpacingProperty);
    }

    public int Rows
    {
        get => GetValue(RowsProperty);
        set => SetValue(RowsProperty, value);
    }

    public int Columns
    {
        get => GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    public double RowSpacing
    {
        get => GetValue(RowSpacingProperty);
        set => SetValue(RowSpacingProperty, value);
    }

    public double ColumnSpacing
    {
        get => GetValue(ColumnSpacingProperty);
        set => SetValue(ColumnSpacingProperty, value);
    }

    public bool DebugShowGridLines
    {
        get => GetValue(DebugShowGridLinesProperty);
        set => SetValue(DebugShowGridLinesProperty, value);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        foreach (var child in Children)
        {
            var cells = GetCells(child);
            if (cells.Width <= 0 || cells.Height <= 0)
                throw new InvalidOperationException(
                    $"{child.GetType().Name} has invalid cells {cells}");

            var pixelRect = PixelRectFromCells(cells, finalSize);

            child.Arrange(new Rect(pixelRect.X, pixelRect.Y, Math.Max(0, pixelRect.Width),
                Math.Max(0, pixelRect.Height)));
        }

        _debugOverlay?.InvalidateVisual();
        return finalSize;
    }

    // Cells are fractional while a transition is running, e.g. column 2.5.
    public Rect PixelRectFromCells(Rect cells, Size size)
    {
        var cellWidth = CellWidth(size);
        var cellHeight = CellHeight(size);

        var x = cells.X * cellWidth + ColumnSpacing * cells.X;
        var y = cells.Y * cellHeight + RowSpacing * cells.Y;
        var width = cells.Width * cellWidth + ColumnSpacing * (cells.Width - 1);
        var height = cells.Height * cellHeight + RowSpacing * (cells.Height - 1);

        return new Rect(x, y, width, height);
    }

    public GridPlacement GridPositionFromPixels(double x, double y, double width = 0, double height = 0)
    {
        var cellWidth = CellWidth(Bounds.Size);
        var cellHeight = CellHeight(Bounds.Size);

        // Adding spacing makes the gap count as the following cell.
        var column = (int)Math.Floor((x + ColumnSpacing) / (cellWidth + ColumnSpacing));
        var row = (int)Math.Floor((y + RowSpacing) / (cellHeight + RowSpacing));

        // Snap pixel dimensions to the nearest cell span, including the gaps between cells.
        var widthInCells = Math.Clamp(
            (int)Math.Round((width + ColumnSpacing) / (cellWidth + ColumnSpacing)), 1, Columns);
        var heightInCells = Math.Clamp(
            (int)Math.Round((height + RowSpacing) / (cellHeight + RowSpacing)), 1, Rows);

        return new GridPlacement(
            Math.Clamp(column, 0, Columns - widthInCells),
            Math.Clamp(row, 0, Rows - heightInCells),
            widthInCells,
            heightInCells);
    }

    public double CellWidth(Size size)
    {
        return (size.Width - ColumnSpacing * (Columns - 1)) / Columns;
    }

    public double CellHeight(Size size)
    {
        return (size.Height - RowSpacing * (Rows - 1)) / Rows;
    }

    public static Rect GetCells(Control c)
    {
        return new Rect(c.GetValue(ColumnProperty), c.GetValue(RowProperty),
            c.GetValue(ColumnSpanProperty), c.GetValue(RowSpanProperty));
    }

    public static void SetCells(Control c, GridPlacement placement)
    {
        c.SetValue(ColumnProperty, placement.Column);
        c.SetValue(RowProperty, placement.Row);
        c.SetValue(ColumnSpanProperty, placement.CellWidth);
        c.SetValue(RowSpanProperty, placement.CellHeight);
    }

    public static void ClearCells(Control c)
    {
        c.ClearValue(ColumnProperty);
        c.ClearValue(RowProperty);
        c.ClearValue(ColumnSpanProperty);
        c.ClearValue(RowSpanProperty);
    }


    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.Property == DebugShowGridLinesProperty) UpdateShowDebugOverlay();
    }

    private void UpdateShowDebugOverlay()
    {
        if (DebugShowGridLines)
        {
            _debugOverlay = new WidgetGridDebugOverlay(this);
            AdornerLayer.SetAdorner(this, _debugOverlay);
        }
        else
        {
            AdornerLayer.SetAdorner(this, null);
            _debugOverlay = null;
        }
    }
}