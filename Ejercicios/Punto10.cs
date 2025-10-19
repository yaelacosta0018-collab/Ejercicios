using Optativa.Shared;
using static Optativa.Shared.ConsoleIO;

namespace Optativa.Ejercicios
{
    public class Punto10 : ExerciseBase
    {
        public override string Title => "Punto 10 - String Length";
        protected override void Compute()
        {
            string w = ReadString("Ingrese una palabra: ");
            Console.WriteLine(w.Length);
        }
    }
}
