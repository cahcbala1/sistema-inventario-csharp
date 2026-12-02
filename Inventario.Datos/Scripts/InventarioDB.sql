/* =============================================================
   SISTEMA DE INVENTARIO - Script de base de datos
   Motor: SQL Server (LocalDB)
   Tablas: Categoria, Producto, Movimiento, MovimientoDetalle
   ============================================================= */
IF DB_ID('InventarioDB') IS NULL
    CREATE DATABASE InventarioDB;
GO

USE InventarioDB;
GO

/* ----------------------------- CATEGORIA ----------------------------- */
IF OBJECT_ID('dbo.Categoria') IS NULL
CREATE TABLE dbo.Categoria
(
    CategoriaId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categoria PRIMARY KEY,
    Nombre       NVARCHAR(60)  NOT NULL CONSTRAINT UQ_Categoria_Nombre UNIQUE,
    Descripcion  NVARCHAR(200) NULL,
    Activo       BIT NOT NULL CONSTRAINT DF_Categoria_Activo DEFAULT (1)
);
GO

/* ----------------------------- PRODUCTO ------------------------------ */
IF OBJECT_ID('dbo.Producto') IS NULL
CREATE TABLE dbo.Producto
(
    ProductoId    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Producto PRIMARY KEY,
    Codigo        NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Producto_Codigo UNIQUE,
    Nombre        NVARCHAR(100) NOT NULL,
    CategoriaId   INT NOT NULL CONSTRAINT FK_Producto_Categoria REFERENCES dbo.Categoria(CategoriaId),
    UnidadMedida  NVARCHAR(20)  NOT NULL CONSTRAINT DF_Producto_Unidad DEFAULT ('UND'),
    PrecioCosto   DECIMAL(12,2) NOT NULL CONSTRAINT DF_Producto_Costo DEFAULT (0),
    PrecioVenta   DECIMAL(12,2) NOT NULL CONSTRAINT DF_Producto_Venta DEFAULT (0),
    StockMinimo   INT NOT NULL CONSTRAINT DF_Producto_StockMin DEFAULT (0),
    Stock         INT NOT NULL CONSTRAINT DF_Producto_Stock DEFAULT (0),
    Activo        BIT NOT NULL CONSTRAINT DF_Producto_Activo DEFAULT (1),
    CONSTRAINT CK_Producto_Precios CHECK (PrecioCosto >= 0 AND PrecioVenta >= 0),
    CONSTRAINT CK_Producto_Stock   CHECK (Stock >= 0 AND StockMinimo >= 0)
);
GO

/* ---------------------------- MOVIMIENTO ----------------------------- */
/* Encabezado. Naturaleza: E = Entrada, S = Salida                       */
IF OBJECT_ID('dbo.Movimiento') IS NULL
CREATE TABLE dbo.Movimiento
(
    MovimientoId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Movimiento PRIMARY KEY,
    Fecha          DATE NOT NULL,
    TipoMovimiento NVARCHAR(20) NOT NULL,
    Naturaleza     CHAR(1) NOT NULL,
    Documento      NVARCHAR(30)  NULL,
    Tercero        NVARCHAR(100) NULL,
    Observacion    NVARCHAR(250) NULL,
    Total          DECIMAL(14,2) NOT NULL CONSTRAINT DF_Movimiento_Total DEFAULT (0),
    Anulado        BIT NOT NULL CONSTRAINT DF_Movimiento_Anulado DEFAULT (0),
    FechaRegistro  DATETIME2(0) NOT NULL CONSTRAINT DF_Movimiento_FechaReg DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_Movimiento_Tipo CHECK (TipoMovimiento IN ('COMPRA','VENTA','AJUSTE ENTRADA','AJUSTE SALIDA')),
    CONSTRAINT CK_Movimiento_Naturaleza CHECK (Naturaleza IN ('E','S'))
);
GO

/* ------------------------ MOVIMIENTO_DETALLE ------------------------- */
IF OBJECT_ID('dbo.MovimientoDetalle') IS NULL
CREATE TABLE dbo.MovimientoDetalle
(
    MovimientoDetalleId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MovimientoDetalle PRIMARY KEY,
    MovimientoId   INT NOT NULL CONSTRAINT FK_Detalle_Movimiento REFERENCES dbo.Movimiento(MovimientoId) ON DELETE CASCADE,
    ProductoId     INT NOT NULL CONSTRAINT FK_Detalle_Producto REFERENCES dbo.Producto(ProductoId),
    Cantidad       INT NOT NULL,
    PrecioUnitario DECIMAL(12,2) NOT NULL,
    Subtotal       AS (CONVERT(DECIMAL(14,2), Cantidad * PrecioUnitario)) PERSISTED,
    CONSTRAINT CK_Detalle_Cantidad CHECK (Cantidad > 0),
    CONSTRAINT CK_Detalle_Precio   CHECK (PrecioUnitario >= 0)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Movimiento_Fecha')
    CREATE INDEX IX_Movimiento_Fecha ON dbo.Movimiento(Fecha);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Detalle_Producto')
    CREATE INDEX IX_Detalle_Producto ON dbo.MovimientoDetalle(ProductoId);
GO

/* =============================================================
   DATOS DE EJEMPLO (solo si la base esta vacia)
   ============================================================= */
IF NOT EXISTS (SELECT 1 FROM dbo.Categoria)
BEGIN
    INSERT INTO dbo.Categoria (Nombre, Descripcion) VALUES
    (N'Bebidas',      N'Refrescos, jugos y agua embotellada'),
    (N'Abarrotes',    N'Productos de consumo básico'),
    (N'Limpieza',     N'Artículos de limpieza del hogar'),
    (N'Papelería',    N'Útiles escolares y de oficina');

    INSERT INTO dbo.Producto (Codigo, Nombre, CategoriaId, UnidadMedida, PrecioCosto, PrecioVenta, StockMinimo) VALUES
    (N'BEB-001', N'Agua embotellada 600 ml',  1, N'UND',   0.35,  0.75, 24),
    (N'BEB-002', N'Refresco de cola 2 L',     1, N'UND',   1.40,  2.25, 12),
    (N'BEB-003', N'Jugo de naranja 1 L',      1, N'UND',   1.10,  1.85, 10),
    (N'ABA-001', N'Arroz 5 lb',               2, N'BOLSA', 2.60,  3.75, 15),
    (N'ABA-002', N'Aceite vegetal 1 L',       2, N'UND',   2.10,  3.10, 10),
    (N'ABA-003', N'Azúcar 4 lb',              2, N'BOLSA', 1.75,  2.60, 10),
    (N'LIM-001', N'Detergente en polvo 1 kg', 3, N'UND',   2.30,  3.50,  8),
    (N'LIM-002', N'Cloro 1 galón',            3, N'UND',   1.80,  2.95,  6),
    (N'PAP-001', N'Cuaderno 100 hojas',       4, N'UND',   0.90,  1.60, 20),
    (N'PAP-002', N'Bolígrafo azul (caja 12)', 4, N'CAJA',  2.40,  3.90,  5);

    DECLARE @m INT;
    DECLARE @mesAnt2 DATE = DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1));
    DECLARE @mesAnt1 DATE = DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1));
    DECLARE @mesAct  DATE = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);

    /* Inventario inicial (hace dos meses) */
    INSERT INTO dbo.Movimiento (Fecha, TipoMovimiento, Naturaleza, Documento, Tercero, Observacion)
    VALUES (DATEADD(DAY, 1, @mesAnt2), 'AJUSTE ENTRADA', 'E', 'INV-INICIAL', NULL, N'Carga de inventario inicial');
    SET @m = SCOPE_IDENTITY();
    INSERT INTO dbo.MovimientoDetalle (MovimientoId, ProductoId, Cantidad, PrecioUnitario) VALUES
    (@m, 1, 120, 0.35), (@m, 2, 48, 1.40), (@m, 3, 30, 1.10), (@m, 4, 40, 2.60), (@m, 5, 25, 2.10),
    (@m, 6, 30, 1.75), (@m, 7, 20, 2.30), (@m, 8, 18, 1.80), (@m, 9, 60, 0.90), (@m, 10, 15, 2.40);

    INSERT INTO dbo.Movimiento (Fecha, TipoMovimiento, Naturaleza, Documento, Tercero, Observacion)
    VALUES (DATEADD(DAY, 14, @mesAnt2), 'VENTA', 'S', 'FAC-0001', N'Cliente contado', NULL);
    SET @m = SCOPE_IDENTITY();
    INSERT INTO dbo.MovimientoDetalle (MovimientoId, ProductoId, Cantidad, PrecioUnitario) VALUES
    (@m, 1, 40, 0.75), (@m, 2, 12, 2.25), (@m, 4, 10, 3.75), (@m, 9, 15, 1.60);

    /* Mes anterior */
    INSERT INTO dbo.Movimiento (Fecha, TipoMovimiento, Naturaleza, Documento, Tercero, Observacion)
    VALUES (DATEADD(DAY, 3, @mesAnt1), 'COMPRA', 'E', 'OC-0101', N'Distribuidora del Caribe', N'Reposición de bebidas');
    SET @m = SCOPE_IDENTITY();
    INSERT INTO dbo.MovimientoDetalle (MovimientoId, ProductoId, Cantidad, PrecioUnitario) VALUES
    (@m, 1, 96, 0.35), (@m, 2, 24, 1.40), (@m, 3, 20, 1.10);

    INSERT INTO dbo.Movimiento (Fecha, TipoMovimiento, Naturaleza, Documento, Tercero, Observacion)
    VALUES (DATEADD(DAY, 20, @mesAnt1), 'VENTA', 'S', 'FAC-0002', N'Mini Super La Esquina', NULL);
    SET @m = SCOPE_IDENTITY();
    INSERT INTO dbo.MovimientoDetalle (MovimientoId, ProductoId, Cantidad, PrecioUnitario) VALUES
    (@m, 1, 60, 0.75), (@m, 3, 18, 1.85), (@m, 5, 10, 3.10), (@m, 6, 12, 2.60), (@m, 7, 8, 3.50);

    /* Mes actual */
    INSERT INTO dbo.Movimiento (Fecha, TipoMovimiento, Naturaleza, Documento, Tercero, Observacion)
    VALUES (DATEADD(DAY, 2, @mesAct), 'COMPRA', 'E', 'OC-0102', N'Comercial Bocas S.A.', N'Compra de abarrotes y limpieza');
    SET @m = SCOPE_IDENTITY();
    INSERT INTO dbo.MovimientoDetalle (MovimientoId, ProductoId, Cantidad, PrecioUnitario) VALUES
    (@m, 4, 30, 2.60), (@m, 5, 20, 2.10), (@m, 6, 20, 1.75), (@m, 7, 12, 2.30), (@m, 8, 10, 1.80);

    INSERT INTO dbo.Movimiento (Fecha, TipoMovimiento, Naturaleza, Documento, Tercero, Observacion)
    VALUES (DATEADD(DAY, 9, @mesAct), 'VENTA', 'S', 'FAC-0003', N'Escuela Primaria Almirante', N'Útiles escolares');
    SET @m = SCOPE_IDENTITY();
    INSERT INTO dbo.MovimientoDetalle (MovimientoId, ProductoId, Cantidad, PrecioUnitario) VALUES
    (@m, 9, 35, 1.60), (@m, 10, 6, 3.90), (@m, 1, 50, 0.75);

    INSERT INTO dbo.Movimiento (Fecha, TipoMovimiento, Naturaleza, Documento, Tercero, Observacion)
    VALUES (DATEADD(DAY, 12, @mesAct), 'AJUSTE SALIDA', 'S', 'AJ-0001', NULL, N'Producto dañado');
    SET @m = SCOPE_IDENTITY();
    INSERT INTO dbo.MovimientoDetalle (MovimientoId, ProductoId, Cantidad, PrecioUnitario) VALUES
    (@m, 2, 3, 1.40), (@m, 8, 2, 1.80);

    /* Totales de cada encabezado */
    UPDATE m SET Total = ISNULL((SELECT SUM(d.Subtotal) FROM dbo.MovimientoDetalle d WHERE d.MovimientoId = m.MovimientoId), 0)
    FROM dbo.Movimiento m;

    /* Existencia actual calculada a partir de los movimientos */
    UPDATE p SET Stock = ISNULL((
        SELECT SUM(CASE m.Naturaleza WHEN 'E' THEN d.Cantidad ELSE -d.Cantidad END)
        FROM dbo.MovimientoDetalle d
        INNER JOIN dbo.Movimiento m ON m.MovimientoId = d.MovimientoId
        WHERE d.ProductoId = p.ProductoId AND m.Anulado = 0), 0)
    FROM dbo.Producto p;
END
GO
