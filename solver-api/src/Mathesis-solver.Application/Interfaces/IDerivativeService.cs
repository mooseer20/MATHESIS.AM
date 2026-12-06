

// kapum a web appi - infrastructuran - veradrznum e result
using Mathesis.Solver.Domain.Models ; 
using Mathesis.Solver.Application.Results;

namespace Mathesis.Solver.Application.Interfaces  ;

public interface IDerivativeService
{
    DerivativeResult Differentiate  (Derivative problem ) ; 
 }

