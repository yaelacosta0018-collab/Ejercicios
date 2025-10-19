using System;
using Optativa.Shared;
using static Optativa.Shared.ConsoleIO;

namespace Optativa.Ejercicios
{
    public class Punto3 : ExerciseBase
    {
        public override string Title => "Punto 3 Root or Square";
        protected override void Compute()
        {
            int n = ReadInt("Ingrese un numero: ");
            if (n > 0) PrintNumber(Math.Sqrt(n));
            else Console.WriteLine((long)n * n);
        }
    }
}
