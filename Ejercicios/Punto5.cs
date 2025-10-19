using Optativa.Shared;
using static Optativa.Shared.ConsoleIO;

namespace Optativa.Ejercicios
{
    public class Punto5 : ExerciseBase
    {
        public override string Title => "Punto 5 - Midweek Day";
        protected override void Compute()
        {
            int n = ReadInt("Ingrese un número del 1 al 7: ");
            string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes" };
            Console.WriteLine(n is >= 1 and <= 5 ? dias[n - 1] : "Numero fuera del rango de dias laborales.");
        }
    }
}
