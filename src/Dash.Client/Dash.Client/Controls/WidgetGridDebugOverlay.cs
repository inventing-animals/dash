using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Dash.Client.Views;

namespace Dash.Client.Controls;

internal class WidgetGridDebugOverlay : Control
{
    private static readonly Pen GridPen = new(Brushes.Red);
    private readonly WidgetGridPanel _panel;

    public WidgetGridDebugOverlay(WidgetGridPanel parent)
    {
        _panel = parent;
        IsHitTestVisible = false;
    }

    public override void Render(DrawingContext context)
    {
        for (var row = 0; row < _panel.Rows; row++)
        for (var col = 0; col < _panel.Columns; col++)
        {
            var rect = _panel.PixelRectFromCells(new Rect(col, row, 1, 1), _panel.Bounds.Size);
            context.DrawRectangle(null, GridPen, rect);
        }
    }
}