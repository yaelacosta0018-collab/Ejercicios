using System.Linq;
using Optativa.Shared;
using static Optativa.Shared.ConsoleIO;

namespace Optativa.Ejercicios
{
    public class Punto13 : ExerciseBase
    {
        public override string Title => "Punto 13 - Vowel Counter";
        protected override void Compute()
        {
            string s = ReadString("Ingrese una palabra: ");
            string vowels = "aeiouáéíóúAEIOUÁÉÍÓÚ";
            Console.WriteLine(s.Count(c => vowels.Contains(c)));
        }
    }
}
