using System;
using System.Collections.Generic;
using System.IO;
using RegistroLibros;

namespace RegistroLibros.Tests;

public class LibroLectorTests
{
    private static LibroLector CrearLector(string entrada, out StringWriter salida)
    {
        salida = new StringWriter();
        return new LibroLector(new StringReader(entrada), salida);
    }

    private const string LibroValido = "L-001\nEl Quijote\nCervantes\n1605\nFrancisco de Robles\n863\n";

    [Fact]
    public void LeerLibro_AsignaCadaCampoEnElOrdenSolicitado()
    {
        LibroLector lector = CrearLector(LibroValido, out _);

        Libro libro = lector.LeerLibro();

        Assert.Equal("L-001", libro.Codigo);
        Assert.Equal("El Quijote", libro.Titulo);
        Assert.Equal("Cervantes", libro.Autor);
        Assert.Equal(1605, libro.Anio);
        Assert.Equal("Francisco de Robles", libro.Editorial);
        Assert.Equal(863, libro.Paginas);
    }

    [Fact]
    public void LeerLibro_EscribeLasEtiquetasDeCadaCampo()
    {
        LibroLector lector = CrearLector(LibroValido, out StringWriter salida);

        lector.LeerLibro();

        string texto = salida.ToString();
        Assert.Contains("Código: ", texto);
        Assert.Contains("Título: ", texto);
        Assert.Contains("Autor: ", texto);
        Assert.Contains("Año: ", texto);
        Assert.Contains("Editorial: ", texto);
        Assert.Contains("Número de páginas: ", texto);
    }

    [Fact]
    public void LeerLibro_EntradaAgotada_LanzaFormatExceptionAlLeerElAnio()
    {
        LibroLector lector = CrearLector("", out _);

        Assert.Throws<FormatException>(() => lector.LeerLibro());
    }

    [Fact]
    public void LeerLibro_AnioNoNumerico_LanzaFormatException()
    {
        LibroLector lector = CrearLector("L-001\nTitulo\nAutor\nmil\nEditorial\n100\n", out _);

        Assert.Throws<FormatException>(() => lector.LeerLibro());
    }

    [Fact]
    public void LeerLibros_LeeLaCantidadSolicitada()
    {
        LibroLector lector = CrearLector(LibroValido + LibroValido, out StringWriter salida);

        IReadOnlyList<Libro> libros = lector.LeerLibros(2);

        Assert.Equal(2, libros.Count);
        Assert.All(libros, libro => Assert.Equal("L-001", libro.Codigo));
        Assert.Contains("--- INGRESAR LIBRO 1 ---", salida.ToString());
        Assert.Contains("--- INGRESAR LIBRO 2 ---", salida.ToString());
    }

    [Fact]
    public void LeerLibros_CeroLibros_DevuelveListaVacia()
    {
        LibroLector lector = CrearLector("", out StringWriter salida);

        Assert.Empty(lector.LeerLibros(0));
        Assert.Equal("", salida.ToString());
    }

    [Fact]
    public void LeerLibros_CantidadNegativa_LanzaArgumentOutOfRange()
    {
        LibroLector lector = CrearLector("", out _);

        Assert.Throws<ArgumentOutOfRangeException>(() => lector.LeerLibros(-1));
    }
}
