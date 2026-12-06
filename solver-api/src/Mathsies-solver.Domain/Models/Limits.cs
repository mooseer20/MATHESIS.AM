using System;
using AngouriMath;

namespace Mathesis.Solver.Domain.Models
{
    public sealed class Limits
    {
        public Entity Expression { get; }
        public string Variable { get; }
        public double Point { get; }

        public Limits(Entity expression, string variable, double point)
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
            Point = point;
        }
    }
}