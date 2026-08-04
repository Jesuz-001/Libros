using System;
using System.Collections.Generic;
using System.IO;

namespace RegistroLibros;

public class LibroLector
{
    private readonly TextReader _entrada;
    private readonly TextWriter _salida;

    public LibroLector(TextReader entrada, TextWriter salida)
    {
        _entrada = entrada;
        _salida = salida;
    }

    public IReadOnlyList<Libro> LeerLibros(int cantidad)
    {
        if (cantidad < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidad));
        }

        var libros = new Libro[cantidad];
        for (int i = 0; i < cantidad; i++)
        {
            _salida.WriteLine($"\n--- INGRESAR LIBRO {i + 1} ---");
            libros[i] = LeerLibro();
        }

        return libros;
    }

    public Libro LeerLibro()
    {
        return new Libro
        {
            Codigo = LeerTexto("Código: "),
            Titulo = LeerTexto("Título: "),
            Autor = LeerTexto("Autor: "),
            Anio = LeerEntero("Año: "),
            Editorial = LeerTexto("Editorial: "),
            Paginas = LeerEntero("Número de páginas: ")
        };
    }

    private string LeerTexto(string etiqueta)
    {
        _salida.Write(etiqueta);
        return _entrada.ReadLine() ?? "";
    }

    private int LeerEntero(string etiqueta)
    {
        return int.Parse(LeerTexto(etiqueta));
    }
}
