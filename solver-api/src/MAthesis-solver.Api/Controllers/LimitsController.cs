
using System;
using System.Globalization;
using AngouriMath;
using Mathesis.Solver.Domain.Models; 
using Mathesis.Solver.Application.Results;
using Mathesis.Solver.Application.Interfaces; 
using Mathesis.Solver.Infrastructure.Services ;
using Mathesis.Solver.Api.DTOs.Responses;
using Mathesis.Solver.Api.DTOs.Requests;
using Microsoft.AspNetCore.Mvc;



namespace Mathesis.Solver.Api.Controllers;

public sealed class LimitsController : ControllerBase
{
    public LimitsResult Limitate(Limits problem)
    {
        if (problem is null)
            throw new ArgumentNullException(nameof(problem));

        string pointText = problem.Point switch
        {
            double.PositiveInfinity => "+oo",
            double.NegativeInfinity => "-oo",
            _ => problem.Point.ToString(CultureInfo.InvariantCulture)
        };

        Entity destination = MathS.FromString(pointText);

        Entity result = problem.Expression.Limit(
            problem.Variable,
            destination
        );

        result = result.Simplify();

        return new LimitsResult(
            problem.Expression.ToString(),
            problem.Variable,
            problem.Point,
            result.ToString()
        );
    }
}
