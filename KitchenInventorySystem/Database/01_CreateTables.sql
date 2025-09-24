
USE [KitchenInventorySystem]
GO

CREATE TABLE [dbo].[Auth] (
    [Id] int IDENTITY(1,1) PRIMARY KEY,
    [FirstName] nvarchar(100) NOT NULL,
    [LastName] nvarchar(100) NOT NULL,
    [Username] nvarchar(50) UNIQUE NOT NULL,
    [Password] nvarchar(255) NOT NULL,
    [AccountType] nvarchar(50) NOT NULL
);

CREATE TABLE [dbo].[Register] (
    [AdmissionNumber] nvarchar(20) PRIMARY KEY,
    [Surname] nvarchar(100) NOT NULL,
    [FirstName] nvarchar(100) NOT NULL,
    [LastName] nvarchar(100) NOT NULL,
    [Gender] nvarchar(10) NOT NULL,
    [DateOfBirth] date NOT NULL,
    [ClassAdmitted] nvarchar(20) NOT NULL,
    [TermAdmitted] nvarchar(10) NOT NULL,
    [YearAdmitted] nvarchar(10) NOT NULL,
    [CurrentClass] nvarchar(20) NOT NULL,
    [CurrentTerm] nvarchar(10) NOT NULL,
    [CurrentYear] nvarchar(10) NOT NULL,
    [ContactNumber1] nvarchar(20) NOT NULL,
    [ContactNumber2] nvarchar(20) NOT NULL,
    [Photo] varbinary(max) NULL,
    [SpecialDiet] bit DEFAULT 0,
    [CreatedDate] datetime2 DEFAULT GETDATE(),
    [ModifiedDate] datetime2 DEFAULT GETDATE()
);

CREATE TABLE [dbo].[Balance] (
    [Id] int IDENTITY(1,1) PRIMARY KEY,
    [AdmissionNumber] nvarchar(20) NOT NULL,
    [Balance] decimal(18,2) NOT NULL DEFAULT 0,
    [LastUpdated] datetime2 DEFAULT GETDATE(),
    FOREIGN KEY ([AdmissionNumber]) REFERENCES [dbo].[Register]([AdmissionNumber]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[Payment] (
    [Id] int IDENTITY(1,1) PRIMARY KEY,
    [AdmissionNumber] nvarchar(20) NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [PaymentDate] datetime2 NOT NULL,
    [PaymentCategory] nvarchar(100) NOT NULL,
    [PaymentMethod] nvarchar(50) NULL,
    [Description] nvarchar(500) NULL,
    [CreatedDate] datetime2 DEFAULT GETDATE(),
    FOREIGN KEY ([AdmissionNumber]) REFERENCES [dbo].[Register]([AdmissionNumber]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[ProductCategory] (
    [Id] int IDENTITY(1,1) PRIMARY KEY,
    [CategoryName] nvarchar(100) UNIQUE NOT NULL,
    [Description] nvarchar(500) NULL,
    [CreatedDate] datetime2 DEFAULT GETDATE()
);

CREATE TABLE [dbo].[StockProduct] (
    [Id] int IDENTITY(1,1) PRIMARY KEY,
    [ProductName] nvarchar(200) NOT NULL,
    [CategoryId] int NOT NULL,
    [Description] nvarchar(500) NULL,
    [CreatedDate] datetime2 DEFAULT GETDATE(),
    FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[ProductCategory]([Id]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[Stock] (
    [Id] int IDENTITY(1,1) PRIMARY KEY,
    [ProductId] int NOT NULL,
    [DateOfDelivery] datetime2 NOT NULL,
    [QuantityDelivered] decimal(18,2) NOT NULL,
    [PricePerUnit] decimal(18,2) NOT NULL,
    [TotalCost] decimal(18,2) NOT NULL,
    [Supplier] nvarchar(200) NULL,
    [CreatedDate] datetime2 DEFAULT GETDATE(),
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[StockProduct]([Id]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[Payable] (
    [Id] int IDENTITY(1,1) PRIMARY KEY,
    [Category] nvarchar(100) UNIQUE NOT NULL,
    [AmountPayable] decimal(18,2) NOT NULL,
    [Description] nvarchar(500) NULL,
    [CreatedDate] datetime2 DEFAULT GETDATE(),
    [ModifiedDate] datetime2 DEFAULT GETDATE()
);

CREATE TABLE [dbo].[TermDates] (
    [Id] int IDENTITY(1,1) PRIMARY KEY,
    [TermName] nvarchar(50) NOT NULL,
    [Year] nvarchar(10) NOT NULL,
    [StartDate] date NOT NULL,
    [EndDate] date NOT NULL,
    [IsActive] bit DEFAULT 0,
    [CreatedDate] datetime2 DEFAULT GETDATE()
);

CREATE TABLE [dbo].[Deduction] (
    [Id] int IDENTITY(1,1) PRIMARY KEY,
    [AdmissionNumber] nvarchar(20) NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [DeductionDate] datetime2 NOT NULL,
    [Reason] nvarchar(500) NOT NULL,
    [DeductionType] nvarchar(100) NOT NULL,
    [CreatedDate] datetime2 DEFAULT GETDATE(),
    FOREIGN KEY ([AdmissionNumber]) REFERENCES [dbo].[Register]([AdmissionNumber]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[BusExpense] (
    [Id] int IDENTITY(1,1) PRIMARY KEY,
    [ExpenseDate] datetime2 NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [Description] nvarchar(500) NOT NULL,
    [ExpenseType] nvarchar(100) NOT NULL,
    [CreatedDate] datetime2 DEFAULT GETDATE()
);

CREATE TABLE [dbo].[Class] (
    [Id] int IDENTITY(1,1) PRIMARY KEY,
    [ClassName] nvarchar(50) UNIQUE NOT NULL,
    [ClassLevel] nvarchar(20) NOT NULL,
    [Description] nvarchar(500) NULL,
    [IsActive] bit DEFAULT 1,
    [CreatedDate] datetime2 DEFAULT GETDATE()
);

CREATE TABLE [dbo].[PassportFolderPath] (
    [Id] int IDENTITY(1,1) PRIMARY KEY,
    [Path] nvarchar(500) NOT NULL,
    [IsActive] bit DEFAULT 1,
    [CreatedDate] datetime2 DEFAULT GETDATE()
);

CREATE INDEX IX_Register_CurrentClass ON [dbo].[Register]([CurrentClass]);
CREATE INDEX IX_Register_AdmissionNumber ON [dbo].[Register]([AdmissionNumber]);
CREATE INDEX IX_Payment_AdmissionNumber ON [dbo].[Payment]([AdmissionNumber]);
CREATE INDEX IX_Payment_PaymentDate ON [dbo].[Payment]([PaymentDate]);
CREATE INDEX IX_Balance_AdmissionNumber ON [dbo].[Balance]([AdmissionNumber]);
CREATE INDEX IX_Stock_ProductId ON [dbo].[Stock]([ProductId]);
CREATE INDEX IX_Stock_DateOfDelivery ON [dbo].[Stock]([DateOfDelivery]);
CREATE INDEX IX_StockProduct_CategoryId ON [dbo].[StockProduct]([CategoryId]);

INSERT INTO [dbo].[ProductCategory] ([CategoryName], [Description]) VALUES 
('Food Items', 'General food products for kitchen'),
('Beverages', 'Drinks and beverages'),
('Cleaning Supplies', 'Cleaning and maintenance supplies'),
('Kitchen Equipment', 'Kitchen tools and equipment');

INSERT INTO [dbo].[Payable] ([Category], [AmountPayable], [Description]) VALUES 
('Breakfast', 50.00, 'Daily breakfast fee'),
('Lunch', 80.00, 'Daily lunch fee'),
('Dinner', 70.00, 'Daily dinner fee'),
('Snacks', 30.00, 'Daily snacks fee');

INSERT INTO [dbo].[Class] ([ClassName], [ClassLevel], [Description]) VALUES 
('Form 1', 'Secondary', 'First year secondary school'),
('Form 2', 'Secondary', 'Second year secondary school'),
('Form 3', 'Secondary', 'Third year secondary school'),
('Form 4', 'Secondary', 'Fourth year secondary school');

INSERT INTO [dbo].[PassportFolderPath] ([Path], [IsActive]) VALUES 
('C:\KitchenSystem\Passports\', 1);

CREATE VIEW [dbo].[PassportsView] AS
SELECT 
    r.[AdmissionNumber] AS admission_number,
    CONCAT(r.[Surname], ' ', r.[FirstName], ' ', r.[LastName]) AS full_name,
    r.[CurrentClass] AS current_class,
    r.[CurrentTerm] AS current_stream,
    r.[Photo] AS photo,
    CONCAT(p.[Path], r.[AdmissionNumber], '.jpg') AS path
FROM [dbo].[Register] r
CROSS JOIN [dbo].[PassportFolderPath] p
WHERE p.[IsActive] = 1;

GO
