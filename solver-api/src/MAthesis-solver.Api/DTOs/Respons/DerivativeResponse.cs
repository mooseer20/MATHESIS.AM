
using System ; 


namespace Mathesis.Solver.Api.DTOs.Responses;

public class DerivativeResponse
{
    public string OriginalExpression {get ; set;  }
    public string Variable {get ; set ;  }
    public int Order {get ; set ; }
    public string Result { get; set ; }

    public DerivativeResponse ( string expr ,string varr , int ordr, string res)
    {
      
      if (string.IsNullOrWhiteSpace(res))
        {
            throw new ArgumentException ("Արդյունքը չի կարող 0 կամ բացատ լինել։ niga :");
        }
                    Variable = varr ; OriginalExpression = expr; 
                    Result =res ;


        
    }
} 
