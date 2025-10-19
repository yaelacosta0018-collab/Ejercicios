using System.Linq;
using Optativa.Shared;
using static Optativa.Shared.ConsoleIO;

namespace Optativa.Ejercicios
{
    public class Punto11 : ExerciseBase
    {
        public override string Title => "Punto 11 - Average of Four";
        protected override void Compute()
        {
            double[] a = new double[4];
            for (int i = 0; i < 4; i++) a[i] = ReadDouble($"Ingrese un numero {i + 1}: ");
            Console.WriteLine(a.Average().ToString("0.####"));
        }
    }
}
