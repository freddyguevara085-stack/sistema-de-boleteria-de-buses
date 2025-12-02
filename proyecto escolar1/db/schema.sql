-- =============================================
-- Script de Creación de Base de Datos
-- Base de Datos: Proyecto_Escolar
-- =============================================

-- Verificar si la base de datos existe, si no, crearla
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'Proyecto_Escolar')
BEGIN
    CREATE DATABASE Proyecto_Escolar;
    PRINT 'Base de datos Proyecto_Escolar creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La base de datos Proyecto_Escolar ya existe.';
END
GO

USE Proyecto_Escolar;
GO

-- =============================================
-- Tabla: Periodo
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Periodo]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Periodo] (
        [IdPeriodo] INT PRIMARY KEY IDENTITY(1,1),
        [Nombre] NVARCHAR(50) NOT NULL,
        [Anio] SMALLINT NULL,
        [FechaInicio] DATE NULL,
        [FechaFin] DATE NULL,
        [Activo] BIT NOT NULL DEFAULT 1
    );
    PRINT 'Tabla Periodo creada.';
END
GO

-- =============================================
-- Tabla: Asignatura
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Asignatura]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Asignatura] (
        [IdAsignatura] INT PRIMARY KEY IDENTITY(1,1),
        [Nombre] NVARCHAR(100) NOT NULL,
        [Codigo] NVARCHAR(20) NULL,
        [Creditos] TINYINT NULL,
        [Activo] BIT NOT NULL DEFAULT 1
    );
    PRINT 'Tabla Asignatura creada.';
END
GO

-- =============================================
-- Tabla: Docente
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Docente]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Docente] (
        [IdDocente] INT PRIMARY KEY IDENTITY(1,1),
        [Nombres] NVARCHAR(100) NOT NULL,
        [Apellidos] NVARCHAR(100) NOT NULL,
        [Email] NVARCHAR(150) NULL,
        [Telefono] NVARCHAR(20) NULL,
        [Activo] BIT NOT NULL DEFAULT 1,
        [FechaCreacion] DATETIME2 NOT NULL DEFAULT GETDATE()
    );
    PRINT 'Tabla Docente creada.';
END
GO

-- =============================================
-- Tabla: Estudiante
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Estudiante]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Estudiante] (
        [IdEstudiante] INT PRIMARY KEY IDENTITY(1,1),
        [Nombres] NVARCHAR(100) NOT NULL,
        [Apellidos] NVARCHAR(100) NOT NULL,
        [Documento] NVARCHAR(20) NULL,
        [Email] NVARCHAR(150) NULL,
        [FechaNacimiento] DATE NULL,
        [Activo] BIT NOT NULL DEFAULT 1,
        [FechaCreacion] DATETIME2 NOT NULL DEFAULT GETDATE()
    );
    PRINT 'Tabla Estudiante creada.';
END
GO

-- =============================================
-- Tabla: Imparticion
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Imparticion]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Imparticion] (
        [IdImparticion] INT PRIMARY KEY IDENTITY(1,1),
        [IdPeriodo] INT NOT NULL,
        [IdAsignatura] INT NOT NULL,
        [IdDocente] INT NOT NULL,
        CONSTRAINT FK_Imparticion_Periodo FOREIGN KEY ([IdPeriodo]) REFERENCES [dbo].[Periodo]([IdPeriodo]),
        CONSTRAINT FK_Imparticion_Asignatura FOREIGN KEY ([IdAsignatura]) REFERENCES [dbo].[Asignatura]([IdAsignatura]),
        CONSTRAINT FK_Imparticion_Docente FOREIGN KEY ([IdDocente]) REFERENCES [dbo].[Docente]([IdDocente])
    );
    PRINT 'Tabla Imparticion creada.';
END
GO

-- =============================================
-- Tabla: Inscripcion
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Inscripcion]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Inscripcion] (
        [IdInscripcion] INT PRIMARY KEY IDENTITY(1,1),
        [IdPeriodo] INT NOT NULL,
        [IdAsignatura] INT NOT NULL,
        [IdEstudiante] INT NOT NULL,
        [IdImparticion] INT NULL,
        [FechaInscripcion] DATE NOT NULL,
        [Activo] BIT NOT NULL DEFAULT 1,
        CONSTRAINT FK_Inscripcion_Periodo FOREIGN KEY ([IdPeriodo]) REFERENCES [dbo].[Periodo]([IdPeriodo]),
        CONSTRAINT FK_Inscripcion_Asignatura FOREIGN KEY ([IdAsignatura]) REFERENCES [dbo].[Asignatura]([IdAsignatura]),
        CONSTRAINT FK_Inscripcion_Estudiante FOREIGN KEY ([IdEstudiante]) REFERENCES [dbo].[Estudiante]([IdEstudiante]),
        CONSTRAINT FK_Inscripcion_Imparticion FOREIGN KEY ([IdImparticion]) REFERENCES [dbo].[Imparticion]([IdImparticion])
    );
    PRINT 'Tabla Inscripcion creada.';
END
GO

-- =============================================
-- Tabla: Nota
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Nota]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Nota] (
        [IdNota] INT PRIMARY KEY IDENTITY(1,1),
        [IdInscripcion] INT NOT NULL,
        [Calificacion] DECIMAL(5,2) NOT NULL,
        [Observacion] NVARCHAR(250) NULL,
        [FechaRegistro] DATETIME2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Nota_Inscripcion FOREIGN KEY ([IdInscripcion]) REFERENCES [dbo].[Inscripcion]([IdInscripcion])
    );
    PRINT 'Tabla Nota creada.';
END
GO

-- =============================================
-- Insertar Datos de Ejemplo
-- =============================================
PRINT 'Insertando datos de ejemplo...';

-- Insertar Periodos
IF NOT EXISTS (SELECT 1 FROM [dbo].[Periodo])
BEGIN
    INSERT INTO [dbo].[Periodo] ([Nombre], [Anio], [FechaInicio], [FechaFin], [Activo])
    VALUES 
        ('Periodo 2024-1', 2024, '2024-01-15', '2024-06-15', 1),
        ('Periodo 2024-2', 2024, '2024-08-01', '2024-12-15', 1);
    PRINT '  - Periodos insertados.';
END

-- Insertar Asignaturas
IF NOT EXISTS (SELECT 1 FROM [dbo].[Asignatura])
BEGIN
    INSERT INTO [dbo].[Asignatura] ([Nombre], [Codigo], [Creditos], [Activo])
    VALUES 
        ('Matemáticas I', 'MAT101', 4, 1),
        ('Programación I', 'PRO101', 4, 1),
        ('Base de Datos', 'BDD201', 3, 1),
        ('Física I', 'FIS101', 4, 1),
        ('Química General', 'QUI101', 3, 1);
    PRINT '  - Asignaturas insertadas.';
END

-- Insertar Docentes
IF NOT EXISTS (SELECT 1 FROM [dbo].[Docente])
BEGIN
    INSERT INTO [dbo].[Docente] ([Nombres], [Apellidos], [Email], [Telefono], [Activo])
    VALUES 
        ('Juan Carlos', 'Pérez García', 'jperez@escuela.edu', '555-1234', 1),
        ('María Elena', 'Rodríguez López', 'mrodriguez@escuela.edu', '555-5678', 1),
        ('Roberto', 'Martínez Sánchez', 'rmartinez@escuela.edu', '555-9012', 1);
    PRINT '  - Docentes insertados.';
END

-- Insertar Estudiantes
IF NOT EXISTS (SELECT 1 FROM [dbo].[Estudiante])
BEGIN
    INSERT INTO [dbo].[Estudiante] ([Nombres], [Apellidos], [Documento], [Email], [FechaNacimiento], [Activo])
    VALUES 
        ('Ana María', 'González Torres', '12345678', 'agonzalez@estudiante.edu', '2005-03-15', 1),
        ('Carlos Alberto', 'Hernández Ruiz', '23456789', 'chernandez@estudiante.edu', '2004-07-22', 1),
        ('Laura Patricia', 'Díaz Morales', '34567890', 'ldiaz@estudiante.edu', '2005-11-08', 1);
    PRINT '  - Estudiantes insertados.';
END

PRINT '=============================================';
PRINT 'Base de datos configurada exitosamente!';
PRINT 'Puedes ejecutar este script varias veces sin problemas.';
PRINT '=============================================';
