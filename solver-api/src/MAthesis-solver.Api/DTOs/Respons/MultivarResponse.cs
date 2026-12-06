namespace Mathesis.Solver.Api.DTOs.Responses;

public sealed class MultivarResponse
{
    public string Expression { get; }
    public IReadOnlyList<string> Variables { get; }
    public string Result { get; }

    public MultivarResponse(string expression, IReadOnlyList<string> variables, string result)
    {
        Expression = expression;
        Variables = variables;
        Result = result;
    }
}
