-- =============================================
-- Prueba Técnica Dinet: Gestión de Inventario
-- Script de Inicialización de Base de Datos
-- =============================================

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'InventarioDB')
BEGIN
    ALTER DATABASE InventarioDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE InventarioDB;
END
GO

CREATE DATABASE InventarioDB;
GO

USE InventarioDB;
GO

-- 1. Creación de Tabla MOV_INVENTARIO
CREATE TABLE dbo.MOV_INVENTARIO(
    COD_CIA varchar(5) NOT NULL,
    COMPANIA_VENTA_3 varchar(5) NOT NULL,
    ALMACEN_VENTA varchar(10) NOT NULL,
    TIPO_MOVIMIENTO varchar(2) NOT NULL,
    TIPO_DOCUMENTO varchar(2) NOT NULL,
    NRO_DOCUMENTO varchar(50) NOT NULL,
    COD_ITEM_2 varchar(50) NOT NULL,
    PROVEEDOR varchar(100) NULL,
    ALMACEN_DESTINO varchar(50) NULL,
    CANTIDAD int NULL,
    DOC_REF_1 varchar(50) NULL,
    DOC_REF_2 varchar(50) NULL,
    DOC_REF_3 varchar(50) NULL,
    DOC_REF_4 varchar(50) NULL,
    DOC_REF_5 varchar(50) NULL,
    FECHA_TRANSACCION DATE NULL,
    CONSTRAINT PK_MOV_INVENTARIO PRIMARY KEY (
        COD_CIA, 
        COMPANIA_VENTA_3, 
        ALMACEN_VENTA, 
        TIPO_MOVIMIENTO, 
        TIPO_DOCUMENTO, 
        NRO_DOCUMENTO, 
        COD_ITEM_2
    )
);
GO

-- 2. Stored Procedure: Consultar
CREATE PROCEDURE sp_ConsultarMovimientos
    @FechaInicio DATE = NULL,
    @FechaFin DATE = NULL,
    @TipoMovimiento varchar(2) = NULL,
    @NroDocumento varchar(50) = NULL
AS
BEGIN
    SELECT * FROM MOV_INVENTARIO
    WHERE (@FechaInicio IS NULL OR FECHA_TRANSACCION >= @FechaInicio)
      AND (@FechaFin IS NULL OR FECHA_TRANSACCION <= @FechaFin)
      AND (@TipoMovimiento IS NULL OR TIPO_MOVIMIENTO = @TipoMovimiento)
      AND (@NroDocumento IS NULL OR NRO_DOCUMENTO LIKE '%' + @NroDocumento + '%');
END
GO

-- 3. Stored Procedure: Insertar
CREATE PROCEDURE sp_Insertar
    @COD_CIA varchar(5),
    @COMPANIA_VENTA_3 varchar(5),
    @ALMACEN_VENTA varchar(10),
    @TIPO_MOVIMIENTO varchar(2),
    @TIPO_DOCUMENTO varchar(2),
    @NRO_DOCUMENTO varchar(50),
    @COD_ITEM_2 varchar(50),
    @PROVEEDOR varchar(100) = NULL,
    @ALMACEN_DESTINO varchar(50) = NULL,
    @CANTIDAD int = NULL,
    @DOC_REF_1 varchar(50) = NULL,
    @DOC_REF_2 varchar(50) = NULL,
    @DOC_REF_3 varchar(50) = NULL,
    @DOC_REF_4 varchar(50) = NULL,
    @DOC_REF_5 varchar(50) = NULL,
    @FECHA_TRANSACCION DATE = NULL
AS
BEGIN
    INSERT INTO MOV_INVENTARIO (
        COD_CIA, COMPANIA_VENTA_3, ALMACEN_VENTA, TIPO_MOVIMIENTO, TIPO_DOCUMENTO, 
        NRO_DOCUMENTO, COD_ITEM_2, PROVEEDOR, ALMACEN_DESTINO, CANTIDAD, 
        DOC_REF_1, DOC_REF_2, DOC_REF_3, DOC_REF_4, DOC_REF_5, FECHA_TRANSACCION
    )
    VALUES (
        @COD_CIA, @COMPANIA_VENTA_3, @ALMACEN_VENTA, @TIPO_MOVIMIENTO, @TIPO_DOCUMENTO, 
        @NRO_DOCUMENTO, @COD_ITEM_2, @PROVEEDOR, @ALMACEN_DESTINO, @CANTIDAD, 
        @DOC_REF_1, @DOC_REF_2, @DOC_REF_3, @DOC_REF_4, @DOC_REF_5, 
        ISNULL(@FECHA_TRANSACCION, CAST(GETDATE() AT TIME ZONE 'UTC' AT TIME ZONE 'SA Pacific Standard Time' AS DATE))
    );
END
GO

-- 4. Stored Procedure: Actualizar
CREATE PROCEDURE sp_Actualizar
    @COD_CIA varchar(5),
    @COMPANIA_VENTA_3 varchar(5),
    @ALMACEN_VENTA varchar(10),
    @TIPO_MOVIMIENTO varchar(2),
    @TIPO_DOCUMENTO varchar(2),
    @NRO_DOCUMENTO varchar(50),
    @COD_ITEM_2 varchar(50),
    @PROVEEDOR varchar(100) = NULL,
    @ALMACEN_DESTINO varchar(50) = NULL,
    @CANTIDAD int = NULL,
    @DOC_REF_1 varchar(50) = NULL,
    @DOC_REF_2 varchar(50) = NULL,
    @DOC_REF_3 varchar(50) = NULL,
    @DOC_REF_4 varchar(50) = NULL,
    @DOC_REF_5 varchar(50) = NULL,
    @FECHA_TRANSACCION DATE = NULL
AS
BEGIN
    UPDATE MOV_INVENTARIO
    SET PROVEEDOR = @PROVEEDOR,
        ALMACEN_DESTINO = @ALMACEN_DESTINO,
        CANTIDAD = @CANTIDAD,
        DOC_REF_1 = @DOC_REF_1,
        DOC_REF_2 = @DOC_REF_2,
        DOC_REF_3 = @DOC_REF_3,
        DOC_REF_4 = @DOC_REF_4,
        DOC_REF_5 = @DOC_REF_5,
        FECHA_TRANSACCION = @FECHA_TRANSACCION
    WHERE COD_CIA = @COD_CIA
      AND COMPANIA_VENTA_3 = @COMPANIA_VENTA_3
      AND ALMACEN_VENTA = @ALMACEN_VENTA
      AND TIPO_MOVIMIENTO = @TIPO_MOVIMIENTO
      AND TIPO_DOCUMENTO = @TIPO_DOCUMENTO
      AND NRO_DOCUMENTO = @NRO_DOCUMENTO
      AND COD_ITEM_2 = @COD_ITEM_2;
END
GO

-- 5. Stored Procedure: Eliminar
CREATE PROCEDURE sp_Eliminar
    @COD_CIA varchar(5),
    @COMPANIA_VENTA_3 varchar(5),
    @ALMACEN_VENTA varchar(10),
    @TIPO_MOVIMIENTO varchar(2),
    @TIPO_DOCUMENTO varchar(2),
    @NRO_DOCUMENTO varchar(50),
    @COD_ITEM_2 varchar(50)
AS
BEGIN
    DELETE FROM MOV_INVENTARIO
    WHERE COD_CIA = @COD_CIA
      AND COMPANIA_VENTA_3 = @COMPANIA_VENTA_3
      AND ALMACEN_VENTA = @ALMACEN_VENTA
      AND TIPO_MOVIMIENTO = @TIPO_MOVIMIENTO
      AND TIPO_DOCUMENTO = @TIPO_DOCUMENTO
      AND NRO_DOCUMENTO = @NRO_DOCUMENTO
      AND COD_ITEM_2 = @COD_ITEM_2;
END
GO
