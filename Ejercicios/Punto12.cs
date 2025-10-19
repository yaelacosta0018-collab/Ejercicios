using System.Linq;
using Optativa.Shared;
using static Optativa.Shared.ConsoleIO;

namespace Optativa.Ejercicios
{
    public class Punto12 : ExerciseBase
    {
        public override string Title => "Punto12 - Smallest of Five";
        protected override void Compute()
        {
            int[] a = new int[5];
            for (int i = 0; i < 5; i++) a[i] = ReadInt($"Ingrese un numero {i + 1}: ");
            Console.WriteLine(a.Min());
        }
    }
}
