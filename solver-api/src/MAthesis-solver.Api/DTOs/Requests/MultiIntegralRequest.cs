namespace Mathesis.Solver.Api.DTOs.Requests;

public sealed class MultiIntegralRequest
{
    public string Expression { get; init; } = string.Empty;
    public List<string> Variables { get; init; } = [];
    public List<double> LowerBounds { get; init; } = [];
    public List<double> UpperBounds { get; init; } = [];
}
