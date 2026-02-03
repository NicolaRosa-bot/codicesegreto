// See https://aka.ms/new-console-template for more information
using System;
using static System.Console;
namespace MyApp
{
    internal class Myapp
    {
        static void Main(string[] args)
        {
            int n, i, somma = 0, prodotto = 1;
            WriteLine("Inserisci codice");
            bool a = int.TryParse(ReadLine(), out n);
            while (!a)
            {
                WriteLine("input non valido");
                a = int.TryParse(ReadLine(), out n);
            }
            i = n;
            while (i > 0)
            {
                int cifra = i % 10;
                somma += cifra;
                prodotto *= cifra;
                i /= 10;
            }
            if (somma % 3 == 0 && prodotto % 2 == 0)
            {
                WriteLine("codice valido");
            }
            else
            {
                WriteLine("codice non valido");
            }
        }


    }
}

