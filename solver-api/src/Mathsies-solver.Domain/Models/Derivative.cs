

using System;
using AngouriMath;

namespace Mathesis.Solver.Domain.Models
{
    public sealed class Derivative
    {
        public Entity Expression { get; }
        public string Variable { get; }
        public int Order { get; }

        public Derivative(Entity expression, string variable, int order = 1)
        {
            if (expression is null)
                throw new ArgumentNullException(nameof(expression),
                    "Մաթեմատիկական արտահայտությունը չի կարող բացակայել։");

            if (string.IsNullOrWhiteSpace(variable))
                throw new ArgumentException(
                    "Փոփոխականի անունը չի կարող դատարկ լինել։",
                    nameof(variable));

            if (order < 1)
                throw new ArgumentOutOfRangeException(nameof(order),
                    "Ածանցման կարգը պետք է լինի առնվազն 1։");

            Expression = expression;
            Variable = variable;
            Order = order;
        }
    }
}