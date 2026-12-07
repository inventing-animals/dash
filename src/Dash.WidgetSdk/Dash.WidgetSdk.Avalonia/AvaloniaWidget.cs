using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Dash.WidgetSdk;

public abstract class DashAvaloniaWidget : DashWidget
{
    public abstract Control Build();
}

public abstract class DashAvaloniaWidget<TSettings> : DashAvaloniaWidget where TSettings : new()
{
    protected override Type SettingsType { get; } = typeof(TSettings);
    public TSettings Settings => (TSettings)(SettingsObject ??= new TSettings());

}