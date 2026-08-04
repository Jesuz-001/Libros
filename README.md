# Libros

## Estructura y pruebas

- `src/RegistroLibros`: aplicación de consola (`Libro`, `LibroLector`, `LibroFormateador`, `LibroRepositorio`, `Program`).
- `tests/RegistroLibros.Tests`: pruebas unitarias con xUnit.

```bash
dotnet run --project src/RegistroLibros          # ejecutar la aplicación
dotnet test                                      # ejecutar las pruebas
dotnet test --collect:"XPlat Code Coverage"      # pruebas con cobertura
```

Nombre y Matricula de Integrantes

-Johanna Hidalgo Silvestre (Lider) Matricula "25-SSON-2-007", -Jesus David Calderon (Analista) "25- SISN-2-024", -Jeury Calcaño Mejía (Programador 1) "25-SISN-2-012" -Brandon Jesús Valdez Abreu (Programador 2) "25-SISN-2-043"

. ¿Qué hace el programa?
El programa es una aplicación de consola en C# que gestiona el registro de 5 libros mediante Programación Orientada a Objetos (POO). Su objetivo principal es capturar los datos de cada libro desde la consola, estructurarlos dentro de un arreglo de objetos y guardarlos de forma permanente en un archivo de texto plano (libros.txt) alojado en el disco duro.

2. Datos que recibe de entrada?   
El usuario ingresa por teclado los siguientes 6 datos por cada libro (para un total de 5 registros):

Código: Identificador del libro (Texto/string).

Título: Nombre de la obra (Texto/string).

Autor: Nombre del creador (Texto/string).

Año: Año de publicación (Número entero/int).

Editorial: Empresa publicadora (Texto/string).

Número de páginas: Cantidad de páginas (Número entero/int).

3. Datos que procesa?
   
El programa toma los datos ingresados y realiza las siguientes operaciones:

Instanciación: Crea una estructura de objeto tipo Libro por cada conjunto de datos introducidos.

Almacenamiento en Memoria: Guarda los 5 objetos de forma ordenada dentro de un arreglo (Libro[]).

Formateo de Texto: Concatena y da formato a las propiedades del objeto junto con su respectiva etiqueta correlativa ("Libro 1", "Libro 2", etc.).

Escritura en Fichero: Abre un canal mediante StreamWriter para volcar en el disco la información formateada dentro del archivo libros.txt.

4. Datos que imprime?
   
El programa produce dos salidas:

En pantalla (Consola): Muestra el listado formateado y ordenado de los 5 libros registrados con sus etiquetas correspondientes, finalizando con un mensaje de confirmación ([✓] Datos guardados con éxito...).

En archivo externo (libros.txt): Genera (o sobrescribe) un archivo de texto físico en el sistema de archivos con todo el reporte estructurado de la sesión.

<img width="2476" height="1330" alt="Captura de pantalla 2026-08-01 163833" src="https://github.com/user-attachments/assets/e0412983-0a81-4396-9be6-361f72134830" />

<img width="1880" height="892" alt="Captura de pantalla 2026-08-01 170746" src="https://github.com/user-attachments/assets/93d6d1c7-1087-48a8-821b-cf26529936ab" />

<img width="1484" height="850" alt="Captura de pantalla 2026-08-01 171006" src="https://github.com/user-attachments/assets/4e5c6c91-dcdd-41b2-9e12-d6416fc96545" />


