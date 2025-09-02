using System;

namespace Gustavo
{
    public static class ejercicio1
    {
        public static void Run()
        {
            int[] calificaciones = new int[5];
            Console.WriteLine("Ingrese las calificaciones de 5 estudiantes:");
            for (int i = 0; i < calificaciones.Length; i++)
            {
                Console.Write($"Calificación {i + 1}: ");
                calificaciones[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("Las calificaciones ingresadas son:" + string.Join(", ", calificaciones));
        }
    }
}