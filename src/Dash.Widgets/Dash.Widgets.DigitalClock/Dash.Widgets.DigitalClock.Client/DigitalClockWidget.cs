using Avalonia.Controls;
using Dash.Widgets.DigitalClock.Client;
using Dash.WidgetSdk;

public class DigitalClockWidget : DashAvaloniaWidget
{
    public override WidgetDefinition Definition { get; init; } = new()
    {
        Name = "Digital Clock",
        Description = "Displays the current time in 24-hour format",
        TypeId = "Dash.DigitalClock"
    };

    public override Control Build()
    {
        return new DigitalClockWidgetControl();
    }
}