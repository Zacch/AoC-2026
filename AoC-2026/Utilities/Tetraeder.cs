namespace AoC_2026.Utilities;

class Tetraeder : IEquatable<Tetraeder>
{
    public readonly Point P0;
    public readonly Point P1;
    public readonly Point P2;
    public readonly Point P3;
    public readonly List<Point> Points;

    public Tetraeder(Point p0, Point p1, Point p2, Point p3)
    {
        P0 = p0;
        P1 = p1;
        P2 = p2;
        P3 = p3;
        Points = [p0, p1, p2, p3];
        if (Points.Distinct().Count() != 4) throw new ArgumentException("This is not a tetraeder");
    }

    public override bool Equals(object? obj) => obj != null && obj.GetType() == GetType() && Equals((Tetraeder)obj);
    public bool Equals(Tetraeder? other) => other != null &&
                                            Points.Contains(other.P0) && Points.Contains(other.P1) && 
                                            Points.Contains(other.P2) && Points.Contains(other.P3);

    public override int GetHashCode() => HashCode.Combine(P0, P1, P2, P3);
    public static bool operator ==(Tetraeder? left, Tetraeder? right) => Equals(left, right);
    public static bool operator !=(Tetraeder? left, Tetraeder? right) => !Equals(left, right);
}