using Optativa.Shared;
using static Optativa.Shared.ConsoleIO;

namespace Optativa.Ejercicios
{
    public class Punto6 : ExerciseBase
    {
        public override string Title => "Punto 6 - Tax Calculator";
        protected override void Compute()
        {
            double s = ReadDouble("Ingrese su salario anual: ");
            if (s > 12000) PrintNumber((s - 12000) * 0.15, "0.##");
            else Console.WriteLine("No debe impuestos.");
        }
    }
}
