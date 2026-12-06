
using System;
using System.Collections.Generic;
using System.Linq;
using AngouriMath;

namespace Mathesis.Solver.Domain.Models
{
    public sealed class MultiIntegral
    {
        public Entity Expression { get; }
        public IReadOnlyList<string> Variables { get; }
        public IReadOnlyList<double> LowerBounds { get; }
        public IReadOnlyList<double> UpperBounds { get; }

        public MultiIntegral(
            Entity expression,
            IEnumerable<string> variables,
            IEnumerable<double> lowerBounds,
            IEnumerable<double> upperBounds)
        {
            if (expression is null)
                throw new ArgumentNullException(nameof(expression),
                    "Մաթեմատիկական արտահայտությունը չի կարող բացակայել։");

            if (variables is null)
                throw new ArgumentNullException(nameof(variables),
                    "Փոփոխականների ցանկը չի կարող բացակայել։");

            if (lowerBounds is null)
                throw new ArgumentNullException(nameof(lowerBounds),
                    "Ստորին սահմանների ցանկը չի կարող բացակայել։");

            if (upperBounds is null)
                throw new ArgumentNullException(nameof(upperBounds),
                    "Վերին սահմանների ցանկը չի կարող բացակայել։");

            var variableList = variables.ToList();
            var lowerList = lowerBounds.ToList();
            var upperList = upperBounds.ToList();

            if (variableList.Count == 0)
                throw new ArgumentException(
                    "Անհրաժեշտ է նշել առնվազն մեկ փոփոխական։");

            if (variableList.Any(string.IsNullOrWhiteSpace))
                throw new ArgumentException(
                    "Փոփոխականների անունները չեն կարող դատարկ լինել։");

            if (variableList.Count != lowerList.Count ||
                variableList.Count != upperList.Count)
                throw new ArgumentException(
                    "Յուրաքանչյուր փոփոխականի համար պետք է սահմանված լինեն ինտեգրման համապատասխան սահմանները։");

            for (int i = 0; i < lowerList.Count; i++)
            {
                if (!double.IsFinite(lowerList[i]) ||
                    !double.IsFinite(upperList[i]))
                    throw new ArgumentException(
                        "Ինտեգրման սահմանները պետք է լինեն վերջավոր թվեր։");

                if (lowerList[i] > upperList[i])
                    throw new ArgumentException(
                        "Ստորին սահմանը չի կարող մեծ լինել վերին սահմանից։");
            }

            Expression = expression;
            Variables = variableList.AsReadOnly();
            LowerBounds = lowerList.AsReadOnly();
            UpperBounds = upperList.AsReadOnly();
        }
    }
}