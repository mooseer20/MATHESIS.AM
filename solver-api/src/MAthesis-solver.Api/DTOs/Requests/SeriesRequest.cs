namespace Mathesis.Solver.Api.DTOs.Requests;

public sealed class SeriesRequest
{
    public string Expression { get; init; } = string.Empty;
    public string IndexVariable { get; init; } = string.Empty;
    public int LowerBound { get; init; }
    public int? UpperBound { get; init; }
}
