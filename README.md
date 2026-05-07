# Veterinaria Te Chineo Tu Lomito

Proyecto web desarrollado en C# con .NET 8 para el curso Fundamentos de Programacion Web (03075) de la UNED.

## Descripcion

La solucion implementa una aplicacion MVC y una Web API RESTful para la gestion de una veterinaria. El sistema permite trabajar con:

- Clientes
- Empleados
- Mascotas
- Procedimientos
- Reportes

Tambien incluye el script SQL de la base de datos para crear la estructura y los datos base del proyecto.

## Estructura del repositorio

- `VeterinariaTeChineoTuLomito/`: solucion de Visual Studio
- `SQLQueryVeterinariaProyecto3Hector.sql`: script de base de datos

## Tecnologias utilizadas

- C#
- ASP.NET Core MVC
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server Express
- .NET 8

## Ejecucion

1. Crear la base de datos ejecutando `SQLQueryVeterinariaProyecto3Hector.sql` en SQL Server Express.
2. Abrir la solucion `VeterinariaTeChineoTuLomito.sln` en Visual Studio.
3. Ejecutar primero la API `VeterinariaWebApi`.
4. Ejecutar despues el proyecto MVC `VeterinariaTeChineoTuLomito`.

## Notas

- La API esta configurada para ejecutarse en `http://localhost:5006/`.
- El proyecto MVC consume esa API localmente.
- El repositorio conserva el codigo fuente original del proyecto.
