using System;

namespace Gustavo
{
    public static class ejercicio4
    {
        public static void Run()
        {
            string[] nombres = new string[6];
            Console.WriteLine("Ingrese 6 nombres:");
            for (int i = 0; i < nombres.Length; i++)
            {
                Console.Write($"Nombre {i + 1}: ");
                nombres[i] = Console.ReadLine() ?? string.Empty;
            }
            Array.Reverse(nombres);
            Console.WriteLine("Nombres en orden inverso:");
            foreach (string nombre in nombres)
            {
                Console.WriteLine(nombre);
            }
        }
    }
}