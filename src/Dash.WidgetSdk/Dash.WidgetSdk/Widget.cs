using System.Text.Json;

namespace Dash.WidgetSdk;

public abstract class DashWidget
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    public abstract WidgetDefinition Definition { get; init; }
    
    /// <summary>
    /// When set to null, the widget has no settings
    /// </summary>
    protected virtual Type? SettingsType => null;
    protected object? SettingsObject { get; set; }

    protected virtual void OnSettingsChanged()
    {
    }
    
    public void LoadSettings(JsonElement json)
    {
        if (SettingsType is null) return;
        try
        {
            SettingsObject = json.Deserialize(SettingsType, JsonOptions);
        }
        catch (JsonException)
        {
            SettingsObject = null;
        }
        
        SettingsObject ??= Activator.CreateInstance(SettingsType);
        
        OnSettingsChanged();
        Console.WriteLine($"Settings loaded for {Definition.Name}: {SettingsObject}");
    }

    public JsonElement? SaveSettings()
    {
        if (SettingsType is null) return null;
        return JsonSerializer.SerializeToElement(SettingsObject, JsonOptions);
    }
}