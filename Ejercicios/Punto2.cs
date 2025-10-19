using Optativa.Shared;
using static Optativa.Shared.ConsoleIO;

namespace Optativa.Ejercicios
{
    public class Punto2 : ExerciseBase
    {
        public override string Title => "Punto 2 - Doble o triple";
        protected override void Compute()
        {
            int a = ReadInt("Ingrese el primer número: ");
            int b = ReadInt("Ingrese el Segundo número: ");
            Console.WriteLine(a >= b ? 2 * a : 3 * b);
        }
    }
}
