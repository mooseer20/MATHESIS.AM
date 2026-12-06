
namespace Mathesis.Solver.Application.Results ; 


public sealed class DerivativeResult
{
    public string OriginalExpression { get  ;}
    public string Variable {get ; }
    public string Result {get ; }
   public int Order { get ; }

   public DerivativeResult ( string origexpr , string varr,   int ordr, string ress  )
    {
        OriginalExpression =  origexpr ; Variable = varr ; Order =ordr ;  Result = ress ;  
    }
}