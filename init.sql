
IF DB_ID(N'FASME') IS NULL
BEGIN
    CREATE DATABASE FASME;
END
USE FASME;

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


IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Products (
	    id          BIGINT IDENTITY(1,1) NOT NULL,
	    [name]      NVARCHAR(255) COLLATE Thai_CI_AS NOT NULL,
	    sku         NVARCHAR(20)  COLLATE Thai_CI_AS NOT NULL,
	    price       DECIMAL(18,2) NOT NULL,
	    stock       INT NOT NULL,
	    category    NVARCHAR(30)  COLLATE Thai_CI_AS NULL,
	    created_at  DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
	    updated_at  DATETIMEOFFSET NULL,
	
	    CONSTRAINT PK_Products PRIMARY KEY (id),
	    CONSTRAINT UQ_Products_SKU UNIQUE (sku)
	);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    INSERT INTO dbo.Products ([name], sku, price, stock, category)
    VALUES
    (N'ข้าวผัด', N'FOOD0001', 45,  20,  N'อาหาร'),
    (N'น้ำส้ม', N'DRINK0001', 25, 50,  N'เครื่องดื่ม'),
    (N'สบู่', N'UTILS0001', 35, 0,  N'ของใช้'),
    (N'เสื้อผ้า', N'CLOTHES0001', 299, 5,  N'เสื้อผ้า');
END