using System;

namespace Gustavo
{
    public static class ejercicio2
    {
        public static void Run()
        {
            int[] edades = new int[10];
            int sumaEdades = 0;
            double promedioEdad;
            Console.WriteLine("Ingrese las edades de 10 personas:");
            for (int i = 0; i < edades.Length; i++)
            {
                Console.Write($"Edad {i + 1}: ");
                    edades[i] = Convert.ToInt32(Console.ReadLine());
                sumaEdades += edades[i];
            }
            promedioEdad = (double)sumaEdades / edades.Length;
            Console.WriteLine($"El promedio de edad es: {promedioEdad}");
        }
    }
}