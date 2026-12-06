
using AngouriMath; 

using Mathesis.Solver.Domain.Models; 
using Mathesis.Solver.Application.Interfaces;
using Mathesis.Solver.Application.Results ; 

public sealed class LimitsService : ILimitsService
{
    
    public LimitsResult Limitate (LimitsService problem)
    {
        if ( problem is null )
        {
            throw new ArgumentNullException (nameof(problem)) ;}
            Entity result = problem.Expression.Limit(
            problem.Variable,
            problem.Point
        );

        result = result.Simplify();

        return new LimitResult(
            problem.Expression.ToString(),
            problem.Variable,
            problem.Point,
            result.ToString()
        );
    }}




