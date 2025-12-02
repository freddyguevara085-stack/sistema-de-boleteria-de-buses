USE master;
GO

IF EXISTS (SELECT * FROM sys.databases WHERE name = 'BoletoExpressDB')
BEGIN
    ALTER DATABASE BoletoExpressDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BoletoExpressDB;
END
GO

CREATE DATABASE BoletoExpressDB;
GO

USE BoletoExpressDB;
GO

-- Schemas
CREATE SCHEMA cli;
GO
CREATE SCHEMA op;
GO
CREATE SCHEMA rh;
GO
CREATE SCHEMA ven;
GO
CREATE SCHEMA rep;
GO

-- Tables

-- rh.Empleado
CREATE TABLE rh.Empleado (
    EmpleadoId INT IDENTITY(1,1) PRIMARY KEY,
    Nombres NVARCHAR(100) NOT NULL,
    Apellidos NVARCHAR(100) NOT NULL,
    Cargo NVARCHAR(50) NOT NULL,
    Activo BIT NOT NULL DEFAULT 1
);
GO

-- cli.Pasajero
CREATE TABLE cli.Pasajero (
    PasajeroId INT IDENTITY(1,1) PRIMARY KEY,
    Nombres NVARCHAR(100) NOT NULL,
    Apellidos NVARCHAR(100) NOT NULL,
    DNI NVARCHAR(20),
    Telefono NVARCHAR(20),
    Correo NVARCHAR(100),
    FechaRegistro DATETIME2 DEFAULT SYSDATETIME()
);
GO

-- op.Bus
CREATE TABLE op.Bus (
    BusId INT IDENTITY(1,1) PRIMARY KEY,
    Placa NVARCHAR(20) NOT NULL,
    NumeroUnidad NVARCHAR(20) NOT NULL,
    Capacidad INT NOT NULL,
    Estado NVARCHAR(20) NOT NULL -- 'Activo', 'Inactivo', 'Mantenimiento'
);
GO

-- op.BusAsiento
CREATE TABLE op.BusAsiento (
    BusId INT NOT NULL,
    AsientoNumero INT NOT NULL,
    Tipo NVARCHAR(20) NOT NULL, -- 'Ventana', 'Pasillo'
    CONSTRAINT PK_BusAsiento PRIMARY KEY (BusId, AsientoNumero),
    CONSTRAINT FK_BusAsiento_Bus FOREIGN KEY (BusId) REFERENCES op.Bus(BusId) ON DELETE CASCADE
);
GO

-- op.Ruta
CREATE TABLE op.Ruta (
    RutaId INT IDENTITY(1,1) PRIMARY KEY,
    Origen NVARCHAR(100) NOT NULL,
    Destino NVARCHAR(100) NOT NULL,
    DistanciaKm DECIMAL(10,2),
    DuracionMin INT,
    PrecioBase DECIMAL(10,2) NOT NULL,
    Activo BIT NOT NULL DEFAULT 1
);
GO

-- op.Viaje
CREATE TABLE op.Viaje (
    ViajeId INT IDENTITY(1,1) PRIMARY KEY,
    RutaId INT NOT NULL,
    BusId INT NOT NULL,
    ConductorId INT,
    SalidaProgramada DATETIME2 NOT NULL,
    LlegadaEstimada DATETIME2,
    Estado NVARCHAR(20) NOT NULL, -- 'Programado', 'En Curso', 'Finalizado', 'Cancelado'
    PrecioBaseOverride DECIMAL(10,2),
    CONSTRAINT FK_Viaje_Ruta FOREIGN KEY (RutaId) REFERENCES op.Ruta(RutaId),
    CONSTRAINT FK_Viaje_Bus FOREIGN KEY (BusId) REFERENCES op.Bus(BusId),
    CONSTRAINT FK_Viaje_Conductor FOREIGN KEY (ConductorId) REFERENCES rh.Empleado(EmpleadoId)
);
GO

-- ven.Boleto
CREATE TABLE ven.Boleto (
    BoletoId INT IDENTITY(1,1) PRIMARY KEY,
    ViajeId INT NOT NULL,
    PasajeroId INT NOT NULL,
    AsientoNumero INT NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Estado NVARCHAR(20) NOT NULL, -- 'Pagado', 'Reservado', 'Cancelado'
    CodigoQR NVARCHAR(MAX),
    EmitidoPor INT,
    FechaEmision DATETIME2 DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Boleto_Viaje FOREIGN KEY (ViajeId) REFERENCES op.Viaje(ViajeId),
    CONSTRAINT FK_Boleto_Pasajero FOREIGN KEY (PasajeroId) REFERENCES cli.Pasajero(PasajeroId),
    CONSTRAINT FK_Boleto_EmitidoPor FOREIGN KEY (EmitidoPor) REFERENCES rh.Empleado(EmpleadoId)
);
GO

-- Views

-- rep.vw_VentasDiarias
CREATE VIEW rep.vw_VentasDiarias AS
SELECT 
    CAST(FechaEmision AS DATE) AS Fecha,
    COUNT(*) AS BoletosPagados,
    SUM(Precio) AS Ingresos
FROM ven.Boleto
WHERE Estado = 'Pagado'
GROUP BY CAST(FechaEmision AS DATE);
GO

-- Seed Data (Optional but helpful)

-- Empleados
INSERT INTO rh.Empleado (Nombres, Apellidos, Cargo, Activo) VALUES 
('Juan', 'Perez', 'Conductor', 1),
('Maria', 'Gomez', 'Vendedor', 1),
('Carlos', 'Ruiz', 'Conductor', 1);

-- Buses
INSERT INTO op.Bus (Placa, NumeroUnidad, Capacidad, Estado) VALUES 
('ABC-123', '101', 40, 'Activo'),
('XYZ-789', '102', 40, 'Activo');

-- Asientos for Bus 101 (Simplified loop via script not possible, inserting manually a few)
INSERT INTO op.BusAsiento (BusId, AsientoNumero, Tipo) VALUES 
(1, 1, 'Ventana'), (1, 2, 'Pasillo'), (1, 3, 'Ventana'), (1, 4, 'Pasillo');

-- Rutas
INSERT INTO op.Ruta (Origen, Destino, DistanciaKm, DuracionMin, PrecioBase, Activo) VALUES 
('Lima', 'Ica', 300, 240, 50.00, 1),
('Lima', 'Trujillo', 560, 480, 80.00, 1);

PRINT 'Database BoletoExpressDB created successfully.';
