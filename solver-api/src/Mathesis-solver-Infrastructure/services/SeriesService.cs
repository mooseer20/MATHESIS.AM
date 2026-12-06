using AngouriMath;
using Mathesis.Solver.Application.Interfaces;
using Mathesis.Solver.Application.Results;
using Mathesis.Solver.Domain.Models;

namespace Mathesis.Solver.Infrastructure.Services;

public sealed class SeriesService : ISeriesService
{
    public SeriesResult Sum(Series problem)
    {
        ArgumentNullException.ThrowIfNull(problem);
        Entity index = MathS.Var(problem.IndexVariable);
        Entity upper = problem.UpperBound.HasValue
            ? MathS.FromString(problem.UpperBound.Value.ToString(System.Globalization.CultureInfo.InvariantCulture))
            : MathS.FromString("oo");
        Entity result = MathS.Sum(problem.Expression, index,
            MathS.FromString(problem.LowerBound.ToString(System.Globalization.CultureInfo.InvariantCulture)), upper).Simplify();

        return new SeriesResult(problem.Expression.ToString(), problem.IndexVariable,
            problem.LowerBound, problem.UpperBound, result.ToString());
    }
}
