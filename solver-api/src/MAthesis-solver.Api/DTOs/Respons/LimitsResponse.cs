
using System ; 

namespace Mathesis.Solver.Api.DTOs.Responses ;  

public class LimitsResponse
{
    public string Expression { get ; set ; }
    public string Variable {get ; set ; }
    public double Point {get ; set ; }
    public string Result {get ; set ; }

    public LimitsResponse ( string e, string v , double p , string r)
    {
        Expression = e  ; Variable = v  ; Point = p ; Result = r ; 
    }

}