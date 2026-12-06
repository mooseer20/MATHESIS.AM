namespace Mathesis.Solver.Api.DTOs.Requests;

public sealed class MultivarRequest
{
    public string Expression { get; init; } = string.Empty;
    public List<string> Variables { get; init; } = [];
}
