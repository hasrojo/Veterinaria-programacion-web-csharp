/*
Universidad Estatal a Distancia (UNED)
Estudiante: Héctor Andrés Arrieta Sancho
Cédula: 114070263
Carrera: Ingeniería Informática
Curso: Fundamentos de Programación Web (03075)
Proyecto 3 - Veterinaria "Te Chineo Tu Lomito" integración a base de datos

Descripción:
Este script crea la base de datos BD_VeterinariaTuLomito_Hector con sus tablas principales:
Clientes, Empleados, Mascotas y Procedimientos. 
Incluye sus relaciones y datos iniciales (semilla) para el funcionamiento del sistema.
La base respalda la API y la aplicación MVC desarrollada en los proyectos 1 y 2,
ahora adaptada para persistencia en SQL Server.
*/


--Aqui se crea la base de datos como tal

CREATE DATABASE BD_VeterinariaTuLomito_Hector;
GO

USE BD_VeterinariaTuLomito_Hector;
GO


-- Aqui se crean las tablas con sus columnas y tipos

CREATE TABLE Clientes (
    Identificacion      INT           NOT NULL PRIMARY KEY,        -- PK lógica
    NombreCompleto      NVARCHAR(150) NOT NULL,
    Provincia           NVARCHAR(50)  NOT NULL,
    Canton              NVARCHAR(50)  NOT NULL,
    Distrito            NVARCHAR(50)  NOT NULL,
    DireccionExacta     NVARCHAR(200) NOT NULL,
    Telefono            NVARCHAR(20)  NOT NULL,
    PreferenciaContacto NVARCHAR(20)  NOT NULL
);
GO

CREATE TABLE Empleados (
    Cedula         INT           NOT NULL PRIMARY KEY,   -- PK lógica
    FechaNacimiento DATE         NOT NULL,
    FechaIngreso    DATE         NOT NULL,
    SalarioDia      DECIMAL(18,2) NOT NULL,
    FechaRetiro     DATE          NULL,
    TipoEmpleado    NVARCHAR(50)  NOT NULL
);
GO

CREATE TABLE Mascotas (
    IdMascota           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,  -- ahora lo genera SQL
    CedulaDueno         INT              NOT NULL,               -- FK a Clientes
    Especie             NVARCHAR(50)     NOT NULL,
    Raza                NVARCHAR(50)     NOT NULL,
    Edad                INT              NOT NULL,
    Color               NVARCHAR(30)     NOT NULL,
    NombreMascota       NVARCHAR(80)     NOT NULL,
    UltimaFechaAtencion DATE             NULL,

    CONSTRAINT FK_Mascotas_Clientes
        FOREIGN KEY (CedulaDueno)
        REFERENCES Clientes(Identificacion)
);
GO

--(precio guardado con iva incluido, el sistema en visual studio muestra base, iva y total al consultar mediante cálculo inverso)
CREATE TABLE Procedimientos (
    IdProcedimiento INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdDueno         INT               NOT NULL,      -- cédula del dueño como entero coincide con Clientes Identificacion
    NombreMascota   NVARCHAR(80)      NOT NULL,
    Tipo            NVARCHAR(50)      NOT NULL,
    Incluye         NVARCHAR(200)     NOT NULL,
    Precio          DECIMAL(18,2)     NOT NULL,      -- total con IVA
    Estado          NVARCHAR(20)      NOT NULL,
    FechaProgramada DATE              NOT NULL,

	 CONSTRAINT FK_Procedimientos_Clientes
        FOREIGN KEY (IdDueno) REFERENCES Clientes(Identificacion)
);
GO


-- Aqui se crean unos datos iniciales 

-- Cliente semilla
INSERT INTO Clientes
(Identificacion, NombreCompleto, Provincia, Canton, Distrito, DireccionExacta, Telefono, PreferenciaContacto)
VALUES
(114070263, 'Héctor Andrés Arrieta Sancho', 'Heredia', 'Heredia', 'Mercedes',
 '300m norte del parque central', '8555-9066', 'WhatsApp');

-- Empleado semilla
INSERT INTO Empleados
(Cedula, FechaNacimiento, FechaIngreso, SalarioDia, FechaRetiro, TipoEmpleado)
VALUES
(402450562, '1999-12-14', '2024-01-15', 25000, NULL, 'Administrador');

-- Mascota semilla
INSERT INTO Mascotas
(CedulaDueno, Especie, Raza, Edad, Color, NombreMascota, UltimaFechaAtencion)
VALUES
(114070263, 'Gato', 'Angora', 19, 'Rojo', 'Gaticia', '2020-01-12');

-- procedimiento semilla 
INSERT INTO Procedimientos
(IdDueno, NombreMascota, Tipo, Incluye, Precio, Estado, FechaProgramada)
VALUES
(114070263, 'Gaticia', 'Vacunación',
 'Vacuna antirrábica anual de mascota',
 22600, 'Agendado', DATEADD(DAY, 3, CAST(GETDATE() AS date)));
GO
