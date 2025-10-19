using System;
using Optativa.Shared;
using static Optativa.Shared.ConsoleIO;

namespace Optativa.Ejercicios
{
    public class Punto4 : ExerciseBase
    {
        public override string Title => "Punto 4 - Circle Perimeter";
        protected override void Compute()
        {
            double r = ReadDouble("Ingrese el Radio: ");
            PrintNumber(2 * Math.PI * r, "0.00");
        }
    }
}
