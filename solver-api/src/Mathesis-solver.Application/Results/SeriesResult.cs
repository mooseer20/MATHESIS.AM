namespace Mathesis.Solver.Application.Results;

public sealed class SeriesResult
{
    public string Expression { get; }
    public string IndexVariable { get; }
    public int LowerBound { get; }
    public int? UpperBound { get; }
    public string Result { get; }

    public SeriesResult(string expression, string indexVariable, int lowerBound, int? upperBound, string result)
    {
        Expression = expression;
        IndexVariable = indexVariable;
        LowerBound = lowerBound;
        UpperBound = upperBound;
        Result = result;
    }
}
