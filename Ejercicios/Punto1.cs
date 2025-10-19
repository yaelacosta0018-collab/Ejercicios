using System;
using Optativa.Shared;
using static Optativa.Shared.ConsoleIO;

namespace Optativa.Ejercicios
{
    public class Punto1 : ExerciseBase
    {
        public override string Title => "Punto 1 - Positive Power";
        protected override void Compute()
        {
            int n = ReadInt("Por favor ingrese un numero: ");
            if (n > 0) Console.WriteLine((long)n * n);
            else if (n == 0) Console.WriteLine(0);
            else Console.WriteLine("Es un numero negativo.");
        }
    }
}
