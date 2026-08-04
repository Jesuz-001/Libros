using System.Collections.Generic;
using System.Linq;
using RegistroLibros;

namespace RegistroLibros.Tests;

public class LibroFormateadorTests
{
    private static Libro LibroEjemplo() => new Libro
    {
        Codigo = "L-001",
        Titulo = "Cien años de soledad",
        Autor = "Gabriel García Márquez",
        Anio = 1967,
        Editorial = "Sudamericana",
        Paginas = 471
    };

    [Fact]
    public void Formatear_IncluyeTodosLosCamposEnOrden()
    {
        string resultado = LibroFormateador.Formatear(LibroEjemplo(), 3);

        Assert.Equal(
            "Libro 3\n" +
            "Código: L-001\n" +
            "Título: Cien años de soledad\n" +
            "Autor: Gabriel García Márquez\n" +
            "Año: 1967\n" +
            "Editorial: Sudamericana\n" +
            "Páginas: 471\n",
            resultado);
    }

    [Fact]
    public void Formatear_LibroVacio_DejaCamposEnBlanco()
    {
        string resultado = LibroFormateador.Formatear(new Libro(), 1);

        Assert.Equal(
            "Libro 1\n" +
            "Código: \n" +
            "Título: \n" +
            "Autor: \n" +
            "Año: 0\n" +
            "Editorial: \n" +
            "Páginas: 0\n",
            resultado);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(10)]
    public void Formatear_UsaElNumeroRecibidoComoEtiqueta(int numero)
    {
        string resultado = LibroFormateador.Formatear(LibroEjemplo(), numero);

        Assert.StartsWith($"Libro {numero}\n", resultado);
    }

    [Fact]
    public void FormatearTodos_NumeraLosLibrosDesdeUno()
    {
        var libros = new List<Libro>
        {
            new Libro { Codigo = "A" },
            new Libro { Codigo = "B" },
            new Libro { Codigo = "C" }
        };

        List<string> resultado = LibroFormateador.FormatearTodos(libros).ToList();

        Assert.Equal(3, resultado.Count);
        Assert.StartsWith("Libro 1\nCódigo: A\n", resultado[0]);
        Assert.StartsWith("Libro 2\nCódigo: B\n", resultado[1]);
        Assert.StartsWith("Libro 3\nCódigo: C\n", resultado[2]);
    }

    [Fact]
    public void FormatearTodos_ListaVacia_NoDevuelveElementos()
    {
        Assert.Empty(LibroFormateador.FormatearTodos(new List<Libro>()));
    }

    [Fact]
    public void Encabezado_TieneTresLineasConTitulo()
    {
        string[] lineas = LibroFormateador.Encabezado().Split('\n');

        Assert.Equal(3, lineas.Length);
        Assert.Equal(lineas[0], lineas[2]);
        Assert.Contains("DATOS REGISTRADOS", lineas[1]);
    }
}
