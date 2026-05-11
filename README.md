# Quadratic Equation Solver with xUnit Tests

This solution contains:

- `src/QuadraticEquation` - console application and quadratic equation solver
- `tests/QuadraticEquation.Tests` - xUnit test project

## Run the program

```bash
dotnet run --project src/QuadraticEquation
```

## Run the unit tests

```bash
dotnet test
```

## Test cases covered

- No real roots
- One real root
- Two real roots
- Invalid quadratic equation when coefficient `a` is zero

The tests use xUnit `[Theory]` and `[InlineData]` for different input data sets.
