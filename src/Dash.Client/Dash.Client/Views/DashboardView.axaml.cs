using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;
using Dash.Client.ViewModels;
using Dash.Domain;

namespace Dash.Client.Views;

public partial class DashboardView : UserControl
{
    private readonly Border _widgetPositionPreview = new();

    public DashboardView()
    {
        InitializeComponent();

        Loaded += (_, _) => { CreateWidgetPreview(); };
    }

    private void CreateWidgetPreview()
    {
        _widgetPositionPreview.Background = Brushes.DarkSlateGray;
        _widgetPositionPreview.ZIndex = -1; // Show below the widget
        _widgetPositionPreview.IsVisible = false;
        _widgetPositionPreview.IsHitTestVisible = false;
        _widgetPositionPreview.CornerRadius = new CornerRadius(8); // TODO: Provide real value

        var grid = GetGrid();
        if (!grid.Children.Contains(_widgetPositionPreview))
        {
            WidgetGridPanel.SetCells(_widgetPositionPreview, new GridPlacement(0, 0, 1, 1));
            grid.Children.Add(_widgetPositionPreview);
        }
    }

    public WidgetGridPanel GetGrid()
    {
        return WidgetItems.ItemsPanelRoot as WidgetGridPanel ??
               throw new InvalidOperationException("DashboardView requires a WidgetGridPanel");
    }

    public MainViewModel GetModel()
    {
        return DataContext as MainViewModel ??
               throw new InvalidOperationException("DashboardView requires a MainViewModel");
    }

    public void ShowWidgetPreview(GridPlacement placement, bool validPlacement)
    {
        _widgetPositionPreview.IsVisible = true;
        _widgetPositionPreview.Background = validPlacement ? Brushes.DarkSlateGray : Brushes.DarkRed;
        WidgetGridPanel.SetCells(_widgetPositionPreview, placement);
    }

    public void HideWidgetPreview()
    {
        _widgetPositionPreview.IsVisible = false;
    }

    public void MoveWidget(WidgetView widget, GridPlacement placement)
    {
        GetModel().MoveWidget(widget.GetModel(), placement);
    }

    public IEnumerable<WidgetView> Widgets()
    {
        return this.GetVisualDescendants().OfType<WidgetView>();
    }

    public void MakeWidgetFullscreen(WidgetViewModel widget)
    {
        GetModel().MakeWidgetFullscreen(widget);
    }

    public void ClearFullscreenWidget()
    {
        GetModel().ClearFullscreenWidget();
    }
}