using AngouriMath;
using Mathesis.Solver.Domain.Models;
using Mathesis.Solver.Application.Interfaces;
using Mathesis.Solver.Application.Results;

namespace Mathesis.Solver.Infrastructure.Services;

public sealed class LimitsService : ILimitsService
{
    public LimitsResult Limitate(Limits problem)
    {
        if (problem is null)
            throw new ArgumentNullException(nameof(problem));

        Entity result = problem.Expression.Limit(
            problem.Variable,
            problem.Point
        ).Simplify();

        return new LimitsResult(
            problem.Expression.ToString(),
            problem.Variable,
            problem.Point,
            result.ToString()
        );
    }
}