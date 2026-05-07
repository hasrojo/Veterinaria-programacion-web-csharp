# Veterinaria Te Chineo Tu Lomito

Proyecto desarrollado en C# con .NET 8 para el curso Fundamentos de Programacion Web (03075) de la UNED.

## Descripcion general

Este sistema web fue construido para la gestion de una veterinaria. La solucion permite registrar, consultar, editar y eliminar informacion relacionada con:

- Clientes
- Empleados
- Mascotas
- Procedimientos
- Reportes

El proyecto fue desarrollado con una arquitectura dividida en:

- una aplicacion web MVC para la interfaz de usuario
- una Web API RESTful para el acceso a datos
- una base de datos en SQL Server Express para la persistencia de la informacion

## Que hace el programa

La aplicacion permite administrar la informacion principal de una veterinaria desde una interfaz web navegable.

Entre sus funcionalidades se encuentran:

- CRUD de clientes
- CRUD de empleados
- CRUD de mascotas
- CRUD de procedimientos
- busquedas por identificacion o por relacion entre entidades
- reporte de clientes y mascotas a quienes les corresponde vacunacion anual la proxima semana

## Como funciona

El funcionamiento del sistema se divide en tres partes:

1. `VeterinariaTeChineoTuLomito` es el proyecto MVC que muestra formularios, listados, vistas de detalle y opciones de navegacion para el usuario.
2. `VeterinariaWebApi` es el proyecto API que expone endpoints REST para clientes, empleados, mascotas, procedimientos y reportes.
3. La base de datos en SQL Server almacena toda la informacion y es consumida por la API mediante Entity Framework Core.

El proyecto MVC no accede directamente a la base de datos. En su lugar, consume la API mediante servicios HTTP, lo que separa la interfaz visual de la capa de acceso a datos.

## Archivo SQL

El archivo `SQLQueryVeterinariaProyecto3Hector.sql` forma parte importante del proyecto.

Este script:

- crea la base de datos `BD_VeterinariaTuLomito_Hector`
- crea las tablas principales del sistema
- define las relaciones entre clientes, mascotas y procedimientos
- inserta datos iniciales de ejemplo para poder probar la aplicacion

Sin este archivo, la API no tendra la base de datos necesaria para consultar ni guardar informacion.

## Estructura del repositorio

- `VeterinariaTeChineoTuLomito/`: solucion de Visual Studio
- `VeterinariaTeChineoTuLomito/VeterinariaTeChineoTuLomito/`: aplicacion MVC
- `VeterinariaTeChineoTuLomito/VeterinariaWebApi/`: Web API RESTful
- `SQLQueryVeterinariaProyecto3Hector.sql`: script de base de datos

## Tecnologias utilizadas

- C#
- ASP.NET Core MVC
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server Express
- .NET 8
- Visual Studio

## Ejecucion del proyecto

1. Abrir SQL Server Express y ejecutar el archivo `SQLQueryVeterinariaProyecto3Hector.sql`.
2. Verificar que la base de datos `BD_VeterinariaTuLomito_Hector` haya sido creada correctamente.
3. Abrir la solucion `VeterinariaTeChineoTuLomito.sln` en Visual Studio.
4. Ejecutar primero el proyecto `VeterinariaWebApi`.
5. Ejecutar despues el proyecto `VeterinariaTeChineoTuLomito`.
6. Ingresar al sitio web y navegar entre clientes, empleados, mascotas, procedimientos y reportes.

## Configuracion importante

- La API esta configurada para ejecutarse en `http://localhost:5006/`.
- El proyecto MVC consume esa API localmente desde sus servicios.
- La conexion a base de datos se encuentra en `VeterinariaWebApi/appsettings.json`.

## Observaciones

- El repositorio incluye el codigo fuente y el script SQL necesarios para ejecutar el proyecto.
- El archivo PDF de la consigna no se incluye porque no forma parte del codigo del sistema.
- El proyecto conserva su estructura original de desarrollo en Visual Studio.
