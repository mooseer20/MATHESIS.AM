namespace Mathesis.Solver.Application.Results;

public sealed class MultiIntegralResult
{
    public string Expression { get; }
    public IReadOnlyList<string> Variables { get; }
    public IReadOnlyList<double> LowerBounds { get; }
    public IReadOnlyList<double> UpperBounds { get; }
    public string Result { get; }

    public MultiIntegralResult(string expression, IReadOnlyList<string> variables, IReadOnlyList<double> lowerBounds, IReadOnlyList<double> upperBounds, string result)
    {
        Expression = expression;
        Variables = variables;
        LowerBounds = lowerBounds;
        UpperBounds = upperBounds;
        Result = result;
    }
}
