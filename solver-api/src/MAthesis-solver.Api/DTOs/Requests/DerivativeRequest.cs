
using System ;



namespace Mathesis.Solver.Api.DTOs.Requests;

public class DerivativeRequest

{
    public string Expression {get ; }
    public string Variable {get ; }
    public int Order {get ; }

    public DerivativeRequest ( string expr, string varr , int ord)




    {    
        if (string.IsNullOrWhiteSpace(varr) ) 
          {  throw new ArgumentException (" popoxakaan@ chi kaarox 0 kam datark space linel nga:");}
        

        if ( ord<1)
        { throw new IndexOutOfRangeException ("sahmanel hertakanutjun!");}


        if (expr is null){throw new ArgumentNullException(nameof(expr),
                    "Մաթեմատիկական արտահայտությունը չի կարող բացակայել։");}

                

        Expression = expr ; Variable = varr ; 

        Order = ord; 
    }






}