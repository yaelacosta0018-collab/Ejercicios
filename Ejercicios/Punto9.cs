using System;
using Optativa.Shared;
using static Optativa.Shared.ConsoleIO;

namespace Optativa.Ejercicios
{
    public class Punto9 : ExerciseBase
    {
        public override string Title => "Punto 9 - Fraction Difference";
        protected override void Compute()
        {
            string f1 = ReadString("Ingrese la primera fracción (a/b): ");
            string f2 = ReadString("Ingrese la segunda fracción (a/b): ");
            var A = Fraction.Parse(f1);
            var B = Fraction.Parse(f2);
            Console.WriteLine((A - B).ToString());
        }
    }
}
