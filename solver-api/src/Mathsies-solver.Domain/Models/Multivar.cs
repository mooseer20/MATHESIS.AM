

using System;
using System.Collections.Generic;
using System.Linq;
using AngouriMath;

namespace Mathesis.Solver.Domain.Models
{
    public sealed class Multivar
    {
        public Entity Expression { get; }
        public IReadOnlyList<string> Variables { get; }

        public Multivar(Entity expression, IEnumerable<string> variables)
        {
            if (expression is null)
                throw new ArgumentNullException(nameof(expression),
                    "Մաթեմատիկական արտահայտությունը չի կարող բացակայել։");

            if (variables is null)
                throw new ArgumentNullException(nameof(variables),
                    "Փոփոխականների ցանկը չի կարող բացակայել։");

            var variableList = variables.ToList();

            if (variableList.Count == 0)
                throw new ArgumentException(
                    "Անհրաժեշտ է նշել առնվազն մեկ փոփոխական։",
                    nameof(variables));

            if (variableList.Any(string.IsNullOrWhiteSpace))
                throw new ArgumentException(
                    "Փոփոխականների անունները չեն կարող դատարկ լինել։",
                    nameof(variables));

            Expression = expression;
            Variables = variableList.AsReadOnly();
        }
    }
}