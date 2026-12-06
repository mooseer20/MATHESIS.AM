

using Mathesis.Solver.Domain.Models ; 
using Mathesis.Solver.Application.Results ;


namespace Mathesis.Solver.Application.Interfaces ;

public interface IIntegralService
{
    IntegralResult Integrate ( Integral problem) ; 
}