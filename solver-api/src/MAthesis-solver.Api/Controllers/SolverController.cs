
using Microsoft.AspNetCore.Mvc ;

namespace Mathesis.Solver.Api.Controllers ;

[ApiController]
[Route("api/[controller]")]
public class SolverController : ControllerBase
{
    [HttpGet("Status")]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
             status = "Running",
            message= "MAthesis Solver Api is running"
        }) ;  
    }
}

