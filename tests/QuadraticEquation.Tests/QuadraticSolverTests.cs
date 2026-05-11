using Xunit;

namespace QuadraticEquation.Tests;

public sealed class QuadraticSolverTests
{
    private const int Precision = 6;

    [Theory]
    [InlineData(1, 0, 1)]      // x^2 + 1 = 0
    [InlineData(2, 1, 3)]      // 2x^2 + x + 3 = 0
    [InlineData(5, -2, 4)]     // 5x^2 - 2x + 4 = 0
    public void Solve_WhenDiscriminantIsNegative_ReturnsNoRealRoots(double a, double b, double c)
    {
        QuadraticResult result = QuadraticSolver.Solve(a, b, c);

        Assert.Equal(RootType.NoRealRoots, result.RootType);
        Assert.True(result.Discriminant < 0);
        Assert.Empty(result.Roots);
    }

    [Theory]
    [InlineData(1, 2, 1, -1)]       // x^2 + 2x + 1 = 0
    [InlineData(1, -4, 4, 2)]       // x^2 - 4x + 4 = 0
    [InlineData(4, 4, 1, -0.5)]     // 4x^2 + 4x + 1 = 0
    public void Solve_WhenDiscriminantIsZero_ReturnsOneRealRoot(
        double a,
        double b,
        double c,
        double expectedRoot)
    {
        QuadraticResult result = QuadraticSolver.Solve(a, b, c);

        Assert.Equal(RootType.OneRealRoot, result.RootType);
        Assert.Equal(0, result.Discriminant, Precision);
        double actualRoot = Assert.Single(result.Roots);
        Assert.Equal(expectedRoot, actualRoot, Precision);
    }

    [Theory]
    [InlineData(1, -3, 2, 1, 2)]      // x^2 - 3x + 2 = 0
    [InlineData(1, 5, 6, -3, -2)]     // x^2 + 5x + 6 = 0
    [InlineData(2, -7, 3, 0.5, 3)]    // 2x^2 - 7x + 3 = 0
    public void Solve_WhenDiscriminantIsPositive_ReturnsTwoRealRoots(
        double a,
        double b,
        double c,
        double expectedRoot1,
        double expectedRoot2)
    {
        QuadraticResult result = QuadraticSolver.Solve(a, b, c);

        Assert.Equal(RootType.TwoRealRoots, result.RootType);
        Assert.True(result.Discriminant > 0);
        Assert.Collection(
            result.Roots,
            root => Assert.Equal(expectedRoot1, root, Precision),
            root => Assert.Equal(expectedRoot2, root, Precision));
    }

    [Fact]
    public void Solve_WhenCoefficientAIsZero_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => QuadraticSolver.Solve(0, 2, 1));

        Assert.Contains("must not be zero", exception.Message);
    }
}
