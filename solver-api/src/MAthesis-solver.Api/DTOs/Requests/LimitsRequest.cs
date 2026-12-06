
using System ;
using AngouriMath;

namespace Mathesis.Solver.Api.DTOs.Requests ;


public class LimitsRequest
{
    public string Expression { get ; }
public string Variable { get ; }
public double Point {get ;}
public  LimitsRequest ( string exprr , string varr, double p  )
    {
        if  ( string.IsNullOrWhiteSpace(varr)) { throw new (" Արդյունքը չի կարող 0 կամ բացատ լինել։") ; }

        if ( exprr is null ) throw new   ArgumentException (nameof(exprr ), " Մաթեմատիկական արտահայտությունը չի կարող բացակայել։") ; 

        if (double.IsNaN(p))
    throw new ArgumentException(
        "Սահմանային կետը վավեր չէ։",
        nameof(p));
                        
        Expression = exprr ; Variable = varr ;  
        Point = p  ; 

    }}