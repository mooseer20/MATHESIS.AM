using System;
using AngouriMath;

namespace Mathesis.Solver.Domain.Models
{
    public sealed class Integral
    {
        public Entity Expression { get; }
        public string Variable { get; }
        public int Order {get ;}

        public Integral(Entity expression, string variable, int order =1 )
        {
            if (expression is null)
                throw new ArgumentNullException(nameof(expression),
                    "Մաթեմատիկական արտահայտությունը չի կարող բացակայել։");

            if (string.IsNullOrWhiteSpace(variable))
                throw new ArgumentException(
                    "Փոփոխականի անունը չի կարող դատարկ լինել։",
                    nameof(variable));

            Expression = expression;
            Variable = variable;
            Order  = order; 
        }
    }
}