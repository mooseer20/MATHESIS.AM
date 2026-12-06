// maicnum a HTTP-i APi-n servicin



using   AngouriMath;
using Microsoft.AspNetCore.Mvc ; 



using Mathesis.Solver.Domain.Models;
using Mathesis.Solver.Application.Interfaces;
using Mathesis.Solver.Api.DTOs.Requests;
using Mathesis.Solver.Api.DTOs.Responses;

namespace Mathesis.Solver.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class DerivativeController : ControllerBase
{
    private readonly IDerivativeService _derivativeService ; 
    public DerivativeController ( IDerivativeService derivativeservice )
    {
        _derivativeService = derivativeservice ;
    }
[HttpPost]
public ActionResult <DerivativeResponse> Differentiate (
    [FromBody] DerivativeRequest request) {
        Entity expression;
        try
        {
            expression = MathS.FromString(request.Expression) ; 
        }
        catch (Exception)
        {
            return BadRequest ( new ProblemDetails
            { 
                Title = "Սխալ մաթեմատիկական արտահայտություն։",
                Detail = "Ներկայացված արտահայտությունը հնարավոր չէ վերլուծել։", 
                Status = StatusCodes.Status400BadRequest
                
            }) ;}
            var problem = new Derivative (
                expression , request.Variable , request.Order  
            ) ; 


        var result = _derivativeService.Differentiate(problem) ; 
        var response = new DerivativeResponse (
            result.OriginalExpression,

            result.Variable ,
            result.Order, result.Result 

        );
        return Ok(response) ;

    
}}
