using System;

namespace Gustavo
{
    public static class ejercicio3
    {
        public static void Run()
        {
            int[] numeros = new int[8];
            Console.WriteLine("Ingrese 8 números enteros:");
            for (int i = 0; i < numeros.Length; i++)
            {
                Console.Write($"Número {i + 1}: ");
                numeros[i] = Convert.ToInt32(Console.ReadLine());
            }
            int mayor = numeros[0];
            int menor = numeros[0];
            foreach (int num in numeros)
            {
                if (num > mayor) mayor = num;
                if (num < menor) menor = num;
            }
            Console.WriteLine($"El número mayor es: {mayor}");
            Console.WriteLine($"El número menor es: {menor}");
        }
    }
}