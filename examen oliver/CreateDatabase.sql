USE master;
GO

IF EXISTS (SELECT * FROM sys.databases WHERE name = 'RegistroEstudiantesDB')
BEGIN
    ALTER DATABASE RegistroEstudiantesDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE RegistroEstudiantesDB;
END
GO

CREATE DATABASE RegistroEstudiantesDB;
GO

USE RegistroEstudiantesDB;
GO

-- Tabla de Estudiantes
CREATE TABLE Estudiantes (
    EstudianteId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    DNI NVARCHAR(20) UNIQUE,
    Correo NVARCHAR(100),
    FechaNacimiento DATE,
    Activo BIT NOT NULL DEFAULT 1,
    FechaRegistro DATETIME2 DEFAULT SYSDATETIME()
);
GO

-- Tabla de Materias
CREATE TABLE Materias (
    MateriaId INT IDENTITY(1,1) PRIMARY KEY,
    NombreMateria NVARCHAR(150) NOT NULL,
    Creditos INT NOT NULL,
    Profesor NVARCHAR(100),
    Activo BIT NOT NULL DEFAULT 1
);
GO

-- Tabla de Inscripciones
CREATE TABLE Inscripciones (
    InscripcionId INT IDENTITY(1,1) PRIMARY KEY,
    EstudianteId INT NOT NULL,
    MateriaId INT NOT NULL,
    FechaInscripcion DATETIME2 DEFAULT SYSDATETIME(),
    Calificacion DECIMAL(5,2),
    CONSTRAINT FK_Inscripciones_Estudiantes FOREIGN KEY (EstudianteId) REFERENCES Estudiantes(EstudianteId),
    CONSTRAINT FK_Inscripciones_Materias FOREIGN KEY (MateriaId) REFERENCES Materias(MateriaId)
);
GO

-- Datos de prueba para Estudiantes
INSERT INTO Estudiantes (Nombre, Apellido, DNI, Correo, FechaNacimiento, Activo) VALUES 
('Juan', 'Pérez', '12345678', 'juan.perez@email.com', '2000-05-15', 1),
('María', 'González', '87654321', 'maria.gonzalez@email.com', '1999-08-22', 1),
('Carlos', 'Rodríguez', '11223344', 'carlos.rodriguez@email.com', '2001-03-10', 1);

-- Datos de prueba para Materias
INSERT INTO Materias (NombreMateria, Creditos, Profesor, Activo) VALUES 
('Matemáticas I', 4, 'Prof. Oliver Martínez', 1),
('Programación', 5, 'Prof. Ana López', 1),
('Base de Datos', 4, 'Prof. Luis García', 1);

-- Datos de prueba para Inscripciones
INSERT INTO Inscripciones (EstudianteId, MateriaId, Calificacion) VALUES 
(1, 1, 85.5),
(1, 2, 92.0),
(2, 1, 78.0),
(2, 3, 88.5),
(3, 2, 95.0);

PRINT 'Database RegistroEstudiantesDB created successfully.';
