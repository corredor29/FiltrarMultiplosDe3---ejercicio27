using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<int> Numeros = new List<int>();

        for (int i = 0; i < 15; i++)
        {
            Console.Write("Ingrese el número " + (i + 1) + ": ");
            int Numero = int.Parse(Console.ReadLine()??"");
            Numeros.Add(Numero);
        }

        List<int> MultiplosDeTres = new List<int>();

        foreach (int Numero in Numeros)
        {
            if (Numero % 3 == 0)
            {
                MultiplosDeTres.Add(Numero);
            }
        }

        Console.WriteLine("\nLista original:");
        foreach (int n in Numeros)
        {
            Console.WriteLine(n);
        }

        Console.WriteLine("\nMúltiplos de 3:");
        foreach (int n in MultiplosDeTres)
        {
            Console.WriteLine(n);
        }
    }
}