using System;
using System.Globalization;

namespace Optativa.Shared
{
    public static class ConsoleIO
    {
        public static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            int n;
            while (!int.TryParse(Console.ReadLine(), out n))
                Console.Write("Valor invalido. " + prompt);
            return n;
        }

        public static double ReadDouble(string prompt)
        {
            Console.Write(prompt);
            double n;
            while (!double.TryParse(Console.ReadLine(), NumberStyles.Float,
                                     CultureInfo.InvariantCulture, out n))
                Console.Write("Valor invalido. " + prompt);
            return n;
        }

        public static string ReadString(string prompt, bool required = true)
        {
            Console.Write(prompt);
            while (true)
            {
                var s = Console.ReadLine() ?? "";
                if (!required || !string.IsNullOrWhiteSpace(s)) return s.Trim();
                Console.Write("No puede ser vacio. " + prompt);
            }
        }

        public static void PrintNumber(double n, string format = "0.####")
            => Console.WriteLine(n.ToString(format, CultureInfo.InvariantCulture));
    }
}
