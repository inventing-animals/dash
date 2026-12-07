namespace Dash.WidgetSdk;

public sealed record WidgetDefinition
{
    public required string TypeId { get; init; }

    // TODO: Internalization
    public required string Name { get; init; }
    public required string Description { get; init; }
}