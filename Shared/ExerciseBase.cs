using System;

namespace Optativa.Shared
{
    public abstract class ExerciseBase : IExercise
    {
        public abstract string Title { get; }

        public void Run()
        {
            Console.WriteLine(Title);
            try
            {
                Compute();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        protected abstract void Compute();
    }
}
