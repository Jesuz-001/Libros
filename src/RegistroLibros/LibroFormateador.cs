using System.Collections.Generic;
using System.Text;

namespace RegistroLibros;

public static class LibroFormateador
{
    public static string Formatear(Libro libro, int numero)
    {
        return $"Libro {numero}\n" +
               $"Código: {libro.Codigo}\n" +
               $"Título: {libro.Titulo}\n" +
               $"Autor: {libro.Autor}\n" +
               $"Año: {libro.Anio}\n" +
               $"Editorial: {libro.Editorial}\n" +
               $"Páginas: {libro.Paginas}\n";
    }

    public static IEnumerable<string> FormatearTodos(IReadOnlyList<Libro> libros)
    {
        for (int i = 0; i < libros.Count; i++)
        {
            yield return Formatear(libros[i], i + 1);
        }
    }

    public static string Encabezado()
    {
        var sb = new StringBuilder();
        sb.Append("=================================\n");
        sb.Append("       DATOS REGISTRADOS         \n");
        sb.Append("=================================");
        return sb.ToString();
    }
}
