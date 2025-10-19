using Optativa.Shared;
using static Optativa.Shared.ConsoleIO;

namespace Optativa.Ejercicios
{
    public class Punto15 : ExerciseBase
    {
        public override string Title => "Punto 15 - InRange Validator 10-20";
        protected override void Compute()
        {
            int n = ReadInt("Ingrese un numero entre 10 y 20: ");
            Console.WriteLine(n >= 10 && n <= 20 ? "Está en el rango." : "Fuera del rango.");
        }
    }
}
