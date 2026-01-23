
IF DB_ID(N'FASME') IS NULL
BEGIN
    CREATE DATABASE FASME;
END
GO

USE FASME;
GO

IF OBJECT_ID(N'dbo.LogEntries', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LogEntries (
        id               BIGINT IDENTITY(1,1) NOT NULL,
        [message]        NVARCHAR(MAX) COLLATE Thai_CI_AS NULL,
        [exception]      NVARCHAR(MAX) COLLATE Thai_CI_AS NULL,
        request_id       UNIQUEIDENTIFIER NULL,
        is_success       BIT NOT NULL,
        [method]         VARCHAR(100) COLLATE Thai_CI_AS NULL,
        log_level        VARCHAR(20)  COLLATE Thai_CI_AS NULL,
        request_data     VARCHAR(MAX) COLLATE Thai_CI_AS NULL,
        response_data    VARCHAR(MAX) COLLATE Thai_CI_AS NULL,
        created_at_offset DATETIMEOFFSET NULL,
        username         VARCHAR(30)  COLLATE Thai_CI_AS NULL,
        user_action      VARCHAR(100) COLLATE Thai_CI_AS NULL,
        CONSTRAINT PK_LogEntries PRIMARY KEY (id)
    );
END
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products (
        id          BIGINT IDENTITY(1,1) NOT NULL,
        [name]      NVARCHAR(255) COLLATE Thai_CI_AS NOT NULL,
        sku         NVARCHAR(20)  COLLATE Thai_CI_AS NULL,
        price       DECIMAL(18,2) NOT NULL,
        stock       INT NOT NULL,
        category    NVARCHAR(30)  COLLATE Thai_CI_AS NULL,
        created_at  DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        updated_at  DATETIMEOFFSET NULL,
        CONSTRAINT PK_Products PRIMARY KEY (id)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    INSERT INTO dbo.Products ([name], sku, price, stock, category)
    VALUES
    (N'Laptop Pro 15',      N'LP15-2024', 1999.99,  50,  N'Electronics'),
    (N'Wireless Mouse',     N'WM-100',       29.99, 200,  N'Accessories'),
    (N'Mechanical Keyboard',N'MK-200',       89.99, 150,  N'Accessories'),
    (N'4K Monitor 27"',     N'4K27-2024',   399.99,  75,  N'Electronics'),
    (N'USB-C Hub',          N'USBC-HUB1',    49.99, 300,  N'Accessories');
END
GO
