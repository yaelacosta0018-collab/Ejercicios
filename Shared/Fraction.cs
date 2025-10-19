using System;

namespace Optativa.Shared
{
    public readonly struct Fraction
    {
        public long N { get; }
        public long D { get; }

        public Fraction(long n, long d)
        {
            if (d == 0) throw new DivideByZeroException("Denominador no puede ser 0.");
            if (d < 0) { n = -n; d = -d; }
            var g = Gcd(Math.Abs(n), d);
            N = n / g; D = d / g;
        }

        public static Fraction Parse(string s)
        {
            s = s.Trim();
            if (s.Contains('/'))
            {
                var p = s.Split('/', 2, StringSplitOptions.TrimEntries);
                return new Fraction(long.Parse(p[0]), long.Parse(p[1]));
            }
            return new Fraction(long.Parse(s), 1);
        }

        public static Fraction operator -(Fraction a, Fraction b)
            => new Fraction(a.N * b.D - b.N * a.D, a.D * b.D);

        public override string ToString() => D == 1 ? $"{N}" : (N == 0 ? "0" : $"{N}/{D}");

        private static long Gcd(long a, long b) { while (b != 0) (a, b) = (b, a % b); return Math.Max(1, a); }
    }
}
