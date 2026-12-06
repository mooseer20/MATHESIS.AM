
using System ; 

namespace Mathesis.Solver.Api.DTOs.Responses ;

public class IntegralResponse
{
    public string OriginalExpression { get ; set ; }
    public string Variable{get ;set ; } 
    public int Order {get ; set ;}
    public string Result {get ;set ; }
    public string IntegrationNote { get; set; }

    public IntegralResponse ( string Origexpr , string varr , int ord , string ress , string c)
    {
        OriginalExpression = Origexpr ; Variable = varr ;Order  =ord;  Result = ress;  IntegrationNote =c;

}}