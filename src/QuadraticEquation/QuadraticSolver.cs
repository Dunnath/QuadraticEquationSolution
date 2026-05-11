namespace QuadraticEquation;

public static class QuadraticSolver
{
    public static QuadraticResult Solve(double a, double b, double c)
    {
        if (a == 0)
        {
            throw new ArgumentException("Coefficient 'a' must not be zero for a quadratic equation.", nameof(a));
        }

        double discriminant = (b * b) - (4 * a * c);

        if (discriminant < 0)
        {
            return new QuadraticResult(RootType.NoRealRoots, discriminant, Array.Empty<double>());
        }

        if (discriminant == 0)
        {
            double root = -b / (2 * a);
            return new QuadraticResult(RootType.OneRealRoot, discriminant, new[] { root });
        }

        double sqrtD = Math.Sqrt(discriminant);
        double root1 = (-b - sqrtD) / (2 * a);
        double root2 = (-b + sqrtD) / (2 * a);

        double[] roots = new[] { root1, root2 };
        Array.Sort(roots);

        return new QuadraticResult(RootType.TwoRealRoots, discriminant, roots);
    }
}
