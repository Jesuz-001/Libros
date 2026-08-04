using RegistroLibros;

namespace RegistroLibros.Tests;

public class LibroTests
{
    [Fact]
    public void Libro_NuevoTieneValoresPorDefecto()
    {
        var libro = new Libro();

        Assert.Equal("", libro.Codigo);
        Assert.Equal("", libro.Titulo);
        Assert.Equal("", libro.Autor);
        Assert.Equal("", libro.Editorial);
        Assert.Equal(0, libro.Anio);
        Assert.Equal(0, libro.Paginas);
    }

    [Fact]
    public void Libro_PropiedadesConservanLosValoresAsignados()
    {
        var libro = new Libro
        {
            Codigo = "L-9",
            Titulo = "Rayuela",
            Autor = "Cortázar",
            Anio = 1963,
            Editorial = "Sudamericana",
            Paginas = 635
        };

        Assert.Equal("L-9", libro.Codigo);
        Assert.Equal("Rayuela", libro.Titulo);
        Assert.Equal("Cortázar", libro.Autor);
        Assert.Equal(1963, libro.Anio);
        Assert.Equal("Sudamericana", libro.Editorial);
        Assert.Equal(635, libro.Paginas);
    }
}
