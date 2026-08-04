using System.Collections.Generic;
using System.IO;

namespace RegistroLibros;

public static class LibroRepositorio
{
    public static void Guardar(string archivo, IReadOnlyList<Libro> libros)
    {
        using var escritor = new StreamWriter(archivo);
        Escribir(escritor, libros);
    }

    public static void Escribir(TextWriter escritor, IReadOnlyList<Libro> libros)
    {
        foreach (string info in LibroFormateador.FormatearTodos(libros))
        {
            escritor.WriteLine(info);
        }
    }
}
