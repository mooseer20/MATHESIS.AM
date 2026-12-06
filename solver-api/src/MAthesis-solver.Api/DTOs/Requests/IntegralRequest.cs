using System ;
using AngouriMath;

namespace Mathesis.Solver.Api.DTOs.Requests ;


public class IntegralRequest
{
    public string Expression { get ; }
public string Variable { get ; }
public int Order{get ;}
public  IntegralRequest ( string exprr , string varr, int ordr =1 )
    {
        if  ( string.IsNullOrWhiteSpace(varr)) { throw new (" Արդյունքը չի կարող 0 կամ բացատ լինել։") ; }

        if ( exprr is null ) throw new   ArgumentException (nameof(exprr ), " Մաթեմատիկական արտահայտությունը չի կարող բացակայել։") ; 
        Expression = exprr ; Variable = varr ;  Order = ordr ; 

    }}