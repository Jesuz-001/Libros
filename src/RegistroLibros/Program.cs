using System;
using System.Collections.Generic;
using System.IO;

namespace RegistroLibros;

public static class Program
{
    public const int CantidadLibros = 5;

    public static void Main()
    {
        string archivo = "libros.txt";

        var lector = new LibroLector(Console.In, Console.Out);
        IReadOnlyList<Libro> libros = lector.LeerLibros(CantidadLibros);

        using (StreamWriter escritor = new StreamWriter(archivo))
        {
            Console.WriteLine();
            Console.WriteLine(LibroFormateador.Encabezado());

            for (int i = 0; i < libros.Count; i++)
            {
                string info = LibroFormateador.Formatear(libros[i], i + 1);
                Console.WriteLine(info);
                escritor.WriteLine(info);
            }
        }

        Console.WriteLine("\n[✓] Datos guardados con éxito en 'libros.txt'.");
    }
}
