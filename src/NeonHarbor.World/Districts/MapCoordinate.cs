namespace NeonHarbor.World.Districts;

public readonly record struct MapCoordinate(float X, float Y, float Z = 0f)
{
    public static MapCoordinate Origin => new(0f, 0f, 0f);
}
