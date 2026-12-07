using Avalonia.Controls;
using Dash.WidgetSdk;

namespace Dash.Widgets.Picture.Client;

public class PictureWidget : DashAvaloniaWidget<PictureWidgetSettings>
{
    private PictureWidgetControl? _control;

    public override WidgetDefinition Definition { get; init; } = new()
    {
        Name = "Picture",
        Description = "Show a picture",
        TypeId = "Dash.Picture"
    };

    public override Control Build()
    {
        if(_control != null) return _control;
        _control = new PictureWidgetControl(Settings);
        return _control;
    }

    protected override void OnSettingsChanged()
    {
        Console.WriteLine($"Settings changed for me: {Definition.Name}: {SettingsObject}");
        _control?.SetSource(Settings.PictureUrl);
    }
}