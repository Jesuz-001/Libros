using System;
using System.Collections.Generic;
using System.IO;
using RegistroLibros;

namespace RegistroLibros.Tests;

public class LibroRepositorioTests
{
    private static readonly List<Libro> DosLibros = new List<Libro>
    {
        new Libro { Codigo = "A", Titulo = "Uno", Autor = "Autor A", Anio = 2000, Editorial = "Ed A", Paginas = 100 },
        new Libro { Codigo = "B", Titulo = "Dos", Autor = "Autor B", Anio = 2010, Editorial = "Ed B", Paginas = 200 }
    };

    [Fact]
    public void Escribir_UsaElMismoFormatoQueElFormateador()
    {
        var escritor = new StringWriter();

        LibroRepositorio.Escribir(escritor, DosLibros);

        string esperado =
            LibroFormateador.Formatear(DosLibros[0], 1) + escritor.NewLine +
            LibroFormateador.Formatear(DosLibros[1], 2) + escritor.NewLine;
        Assert.Equal(esperado, escritor.ToString());
    }

    [Fact]
    public void Escribir_ListaVacia_NoEscribeNada()
    {
        var escritor = new StringWriter();

        LibroRepositorio.Escribir(escritor, new List<Libro>());

        Assert.Equal("", escritor.ToString());
    }

    [Fact]
    public void Guardar_CreaElArchivoConTodosLosLibros()
    {
        string archivo = Path.Combine(Path.GetTempPath(), $"libros-{Guid.NewGuid():N}.txt");
        try
        {
            LibroRepositorio.Guardar(archivo, DosLibros);

            string contenido = File.ReadAllText(archivo);
            Assert.Contains("Libro 1", contenido);
            Assert.Contains("Código: A", contenido);
            Assert.Contains("Libro 2", contenido);
            Assert.Contains("Páginas: 200", contenido);
        }
        finally
        {
            File.Delete(archivo);
        }
    }

    [Fact]
    public void Guardar_ArchivoExistente_SobrescribeElContenido()
    {
        string archivo = Path.Combine(Path.GetTempPath(), $"libros-{Guid.NewGuid():N}.txt");
        try
        {
            File.WriteAllText(archivo, "contenido previo");

            LibroRepositorio.Guardar(archivo, new List<Libro> { DosLibros[0] });

            string contenido = File.ReadAllText(archivo);
            Assert.DoesNotContain("contenido previo", contenido);
            Assert.Contains("Código: A", contenido);
        }
        finally
        {
            File.Delete(archivo);
        }
    }

    [Fact]
    public void Guardar_RutaInvalida_LanzaExcepcion()
    {
        string archivo = Path.Combine(Path.GetTempPath(), $"no-existe-{Guid.NewGuid():N}", "libros.txt");

        Assert.Throws<DirectoryNotFoundException>(() => LibroRepositorio.Guardar(archivo, DosLibros));
    }
}
