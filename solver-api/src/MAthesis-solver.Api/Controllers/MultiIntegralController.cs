using AngouriMath;
using Mathesis.Solver.Api.DTOs.Requests;
using Mathesis.Solver.Api.DTOs.Responses;
using Mathesis.Solver.Application.Interfaces;
using Mathesis.Solver.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Mathesis.Solver.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class MultiIntegralController : ControllerBase
{
    private readonly IMultiIntegralService _service;

    public MultiIntegralController(IMultiIntegralService service) => _service = service;

    [HttpPost]
    public ActionResult<MultiIntegralResponse> Integrate([FromBody] MultiIntegralRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Expression) || request.Variables is null || request.LowerBounds is null || request.UpperBounds is null)
            return BadRequest(new ProblemDetails { Title = "Expression, variables, and bounds are required." });

        Entity expression;
        try { expression = MathS.FromString(request.Expression); }
        catch (Exception) { return BadRequest(new ProblemDetails { Title = "Invalid mathematical expression." }); }

        try
        {
            var result = _service.Integrate(new MultiIntegral(expression, request.Variables, request.LowerBounds, request.UpperBounds));
            return Ok(new MultiIntegralResponse(result.Expression, result.Variables, result.LowerBounds, result.UpperBounds, result.Result));
        }
        catch (ArgumentException ex) { return BadRequest(new ProblemDetails { Title = "Invalid multiple-integral request.", Detail = ex.Message }); }
    }
}
