
using System;
using MatesLib;

namespace MatesConsola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero;

            do
            {
                Console.WriteLine("Escriu un numero de l'1 al 9:");
                numero = Convert.ToInt32(Console.ReadLine());

            } while (numero < 1 || numero > 9);

            Mates.TaulaMultiplicar(numero);
        }
    }
}

