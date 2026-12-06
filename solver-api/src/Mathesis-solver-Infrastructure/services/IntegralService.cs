

using AngouriMath; 
using Mathesis.Solver.Application.Results; 
using Mathesis.Solver.Domain.Models;
using Mathesis.Solver.Application.Interfaces;  


namespace Mathesis.Solver.Infrastructure.Services; 

public sealed class IntegralService : IIntegralService
{
    public IntegralResult Integrate  (Integral problem)
    {
        if ( problem is null ) { throw new  ArgumentNullException (nameof(problem))  ;} 

        Entity result = problem.Expression; 

        for ( int j = 0 ; j< problem.Order; ++j)
            {
                result = result.Integrate(problem.Variable) ; 
            }
            result = result.Simplify();

            

           return new IntegralResult(
    problem.Expression.ToString(),
    problem.Variable,
    problem.Order,
    result.ToString()
);  }


    
}