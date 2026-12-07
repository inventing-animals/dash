using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using Dash.Domain;
using Dash.WidgetSdk;

namespace Dash.Client.ViewModels;

public enum WidgetState
{
    Normal,
    Fullscreen,
    Hidden
}

public partial class WidgetViewModel : ObservableObject
{
    public WidgetViewModel(MainViewModel mainModel)
    {
        MainModel = mainModel;
    }

    public MainViewModel MainModel { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayPlacement))]
    [NotifyPropertyChangedFor(nameof(PlacementSpace))]
    public partial WidgetState State { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayPlacement))]
    [NotifyPropertyChangedFor(nameof(PlacementSpace))]
    public partial GridPlacement Placement { get; internal set; }

    public required DashAvaloniaWidget Widget { get; init; }

    [ObservableProperty] public partial bool ShowDebugOverlay { get; set; } = false;

    public GridPlacement DisplayPlacement
    {
        get
        {
            if (State == WidgetState.Fullscreen)
                return new GridPlacement(0, 0, MainModel.GridColumns, MainModel.GridRows);

            return Placement;
        }
    }

    public Rect PlacementSpace
    {
        get
        {
            if (State == WidgetState.Fullscreen) return new Rect(0, 0, 0, 0);
            return MainModel.PlacementSpace(Placement);
        }
    }

    // We call this when other widgets around it change placement, or if the grid changes size
    public void RefreshLayout()
    {
        OnPropertyChanged(nameof(DisplayPlacement));
        OnPropertyChanged(nameof(PlacementSpace));
    }
}