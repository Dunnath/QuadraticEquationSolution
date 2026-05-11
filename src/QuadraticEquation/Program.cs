using QuadraticEquation;

Console.WriteLine("Quadratic equation solver: ax^2 + bx + c = 0");

try
{
    Console.Write("Enter a: ");
    double a = ReadDouble();

    Console.Write("Enter b: ");
    double b = ReadDouble();

    Console.Write("Enter c: ");
    double c = ReadDouble();

    QuadraticResult result = QuadraticSolver.Solve(a, b, c);

    Console.WriteLine($"Discriminant: {result.Discriminant}");
    Console.WriteLine($"Result: {result.RootType}");

    if (result.Roots.Count == 0)
    {
        Console.WriteLine("No real roots.");
    }
    else
    {
        for (int i = 0; i < result.Roots.Count; i++)
        {
            Console.WriteLine($"x{i + 1} = {result.Roots[i]}");
        }
    }
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Input error: {ex.Message}");
}
catch (FormatException)
{
    Console.WriteLine("Input error: please enter valid numeric values.");
}

static double ReadDouble()
{
    string? input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input))
    {
        throw new FormatException();
    }

    return double.Parse(input);
}
