-- ============================================================================
-- Script de creación de Base de Datos: SistemaFacturacionDB
-- Motor: SQL Server / LocalDB ((localdb)\MSSQLLocalDB)
-- Proyecto: Sistema de Facturación y Ventas (.NET Framework 4.8)
-- ============================================================================

IF DB_ID(N'SistemaFacturacionDB') IS NULL
BEGIN
    CREATE DATABASE SistemaFacturacionDB;
END
GO

USE SistemaFacturacionDB;
GO

-- 1. Tabla Categorias
IF OBJECT_ID(N'dbo.Categorias', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categorias (
        IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(80) NOT NULL,
        Descripcion NVARCHAR(200) NULL
    );
END
GO

-- 2. Tabla Productos
IF OBJECT_ID(N'dbo.Productos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Productos (
        Codigo NVARCHAR(20) PRIMARY KEY,
        Nombre NVARCHAR(120) NOT NULL,
        PrecioUnitario DECIMAL(10, 2) NOT NULL CHECK (PrecioUnitario >= 0),
        Stock INT NOT NULL CHECK (Stock >= 0),
        IdCategoria INT NOT NULL FOREIGN KEY REFERENCES dbo.Categorias(IdCategoria),
        Activo BIT NOT NULL DEFAULT 1
    );
END
GO

-- 3. Tabla Clientes
IF OBJECT_ID(N'dbo.Clientes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Clientes (
        CedulaRuc NVARCHAR(13) PRIMARY KEY,
        Nombres NVARCHAR(80) NOT NULL,
        Apellidos NVARCHAR(80) NOT NULL,
        Direccion NVARCHAR(200) NULL,
        Telefono NVARCHAR(15) NULL UNIQUE,
        Email NVARCHAR(120) NULL,
        Activo BIT NOT NULL DEFAULT 1
    );
END
GO

-- 4. Tabla Usuarios
IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios (
        Username NVARCHAR(50) PRIMARY KEY,
        PasswordHash NVARCHAR(256) NOT NULL,
        NombreCompleto NVARCHAR(120) NOT NULL,
        Rol NVARCHAR(30) NOT NULL CHECK (Rol IN ('Administrador', 'Cajero')),
        Activo BIT NOT NULL DEFAULT 1
    );
END
GO

-- 5. Tabla Facturas
IF OBJECT_ID(N'dbo.Facturas', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Facturas (
        NumeroFactura NVARCHAR(20) PRIMARY KEY,
        FechaEmision DATETIME2 NOT NULL DEFAULT GETDATE(),
        CedulaCliente NVARCHAR(13) NOT NULL FOREIGN KEY REFERENCES dbo.Clientes(CedulaRuc),
        UsernameVendedor NVARCHAR(50) NULL FOREIGN KEY REFERENCES dbo.Usuarios(Username),
        Subtotal DECIMAL(10, 2) NOT NULL,
        PorcentajeIva DECIMAL(5, 2) NOT NULL DEFAULT 15.00,
        ValorIva DECIMAL(10, 2) NOT NULL,
        Total DECIMAL(10, 2) NOT NULL,
        Estado NVARCHAR(20) NOT NULL DEFAULT 'Activa' CHECK (Estado IN ('Activa', 'Anulada'))
    );
END
GO

-- 6. Tabla DetalleFacturas
IF OBJECT_ID(N'dbo.DetalleFacturas', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DetalleFacturas (
        IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
        NumeroFactura NVARCHAR(20) NOT NULL FOREIGN KEY REFERENCES dbo.Facturas(NumeroFactura),
        CodigoProducto NVARCHAR(20) NOT NULL FOREIGN KEY REFERENCES dbo.Productos(Codigo),
        NombreProducto NVARCHAR(120) NOT NULL,
        PrecioUnitario DECIMAL(10, 2) NOT NULL,
        Cantidad INT NOT NULL CHECK (Cantidad > 0),
        SubtotalLinea DECIMAL(10, 2) NOT NULL
    );
END
GO

-- ================= DATOS INICIALES (SEED DATA) =================

IF NOT EXISTS (SELECT 1 FROM dbo.Categorias)
BEGIN
    INSERT INTO dbo.Categorias (Nombre, Descripcion) VALUES
    (N'Electrónica', N'Dispositivos y accesorios'),
    (N'Víveres', N'Productos de consumo básico'),
    (N'Papelería', N'Útiles y oficina');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Productos)
BEGIN
    INSERT INTO dbo.Productos (Codigo, Nombre, PrecioUnitario, Stock, IdCategoria) VALUES
    (N'P001', N'Mouse inalámbrico', 12.50, 20, 1),
    (N'P002', N'Arroz 1kg', 1.20, 3, 2),
    (N'P003', N'Teclado mecánico', 45.00, 8, 1),
    (N'P004', N'Aceite 1L', 3.50, 30, 2),
    (N'P005', N'Cuaderno universitario', 2.25, 50, 3),
    (N'P006', N'Audífonos', 18.00, 12, 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Clientes)
BEGIN
    INSERT INTO dbo.Clientes (CedulaRuc, Nombres, Apellidos, Direccion, Telefono, Email) VALUES
    (N'0912345678', N'Ana', N'Pérez', N'Av. 9 de Octubre', N'0991234567', N'ana@mail.com'),
    (N'0923456789', N'Luis', N'Mora', N'Calle 10 y Rumichaca', N'0987654321', N'luis@mail.com'),
    (N'0934567890', N'Marta', N'Ruiz', N'Cdla. Kennedy', N'0976543210', N'marta@mail.com');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios)
BEGIN
    INSERT INTO dbo.Usuarios (Username, PasswordHash, NombreCompleto, Rol) VALUES
    (N'admin', N'admin123', N'Administrador del Sistema', N'Administrador'),
    (N'cajero', N'cajero123', N'Cajero de Turno', N'Cajero');
END
GO

PRINT N'Base de datos SistemaFacturacionDB creada e inicializada correctamente.';
GO
