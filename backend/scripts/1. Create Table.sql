CREATE TABLE dbo.Customers
(
    Id INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Customers PRIMARY KEY,

    FirstName NVARCHAR(50) NOT NULL,

    LastName NVARCHAR(50) NOT NULL,

    Email NVARCHAR(255) NOT NULL,

    CreatedDate DATETIME2 NOT NULL
        CONSTRAINT DF_Customers_CreatedDate
        DEFAULT (SYSUTCDATETIME()),

    ModifiedDate DATETIME2 NULL,

    IsActive BIT NOT NULL
        CONSTRAINT DF_Customers_IsActive
        DEFAULT (1)
);

CREATE UNIQUE INDEX IX_Customers_Email
ON dbo.Customers (Email);