using Optativa.Shared;

namespace Optativa.Ejercicios
{
    public class Punto8 : ExerciseBase
    {
        public override string Title => "Punto 8 - Sum of Evens del 1-50";
        protected override void Compute()
        {
            int sum = 0; for (int i = 2; i <= 50; i += 2) sum += i;
            Console.WriteLine(sum);
        }
    }
}
