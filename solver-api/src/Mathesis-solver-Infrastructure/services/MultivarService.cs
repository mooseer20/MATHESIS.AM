using AngouriMath;
using Mathesis.Solver.Application.Interfaces;
using Mathesis.Solver.Application.Results;
using Mathesis.Solver.Domain.Models;

namespace Mathesis.Solver.Infrastructure.Services;

public sealed class MultivarService : IMultivarService
{
    public MultivarResult Differentiate(Multivar problem)
    {
        ArgumentNullException.ThrowIfNull(problem);

        Entity result = problem.Expression;
        foreach (string variable in problem.Variables)
            result = result.Differentiate(variable);

        return new MultivarResult(
            problem.Expression.ToString(),
            problem.Variables,
            result.Simplify().ToString());
    }
}
