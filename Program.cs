using System;
using Optativa.Shared;
using Optativa.Ejercicios;   // <-- deja este using

namespace Optativa
{
    public class Program
    {
        private static readonly IExercise[] Items =
        {
            new Punto1(),  new Punto2(),  new Punto3(),
            new Punto4(),  new Punto5(),  new Punto6(),
            new Punto7(),  new Punto8(),  new Punto9(),
            new Punto10(), new Punto11(), new Punto12(),
            new Punto13(), new Punto14(), new Punto15(),
        };

        public static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n*** Menú elija una opcion del 1 al 15 — 0 para salir ***");
                for (int i = 0; i < Items.Length; i++)
                    Console.WriteLine($"{i + 1}. {Items[i].Title}");
                Console.Write("Opcion: ");

                var s = Console.ReadLine();
                if (s == "0" || string.IsNullOrWhiteSpace(s)) return;
                if (!int.TryParse(s, out var n) || n < 1 || n > Items.Length)
                { Console.WriteLine("Opcion invalida."); continue; }

                Console.WriteLine();
                Items[n - 1].Run();
            }
        }
    }
}
