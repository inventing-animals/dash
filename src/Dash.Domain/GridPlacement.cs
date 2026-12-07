namespace Dash.Domain;

public readonly record struct GridPlacement(int Column, int Row, int CellWidth, int CellHeight)
{
    public int Right => Column + CellWidth;
    public int Bottom => Row + CellHeight;

    public bool Overlaps(GridPlacement other)
    {
        return Column < other.Right && other.Column < Right &&
               Row < other.Bottom && other.Row < Bottom;
    }
}