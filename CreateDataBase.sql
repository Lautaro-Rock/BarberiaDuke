CREATE DATABASE  BarberiaDB;
USE BarberiaDB;

USE BarberiaDB;
GO

-- Tabla BARBERO
CREATE TABLE Barbero (
    idBarbero INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Activo BIT NOT NULL
);
GO

-- Tabla CLIENTE
CREATE TABLE Cliente (
    idCliente INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(20),
    FechaRegistro DATETIME DEFAULT GETDATE()
);
GO

-- Tabla TIPO CORTE
CREATE TABLE TipoCorte (
    idTipoCorte INT PRIMARY KEY IDENTITY(1,1),
    PrecioCorte DECIMAL(10,2) NOT NULL,
    NombreCorte NVARCHAR(100) NOT NULL
);
GO

-- Tabla INSUMO
CREATE TABLE Insumo (
    idInsumo INT PRIMARY KEY IDENTITY(1,1),
    NombreInsumo NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Marca NVARCHAR(50),
    Stock INT NOT NULL,
    FechaIngreso DATETIME DEFAULT GETDATE()
);
GO

-- Tabla TURNO
CREATE TABLE Turno (
    idTurno INT PRIMARY KEY IDENTITY(1,1),
    idBarbero INT NOT NULL,
    idTipoCorte INT NOT NULL,
    idCliente INT NOT NULL,
    Activo BIT NOT NULL,
    FechaHora DATETIME NOT NULL,
    CONSTRAINT FK_Turno_Barbero FOREIGN KEY (idBarbero) REFERENCES Barbero(idBarbero),
    CONSTRAINT FK_Turno_TipoCorte FOREIGN KEY (idTipoCorte) REFERENCES TipoCorte(idTipoCorte),
    CONSTRAINT FK_Turno_Cliente FOREIGN KEY (idCliente) REFERENCES Cliente(idCliente)
);
GO

-- Tabla INSUMOTIPOCORTE
CREATE TABLE InsumoTipoCorte (
    idTipoCorte INT NOT NULL,
    idInsumo INT NOT NULL,
    CantidadUsada INT NOT NULL,
    PRIMARY KEY (idTipoCorte, idInsumo),
    CONSTRAINT FK_InsumoTipoCorte_TipoCorte FOREIGN KEY (idTipoCorte) REFERENCES TipoCorte(idTipoCorte),
    CONSTRAINT FK_InsumoTipoCorte_Insumo FOREIGN KEY (idInsumo) REFERENCES Insumo(idInsumo)
);
GO

-- Tabla PAGO
CREATE TABLE Pago (
    idPago INT PRIMARY KEY IDENTITY(1,1),
    idTurno INT NOT NULL,
    FechaPago DATETIME NOT NULL,
    MetodoPago NVARCHAR(50),
    Estado NVARCHAR(50),
    CONSTRAINT FK_Pago_Turno FOREIGN KEY (idTurno) REFERENCES Turno(idTurno)
);
GO