
namespace Mathesis.Solver.Application.Results ;  

public class LimitsResult
{
    public string Expression { get ; set ; }
    public string Variable {get ; set ; }
    public double Point {get ; set ; }
    public string Result {get ; set ; }

    public LimitsResult( string e, string v , double p , string r)
    {
        Expression = e  ; Variable = v  ; Point = p ; Result = r ; 
    }
}