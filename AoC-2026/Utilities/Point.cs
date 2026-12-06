namespace AoC_2026.Utilities;

public class Point(int x, int y) : IEquatable<Point>
{
    public readonly int X = x;
    public readonly int Y = y;
    
    public override bool Equals(object? obj) => obj != null && obj.GetType() == GetType() && Equals((Point)obj);
    public bool Equals(Point? other) => other != null && X == other.X && Y == other.Y;

    public override int GetHashCode() => HashCode.Combine(X, Y);
    public static bool operator ==(Point? left, Point? right) => Equals(left, right);
    public static bool operator !=(Point? left, Point? right) => !Equals(left, right);
}