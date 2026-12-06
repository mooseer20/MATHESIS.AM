

using AngouriMath; 
using Mathesis.Solver.Application.Results; 
using Mathesis.Solver.Domain.Models;
using Mathesis.Solver.Application.Interfaces;  

namespace Mathesis.Solver.Infrastructure.Services; 

public sealed class DerivativeService : IDerivativeService
{
    public DerivativeResult Differentiate ( Derivative problem )
    {
        if (problem is null ){ throw new ArgumentNullException (nameof(problem)) ; }

        Entity result = problem.Expression ;

        for ( int i = 0 ; i<problem.Order ; i++)
        {
            result = result.Differentiate(problem.Variable ) ; 
        }
        result = result.Simplify() ; 

    

    return new DerivativeResult ( problem.Expression.ToString(), 
    problem.Variable, problem.Order, result.ToString()) ; 

    }
    
}