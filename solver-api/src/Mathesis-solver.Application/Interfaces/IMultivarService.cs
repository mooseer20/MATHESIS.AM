using Mathesis.Solver.Application.Results;
using Mathesis.Solver.Domain.Models;

namespace Mathesis.Solver.Application.Interfaces;

public interface IMultivarService
{
    MultivarResult Differentiate(Multivar problem);
}
