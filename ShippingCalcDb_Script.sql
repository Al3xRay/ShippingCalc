-- ============================================================
-- SCRIPT DE BASE DE DATOS
-- Calculadora de Tarifas de Envío Internacional
-- SQL Server 2022 | Compatible con Windows 11
-- ============================================================
-- Referencia: SAD_05_Vista_de_Datos.md
-- Ejecutar en: SQL Server Management Studio (SSMS)
--              o Azure Data Studio
-- ============================================================

-- ============================================================
-- 1. CREACIÓN DE LA BASE DE DATOS
-- ============================================================

USE master;
GO

-- Eliminar la base de datos si ya existe (solo para desarrollo)
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'ShippingCalcDb')
BEGIN
    ALTER DATABASE ShippingCalcDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ShippingCalcDb;
END
GO

CREATE DATABASE ShippingCalcDb;
GO

USE ShippingCalcDb;
GO

-- ============================================================
-- 2. TABLA: Countries
-- ============================================================
-- Almacena los países de destino disponibles para el cálculo
-- de tarifas de envío.
-- Referencia: SAD sección 5.1, RF-02 (SRS)
-- ============================================================

CREATE TABLE Countries (
    Id          INT             IDENTITY(1,1)   NOT NULL,
    Name        NVARCHAR(100)                   NOT NULL,
    Code        NVARCHAR(10)                    NOT NULL,
    IsActive    BIT                             NOT NULL    DEFAULT 1,
    CreatedAt   DATETIME2(7)                    NOT NULL    DEFAULT GETUTCDATE(),
    UpdatedAt   DATETIME2(7)                    NOT NULL    DEFAULT GETUTCDATE(),

    CONSTRAINT PK_Countries PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_Countries_Code UNIQUE (Code),
    CONSTRAINT UQ_Countries_Name UNIQUE (Name)
);
GO

-- ============================================================
-- 3. TABLA: ShippingRates
-- ============================================================
-- Almacena la tarifa por kilogramo asociada a cada país.
-- Relación 1:1 con Countries (una tarifa por país).
-- Referencia: SAD sección 5.1, RF-03 (SRS)
-- ============================================================

CREATE TABLE ShippingRates (
    Id          INT             IDENTITY(1,1)   NOT NULL,
    CountryId   INT                             NOT NULL,
    RatePerKg   DECIMAL(18,2)                   NOT NULL,
    CreatedAt   DATETIME2(7)                    NOT NULL    DEFAULT GETUTCDATE(),
    UpdatedAt   DATETIME2(7)                    NOT NULL    DEFAULT GETUTCDATE(),

    CONSTRAINT PK_ShippingRates PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_ShippingRates_Countries FOREIGN KEY (CountryId)
        REFERENCES Countries(Id)
        ON DELETE CASCADE,
    CONSTRAINT UQ_ShippingRates_CountryId UNIQUE (CountryId),
    CONSTRAINT CK_ShippingRates_RatePerKg CHECK (RatePerKg > 0)
);
GO

-- ============================================================
-- 4. TABLA: AdminUsers
-- ============================================================
-- Almacena los usuarios administradores con acceso al panel
-- de gestión de países y tarifas (autenticación JWT).
-- Referencia: SAD sección 5.1, SAD sección 7.1
-- ============================================================

CREATE TABLE AdminUsers (
    Id              INT             IDENTITY(1,1)   NOT NULL,
    Username        NVARCHAR(50)                    NOT NULL,
    PasswordHash    NVARCHAR(255)                   NOT NULL,
    Role            NVARCHAR(50)                    NOT NULL    DEFAULT 'Administrator',
    CreatedAt       DATETIME2(7)                    NOT NULL    DEFAULT GETUTCDATE(),

    CONSTRAINT PK_AdminUsers PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_AdminUsers_Username UNIQUE (Username)
);
GO

-- ============================================================
-- 5. ÍNDICES ADICIONALES
-- ============================================================
-- Optimizan las consultas más frecuentes del sistema.
-- Referencia: SAD sección 9 (trazabilidad RNF-01 rendimiento)
-- ============================================================

-- Búsqueda de país por código (usado en el cálculo de tarifa)
CREATE NONCLUSTERED INDEX IX_Countries_Code
    ON Countries(Code)
    INCLUDE (Name, IsActive);
GO

-- Búsqueda de tarifa por CountryId (JOIN en el cálculo)
CREATE NONCLUSTERED INDEX IX_ShippingRates_CountryId
    ON ShippingRates(CountryId)
    INCLUDE (RatePerKg);
GO

-- Búsqueda de admin por username (usado en login)
CREATE NONCLUSTERED INDEX IX_AdminUsers_Username
    ON AdminUsers(Username)
    INCLUDE (PasswordHash, Role);
GO

-- Filtrar solo países activos (usado en el dropdown público)
CREATE NONCLUSTERED INDEX IX_Countries_IsActive
    ON Countries(IsActive)
    WHERE IsActive = 1;
GO

-- ============================================================
-- 6. DATOS INICIALES (SEED)
-- ============================================================
-- Reglas de negocio definidas en el caso de negocio:
--   India:          peso × $5  USD
--   Estados Unidos: peso × $8  USD
--   Reino Unido:    peso × $10 USD
--
-- Usuario admin por defecto.
-- Referencia: SAD sección 5.2, RF-03 (SRS)
-- ============================================================

-- 6.1 Países
INSERT INTO Countries (Name, Code, IsActive, CreatedAt, UpdatedAt)
VALUES
    (N'India',              N'IN',  1,  GETUTCDATE(),   GETUTCDATE()),
    (N'Estados Unidos',     N'US',  1,  GETUTCDATE(),   GETUTCDATE()),
    (N'Reino Unido',        N'UK',  1,  GETUTCDATE(),   GETUTCDATE());
GO

-- 6.2 Tarifas de envío
-- Cada tarifa se vincula al país correspondiente por su Id
INSERT INTO ShippingRates (CountryId, RatePerKg, CreatedAt, UpdatedAt)
VALUES
    (1,     5.00,   GETUTCDATE(),   GETUTCDATE()),   -- India:          $5/kg
    (2,     8.00,   GETUTCDATE(),   GETUTCDATE()),   -- Estados Unidos: $8/kg
    (3,    10.00,   GETUTCDATE(),   GETUTCDATE());    -- Reino Unido:    $10/kg
GO

-- 6.3 Usuario administrador
-- IMPORTANTE: El hash de abajo es un placeholder.
-- En producción, el AuthService genera el hash con BCrypt
-- al momento de crear o actualizar la contraseña.
-- Hash BCrypt de ejemplo para la contraseña "Admin123!"
INSERT INTO AdminUsers (Username, PasswordHash, Role, CreatedAt)
VALUES
    (N'admin',
     N'$2a$11$K7VxQ3s8PqF5R2ZGh1JvYOe7gHJkM5Dw4C9bN2mL8xAyT0pWqS6u',
     N'Administrator',
     GETUTCDATE());
GO

-- ============================================================
-- 7. PROCEDIMIENTO: Cálculo de tarifa (opcional)
-- ============================================================
-- Encapsula la lógica de cálculo en el servidor de BD.
-- Puede ser invocado directamente o servir como respaldo
-- de la lógica implementada en ShippingService (C#).
-- Referencia: RF-03 (SRS), SAD sección 4.2
-- ============================================================

CREATE PROCEDURE sp_CalculateShippingRate
    @Weight         DECIMAL(18,2),
    @WeightUnit     NVARCHAR(2),        -- 'kg' o 'lb'
    @CountryCode    NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    -- Validar peso
    IF @Weight <= 0
    BEGIN
        RAISERROR('El peso debe ser un número mayor a 0.', 16, 1);
        RETURN;
    END

    -- Buscar país y tarifa
    DECLARE @CountryName    NVARCHAR(100);
    DECLARE @RatePerKg      DECIMAL(18,2);
    DECLARE @IsActive       BIT;

    SELECT
        @CountryName = c.Name,
        @RatePerKg   = sr.RatePerKg,
        @IsActive    = c.IsActive
    FROM Countries c
    INNER JOIN ShippingRates sr ON sr.CountryId = c.Id
    WHERE c.Code = @CountryCode;

    -- Validar que el país existe
    IF @CountryName IS NULL
    BEGIN
        RAISERROR('País de destino no encontrado.', 16, 1);
        RETURN;
    END

    -- Validar que el país está activo
    IF @IsActive = 0
    BEGIN
        RAISERROR('El país seleccionado no está disponible actualmente.', 16, 1);
        RETURN;
    END

    -- Convertir libras a kilogramos si aplica
    DECLARE @WeightInKg DECIMAL(18,4);

    IF LOWER(@WeightUnit) = 'lb'
        SET @WeightInKg = @Weight * 0.453592;
    ELSE
        SET @WeightInKg = @Weight;

    -- Calcular costo total
    DECLARE @TotalCost DECIMAL(18,2);
    SET @TotalCost = ROUND(@WeightInKg * @RatePerKg, 2);

    -- Retornar resultado
    SELECT
        @Weight         AS OriginalWeight,
        @WeightUnit     AS OriginalUnit,
        ROUND(@WeightInKg, 2) AS WeightInKg,
        @CountryName    AS CountryName,
        @RatePerKg      AS RatePerKg,
        @TotalCost      AS TotalCost,
        'USD'           AS Currency;
END
GO

-- ============================================================
-- 8. VISTA: Países con sus tarifas
-- ============================================================
-- Simplifica la consulta de países + tarifas en una sola vista.
-- Útil para el dropdown público y el panel de administración.
-- ============================================================

CREATE VIEW vw_CountriesWithRates
AS
    SELECT
        c.Id            AS CountryId,
        c.Name          AS CountryName,
        c.Code          AS CountryCode,
        sr.RatePerKg    AS RatePerKg,
        c.IsActive      AS IsActive,
        c.CreatedAt     AS CreatedAt,
        c.UpdatedAt     AS UpdatedAt
    FROM Countries c
    INNER JOIN ShippingRates sr ON sr.CountryId = c.Id;
GO

-- ============================================================
-- 9. VERIFICACIÓN DE DATOS
-- ============================================================
-- Consultas de verificación para confirmar que todo se creó
-- correctamente. Ejecutar después del script completo.
-- ============================================================

PRINT '========================================';
PRINT ' VERIFICACIÓN DE LA BASE DE DATOS';
PRINT '========================================';
PRINT '';

-- 9.1 Verificar tablas creadas
PRINT '>> Tablas creadas:';
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- 9.2 Verificar países y tarifas
PRINT '>> Países con tarifas:';
SELECT * FROM vw_CountriesWithRates;

-- 9.3 Verificar usuario admin
PRINT '>> Usuarios administradores:';
SELECT Id, Username, Role, CreatedAt
FROM AdminUsers;

-- 9.4 Probar el procedimiento de cálculo
PRINT '>> Prueba de cálculo: 10 kg a Reino Unido (esperado: $100.00)';
EXEC sp_CalculateShippingRate
    @Weight = 10.00,
    @WeightUnit = 'kg',
    @CountryCode = 'UK';

PRINT '>> Prueba de cálculo: 22 lb a India (esperado: ~$49.90)';
EXEC sp_CalculateShippingRate
    @Weight = 22.00,
    @WeightUnit = 'lb',
    @CountryCode = 'IN';

PRINT '>> Prueba de cálculo: 5 lb a Estados Unidos (esperado: ~$18.14)';
EXEC sp_CalculateShippingRate
    @Weight = 5.00,
    @WeightUnit = 'lb',
    @CountryCode = 'US';

PRINT '';
PRINT '========================================';
PRINT ' BASE DE DATOS CREADA EXITOSAMENTE';
PRINT '========================================';
GO
