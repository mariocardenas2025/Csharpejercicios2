using System;

namespace Gustavo
{
    public static class ejercicio5
    {
        public static void Run()
        {
            string[] productos = new string[5];

            Console.WriteLine("=== Ingreso de 5 productos ===");

            for (int i = 0; i < productos.Length; i++)
            {
                Console.Write($"Ingrese el producto #{i + 1}: ");
                string input;
                do
                {
                    input = Console.ReadLine() ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("No se permite dejar el campo vacío. Por favor, ingrese el nombre del producto.");
                    }
                } while (string.IsNullOrWhiteSpace(input));
                productos[i] = input;
            }

            Console.Write("\nIngrese el nombre del producto a buscar: ");
            string productoBuscado = "";
            while (true)
            {
                Console.Write("Debe ingresar el nombre del producto a buscar: ");
                productoBuscado = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(productoBuscado))
                {
                    break;
                }
                Console.WriteLine("No se permite dejar el campo vacío. Por favor, ingrese el nombre del producto.");
            }

            bool encontrado = false;
            for (int i = 0; i < productos.Length; i++)
            {
                if (productos[i].Equals(productoBuscado, StringComparison.OrdinalIgnoreCase))
                {
                    encontrado = true;
                    break;
                }
            }

            if (encontrado)
            {
                Console.WriteLine($"El producto '{productoBuscado}' SÍ se encuentra en el inventario.");
            }
            else
            {
                Console.WriteLine($"El producto '{productoBuscado}' NO se encuentra en el inventario.");
            }

            Console.WriteLine("\nProductos ingresados:");
            Console.WriteLine(string.Join(", ", productos));
        }
    }
}