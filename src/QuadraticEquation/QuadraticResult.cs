namespace QuadraticEquation;

public sealed class QuadraticResult
{
    public QuadraticResult(RootType rootType, double discriminant, IReadOnlyList<double> roots)
    {
        RootType = rootType;
        Discriminant = discriminant;
        Roots = roots;
    }

    public RootType RootType { get; }
    public double Discriminant { get; }
    public IReadOnlyList<double> Roots { get; }
}
