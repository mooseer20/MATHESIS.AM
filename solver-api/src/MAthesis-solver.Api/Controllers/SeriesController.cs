using AngouriMath;
using Mathesis.Solver.Api.DTOs.Requests;
using Mathesis.Solver.Api.DTOs.Responses;
using Mathesis.Solver.Application.Interfaces;
using Mathesis.Solver.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Mathesis.Solver.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SeriesController : ControllerBase
{
    private readonly ISeriesService _service;

    public SeriesController(ISeriesService service) => _service = service;

    [HttpPost]
    public ActionResult<SeriesResponse> Sum([FromBody] SeriesRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Expression) || string.IsNullOrWhiteSpace(request.IndexVariable))
            return BadRequest(new ProblemDetails { Title = "Expression and index variable are required." });

        Entity expression;
        try { expression = MathS.FromString(request.Expression); }
        catch (Exception) { return BadRequest(new ProblemDetails { Title = "Invalid mathematical expression." }); }

        try
        {
            var result = _service.Sum(new Series(expression, request.IndexVariable, request.LowerBound, request.UpperBound));
            return Ok(new SeriesResponse(result.Expression, result.IndexVariable, result.LowerBound, result.UpperBound, result.Result));
        }
        catch (ArgumentException ex) { return BadRequest(new ProblemDetails { Title = "Invalid series request.", Detail = ex.Message }); }
    }
}
