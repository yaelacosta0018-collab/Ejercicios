using System;
using Optativa.Shared;
using static Optativa.Shared.ConsoleIO;

namespace Optativa.Ejercicios
{
    public class Punto14 : ExerciseBase
    {
        public override string Title => "Punto 14 - Factorial Finder";
        protected override void Compute()
        {
            int n = ReadInt("Número >=0: ");
            if (n < 0) { Console.WriteLine("Debe ser no negativo."); return; }

            try
            {
                checked
                {
                    long f = 1;
                    for (int i = 2; i <= n; i++) f *= i;
                    Console.WriteLine(f);
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Resultado demasiado grande para long.");
            }
        }
    }
}
