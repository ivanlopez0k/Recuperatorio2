using System;
using System.Collections.Generic;
using System.Text;

namespace Recuperatorio19062026
{
    public class Recuperatorio
    {
        static string ruta = @"C:\Users\Usuario\Desktop\Recuperatorio\DatosRecuperacion.txt";
        static string archivo = @"C:\Users\Usuario\Desktop\Recuperatorio\Nuevo.txt";

        public static void Contar()
        {
            if (File.Exists(ruta))
            {
                var productos = File.ReadAllLines(ruta);
                var cantidad = productos.Count();
                var stream = new System.IO.StreamWriter(archivo, true);
                stream.WriteLine($"** Actividad 1: Cantidad de productos: {cantidad}");
                stream.Dispose();
            }
            else { Console.WriteLine("El archivo no existe"); }
        }

        public static void ContarDistintos()
        {
            if (File.Exists(ruta))
            {
                var productos = File.ReadAllLines(ruta);
                var cantidad = productos.Distinct().Count();
                var stream = new System.IO.StreamWriter(archivo, true);
                stream.WriteLine($"** Actividad2: Cantidad de productos: {cantidad}");
                stream.Dispose();
            }
            else { Console.WriteLine("El archivo no existe"); }
        }

        public static void OrdenarDescendente()
        {
            if (File.Exists(ruta))
            {
                var productos = File.ReadAllLines(ruta);
                var ordenados = productos.OrderByDescending(p => p).ToList();
                var stream = new System.IO.StreamWriter(archivo, true);
                stream.WriteLine("** Actividad 3: Productos ordenados alfabeticamente de forma descendente:");
                foreach (var producto in ordenados)
                {
                    stream.WriteLine(producto);
                }
                stream.Dispose();
            }
            else { Console.WriteLine("El archivo no existe"); }
        }

        public static void ProductosConC()
        {
            if (File.Exists(ruta))
            {
                var productos = File.ReadAllLines(ruta);
                var filtrados = productos.Where(p => p.StartsWith("C") && p.EndsWith("a")).ToList();
                var stream = new System.IO.StreamWriter(archivo, true);
                stream.WriteLine("** Actividad 4_ Productos que empiezan con c y termina con a: ");
                foreach (var producto in filtrados)
                {
                    stream.WriteLine(producto);
                }
                stream.Dispose();
            }
            else { Console.WriteLine("El archivo no existe"); }
        }

        public static void PrimerProductoConC()
        {
            if (File.Exists(ruta))
            {
                var productos = File.ReadAllLines(ruta);
                var filtrados = productos.Where(p => p.StartsWith("C") && p.EndsWith("a")).ToList();
                var primerProducto = filtrados.FirstOrDefault();
                var stream = new System.IO.StreamWriter(archivo, true);
                stream.WriteLine($"** Actividad 5: El primer producto que empieza con c y termina con a es: {primerProducto}");
                stream.Dispose();
            }
            else { Console.WriteLine("El archivo no existe"); }
        }

        public static void OrdenarAscendenteConIndice()
        {
            if (File.Exists(ruta))
            {
                var productos = File.ReadAllLines(ruta);
                var ordenados = productos.OrderBy(p => p);

                var productosConIndice = ordenados.Select((p, indice) => new
                {
                    Indice = indice,
                    Producto = p,
                }).ToList();
                var stream = new System.IO.StreamWriter(archivo, true);
                stream.WriteLine("** Actividad 6:Productos ordenados alfabeticamente de forma ascendente con indice: ");

                foreach (var producto in productosConIndice) { 
                    
                    stream.WriteLine($"{producto.Indice} - {producto.Producto}");
                }
                stream.Dispose();
            }
            else { Console.WriteLine("El archivo no existe"); }
        }
    }
}
