using Optativa.Shared;
using static Optativa.Shared.ConsoleIO;

namespace Optativa.Ejercicios
{
    public class Punto7 : ExerciseBase
    {
        public override string Title => "Punto 7 - Remainder Finder";
        protected override void Compute()
        {
            int a = ReadInt("Ingrese el dividendo: ");
            int b = ReadInt("Ingrese el divisor: ");
            Console.WriteLine(b == 0 ? "El divisor no puede ser cero." : $"{a % b}");
        }
    }
}
