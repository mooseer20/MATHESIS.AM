namespace Mathesis.Solver.Application.Results;

public sealed class MultivarResult
{
    public string Expression { get; }
    public IReadOnlyList<string> Variables { get; }
    public string Result { get; }

    public MultivarResult(string expression, IReadOnlyList<string> variables, string result)
    {
        Expression = expression;
        Variables = variables;
        Result = result;
    }
}
