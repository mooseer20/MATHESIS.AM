using AngouriMath;
using Mathesis.Solver.Application.Interfaces;
using Mathesis.Solver.Application.Results;
using Mathesis.Solver.Domain.Models;

namespace Mathesis.Solver.Infrastructure.Services;

public sealed class MultiIntegralService : IMultiIntegralService
{
    public MultiIntegralResult Integrate(MultiIntegral problem)
    {
        ArgumentNullException.ThrowIfNull(problem);
        Entity result = problem.Expression;

        for (int i = 0; i < problem.Variables.Count; i++)
        {
            Entity variable = MathS.Var(problem.Variables[i]);
            Entity antiderivative = result.Integrate(problem.Variables[i]);
            Entity lower = MathS.FromString(problem.LowerBounds[i].ToString(System.Globalization.CultureInfo.InvariantCulture));
            Entity upper = MathS.FromString(problem.UpperBounds[i].ToString(System.Globalization.CultureInfo.InvariantCulture));
            result = antiderivative.Substitute(variable, upper) - antiderivative.Substitute(variable, lower);
        }

        return new MultiIntegralResult(problem.Expression.ToString(), problem.Variables,
            problem.LowerBounds, problem.UpperBounds, result.Simplify().ToString());
    }
}
