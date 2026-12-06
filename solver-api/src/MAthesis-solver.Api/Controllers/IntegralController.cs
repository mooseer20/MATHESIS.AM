
using AngouriMath ; 
using Microsoft.AspNetCore.Mvc ;  

using Mathesis.Solver.Domain.Models; 
using Mathesis.Solver.Application.Results;
using Mathesis.Solver.Application.Interfaces; 
using Mathesis.Solver.Infrastructure.Services ;
using Mathesis.Solver.Api.DTOs.Responses;
using Mathesis.Solver.Api.DTOs.Requests;

namespace Mathesis.Solver.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public sealed class IntegralController : ControllerBase
{
    private readonly IIntegralService  _integralService ;

    public IntegralController ( IIntegralService integralService)
    {
        _integralService = integralService ; 
    }

[HttpPost]

public ActionResult <IntegralResponse> Integrate (
    [FromBody] IntegralRequest request
){
Entity expression ; 
try {
    expression = MathS.FromString(request.Expression) ;


}

catch (Exception)
        {
            
            return BadRequest ( new ProblemDetails
            {
                 Title = "Սխալ մաթեմատիկական արտահայտություն։",
                Detail = "Ներկայացված արտահայտությունը հնարավոր չէ վերլուծել։", 
                Status = StatusCodes.Status400BadRequest
            }) ; }

            var problem = new Integral (
                expression ,request.Variable , request.Order) ;
        
        var result = _integralService .Integrate(problem) ; 

       var response = new IntegralResponse(
    result.Expression,
    result.Variable,
    result.Order,
    result.Result,
    "+ C"
);
        return Ok(response) ; 
        }
}