-- ============================================================================
-- E-Commerce Product Management System (Lab 8) - SQL Server Setup Script
-- Compatible with SQL Server 2019+, SQL Server Express, and LocalDB (VS 2026)
-- ============================================================================

IF DB_ID(N'EcommerceProductsDb') IS NULL
BEGIN
    CREATE DATABASE [EcommerceProductsDb];
END
GO

USE [EcommerceProductsDb];
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Products]
    (
        [Id]          INT             IDENTITY(1,1) NOT NULL,
        [Name]        NVARCHAR(150)   NOT NULL,
        [Price]       DECIMAL(10, 2)  NOT NULL,
        [Category]    NVARCHAR(80)    NOT NULL,
        [Stock]       INT             NOT NULL CONSTRAINT [DF_Products_Stock] DEFAULT (0),
        [Description] NVARCHAR(1000)  NULL,
        [CreatedAt]   DATETIME2       NOT NULL CONSTRAINT [DF_Products_CreatedAt] DEFAULT (GETUTCDATE()),
        CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [CK_Products_Price] CHECK ([Price] > 0),
        CONSTRAINT [CK_Products_Stock] CHECK ([Stock] >= 0)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Products])
BEGIN
    INSERT INTO [dbo].[Products] ([Name], [Price], [Category], [Stock], [Description])
    VALUES
        (N'Wireless Mechanical Keyboard', 89.99, N'Electronics', 32, N'Compact 75% hot-swappable mechanical keyboard with RGB backlight and USB-C.'),
        (N'Noise-Cancelling Headphones', 149.50, N'Audio', 15, N'Over-ear Bluetooth 5.3 headphones with active noise cancellation and 35-hour battery.'),
        (N'Ergonomic Office Mouse', 49.00, N'Electronics', 48, N'Vertical wireless mouse designed to reduce wrist strain during long workdays.'),
        (N'Stainless Steel Water Bottle', 24.99, N'Lifestyle', 60, N'Double-wall vacuum insulated 750ml bottle that keeps drinks cold for 24 hours.'),
        (N'USB-C 7-in-1 Hub', 39.95, N'Accessories', 4, N'Aluminum multiport adapter with 4K HDMI, 100W PD pass-through, and SD card reader.');
END
GO
