using Mathesis.Solver.Application.Results;
using Mathesis.Solver.Domain.Models;

namespace Mathesis.Solver.Application.Interfaces;

public interface ISeriesService
{
    SeriesResult Sum(Series problem);
}
