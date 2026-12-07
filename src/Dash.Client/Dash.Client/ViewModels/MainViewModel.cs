using System.Collections.ObjectModel;
using System.Text.Json;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dash.Domain;
using Dash.Widgets.Picture.Client;

namespace Dash.Client.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private WidgetViewModel? _fullscreenWidget;

    public MainViewModel()
    {
        LoadMockWidgets();
    }

    [ObservableProperty] public partial bool IsEditMode { get; set; }
    [ObservableProperty] public partial bool ShowDebugPanel { get; set; }

    public ObservableCollection<WidgetViewModel> VisibleWidgets { get; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveRowCommand))]
    public partial int GridRows { get; set; } = 20;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveColumnCommand))]
    public partial int GridColumns { get; set; } = 40;

    [ObservableProperty] public partial Thickness GridMargins { get; set; } = new(10);

    [ObservableProperty] public partial double GridRowSpacing { get; set; } = 10.0;

    [ObservableProperty] public partial double GridColumnSpacing { get; set; } = 10.0;

    [ObservableProperty] public partial bool DebugShowGridLines { get; set; } = false;

    public int MaxUsedRow =>
        VisibleWidgets.Select(w => w.Placement.Row + w.Placement.CellHeight).DefaultIfEmpty(0).Max();

    public int MaxUsedColumn =>
        VisibleWidgets.Select(w => w.Placement.Column + w.Placement.CellWidth).DefaultIfEmpty(0).Max();

    private void LoadMockWidgets()
    {
        AddWidget(new WidgetViewModel(this)
        {
            Placement = new GridPlacement
            {
                Row = 2,
                Column = 1,
                CellWidth = 5,
                CellHeight = 6
            },
            Widget = new DigitalClockWidget()
        });
        
        var pictureWidget = new PictureWidget();
        var pictureSettings = JsonSerializer.SerializeToElement(new PictureWidgetSettings
        {
            PictureUrl = @"C:\Users\Vak\Desktop\2_12_480x480.webp"
        });
        pictureWidget.LoadSettings(pictureSettings);
        
        AddWidget(new WidgetViewModel(this)
        {
            Placement = new GridPlacement
            {
                Row = 2,
                Column = 7,
                CellWidth = 5,
                CellHeight = 6
            },
            Widget = pictureWidget
        });
    }

    public void MoveWidget(WidgetViewModel widget, GridPlacement placement)
    {
        widget.Placement = placement;
        RemoveColumnCommand.NotifyCanExecuteChanged();
        RemoveRowCommand.NotifyCanExecuteChanged();

        // Notify placement of all other widgets
        // TODO: Is it the right place?
        foreach (var otherWidget in VisibleWidgets)
            if (otherWidget != widget)
                otherWidget.RefreshLayout();
    }

    private void AddWidget(WidgetViewModel widget)
    {
        VisibleWidgets.Add(widget);
    }

    [RelayCommand]
    private void AddColumn()
    {
        GridColumns++;
        RefreshLayoutForAllWidgets();
    }

    [RelayCommand]
    private void AddRow()
    {
        GridRows++;
        RefreshLayoutForAllWidgets();
    }

    private bool CanRemoveColumn()
    {
        return GridColumns > 1 && GridColumns > MaxUsedColumn;
    }

    private bool CanRemoveRow()
    {
        return GridRows > 1 && GridRows > MaxUsedRow;
    }

    [RelayCommand(CanExecute = nameof(CanRemoveColumn))]
    private void RemoveColumn()
    {
        GridColumns--;
        RefreshLayoutForAllWidgets();
    }

    [RelayCommand(CanExecute = nameof(CanRemoveRow))]
    private void RemoveRow()
    {
        GridRows--;
        RefreshLayoutForAllWidgets();
    }

    public void MakeWidgetFullscreen(WidgetViewModel widget)
    {
        widget.State = WidgetState.Fullscreen;
        _fullscreenWidget = widget;

        foreach (var otherWidget in VisibleWidgets)
            if (widget != otherWidget)
                otherWidget.State = WidgetState.Hidden;
    }

    public void ClearFullscreenWidget()
    {
        if (_fullscreenWidget is null) return;

        _fullscreenWidget.State = WidgetState.Normal;

        foreach (var otherWidget in VisibleWidgets)
            if (otherWidget.State == WidgetState.Hidden)
                otherWidget.State = WidgetState.Normal;

        _fullscreenWidget = null;
    }

    // Space not occupied by other widgets left of this placement (using Placement, not DisplayPlacement)
    public Rect PlacementSpace(GridPlacement placement)
    {
        var resultLeft = placement.Column;
        var resultRight = GridColumns - placement.Column - placement.CellWidth;
        var resultTop = placement.Row;
        var resultBottom = GridRows - placement.Row - placement.CellHeight;

        foreach (var otherWidget in VisibleWidgets)
        {
            if (otherWidget.Placement == placement) continue;

            // In the horizontal direction
            if (otherWidget.Placement.Row + otherWidget.Placement.CellHeight > placement.Row &&
                otherWidget.Placement.Row < placement.Row + placement.CellHeight)
            {
                var spaceLeft = placement.Column - otherWidget.Placement.Column - otherWidget.Placement.CellWidth;
                var spaceRight = otherWidget.Placement.Column - placement.Column - placement.CellWidth;

                if (spaceLeft >= 0 && spaceLeft < resultLeft) resultLeft = spaceLeft;
                if (spaceRight >= 0 && spaceRight < resultRight) resultRight = spaceRight;
            }

            // In the vertical direction
            if (otherWidget.Placement.Column + otherWidget.Placement.CellWidth > placement.Column &&
                otherWidget.Placement.Column < placement.Column + placement.CellWidth)
            {
                var spaceTop = placement.Row - otherWidget.Placement.Row - otherWidget.Placement.CellHeight;
                var spaceBottom = otherWidget.Placement.Row - placement.Row - placement.CellHeight;

                if (spaceTop >= 0 && spaceTop < resultTop) resultTop = spaceTop;
                if (spaceBottom >= 0 && spaceBottom < resultBottom) resultBottom = spaceBottom;
            }
        }

        return new Rect(resultLeft, resultTop, resultRight, resultBottom);
    }

    public void RefreshLayoutForAllWidgets()
    {
        foreach (var widget in VisibleWidgets) widget.RefreshLayout();
    }

    [RelayCommand]
    public void AddRandomWidget()
    {
        var randomWidth = Random.Shared.Next(3, 6);
        var randomHeight = Random.Shared.Next(3, 6);

        var newPlacement = AvailablePlacement(randomWidth, randomHeight);

        AddWidget(new WidgetViewModel(this)
        {
            Placement = (GridPlacement)newPlacement!,
            Widget = new DigitalClockWidget()
        });
    }

    // TODO: We could probably also add minimum acceptable size
    // TODO: Or should we specify pixels as well? For new widgets?
    public GridPlacement? AvailablePlacement(int widthInCells, int heightInCells)
    {
        for (var c = 0; c < GridColumns - widthInCells; c++)
        for (var r = 0; r < GridRows - heightInCells; r++)
            if (IsPlacementAvailable(new GridPlacement(c, r, widthInCells, heightInCells)))
                return new GridPlacement(c, r, widthInCells, heightInCells);

        // No safe place available
        return null;
    }

    public bool IsPlacementAvailable(GridPlacement placement, GridPlacement? ignorePlacement = null)
    {
        foreach (var widget in VisibleWidgets)
        {
            if (ignorePlacement != null && widget.Placement == ignorePlacement) continue;
            if (widget.Placement.Overlaps(placement))
                return false;
        }

        return true;
    }
}