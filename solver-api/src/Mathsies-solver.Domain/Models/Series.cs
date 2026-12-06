
using System;
using AngouriMath;

namespace Mathesis.Solver.Domain.Models
{
    public sealed class Series
    {
        public Entity Expression { get; }
        public string IndexVariable { get; }
        public int LowerBound { get; }
        public int? UpperBound { get; }

        public Series(
            Entity expression,
            string indexVariable,
            int lowerBound,
            int? upperBound = null)
        {
            if (expression is null)
                throw new ArgumentNullException(nameof(expression),
                    "Մաթեմատիկական արտահայտությունը չի կարող բացակայել։");

            if (string.IsNullOrWhiteSpace(indexVariable))
                throw new ArgumentException(
                    "Գումարման ինդեքսի անունը չի կարող դատարկ լինել։",
                    nameof(indexVariable));

            if (upperBound.HasValue && upperBound.Value < lowerBound)
                throw new ArgumentException(
                    "Վերին սահմանը չի կարող փոքր լինել ստորին սահմանից։",
                    nameof(upperBound));

            Expression = expression;
            IndexVariable = indexVariable;
            LowerBound = lowerBound;
            UpperBound = upperBound;
        }
    }
}