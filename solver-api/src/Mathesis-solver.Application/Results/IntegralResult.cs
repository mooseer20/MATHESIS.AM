
using System ; 
using AngouriMath;

namespace Mathesis.Solver.Application.Results ; 

public sealed class IntegralResult
{
    public string Expression {get; }
    public string Variable {get  ; }
    public int Order {get ; }
    public string Result {get ; }

    public IntegralResult ( string  expr , string varr,int ord ,  string res)
    {
        Expression =expr ; Variable = varr ;Order = ord ;  Result =res; 
    }
}