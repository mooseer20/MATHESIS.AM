using AngouriMath;
using Mathesis.Solver.Api.DTOs.Requests;
using Mathesis.Solver.Api.DTOs.Responses;
using Mathesis.Solver.Application.Interfaces;
using Mathesis.Solver.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Mathesis.Solver.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class MultivarController : ControllerBase
{
    private readonly IMultivarService _service;

    public MultivarController(IMultivarService service) => _service = service;

    [HttpPost]
    public ActionResult<MultivarResponse> Differentiate([FromBody] MultivarRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Expression) || request.Variables is null || request.Variables.Count == 0)
            return BadRequest(new ProblemDetails { Title = "Expression and at least one variable are required." });

        Entity expression;
        try { expression = MathS.FromString(request.Expression); }
        catch (Exception) { return BadRequest(new ProblemDetails { Title = "Invalid mathematical expression." }); }

        try
        {
            var result = _service.Differentiate(new Multivar(expression, request.Variables));
            return Ok(new MultivarResponse(result.Expression, result.Variables, result.Result));
        }
        catch (ArgumentException ex) { return BadRequest(new ProblemDetails { Title = "Invalid differentiation request.", Detail = ex.Message }); }
    }
}
