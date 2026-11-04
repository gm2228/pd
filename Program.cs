using System;

namespace uzd3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ievadit malu katetei a ");
            double a = double.Parse(Console.ReadLine ());
            Console.WriteLine("ievadt malu kateti b ");
            double b = double.Parse(Console.ReadLine());
            double c = Math.Sqrt(a * a + b * b);

            double S = a * b / 2;
            double P = a + b + c;
            Console.WriteLine("Hipotenūza c = " + c);
            Console.WriteLine("Laukums S = " + S);
            Console.WriteLine("Perimetrs P =" + P );     //pierakstu komentaru

        }
    }
}