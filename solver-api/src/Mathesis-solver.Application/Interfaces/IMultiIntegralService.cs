using Mathesis.Solver.Application.Results;
using Mathesis.Solver.Domain.Models;

namespace Mathesis.Solver.Application.Interfaces;

public interface IMultiIntegralService
{
    MultiIntegralResult Integrate(MultiIntegral problem);
}
