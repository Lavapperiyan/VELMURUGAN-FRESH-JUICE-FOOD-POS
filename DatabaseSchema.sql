-- Create Database
CREATE DATABASE LavanPOSDB;
GO

USE LavanPOSDB;
GO

-- Create Users Table
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Cashier'))
);
GO

-- Create Products Table
CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Barcode NVARCHAR(50) UNIQUE,
    Price DECIMAL(18, 2) NOT NULL,
    Quantity INT NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- Create Sales Table
CREATE TABLE Sales (
    SaleId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT FOREIGN KEY REFERENCES Users(UserId),
    TotalAmount DECIMAL(18, 2) NOT NULL,
    Discount DECIMAL(18, 2) DEFAULT 0,
    FinalAmount DECIMAL(18, 2) NOT NULL,
    SaleDate DATETIME DEFAULT GETDATE()
);
GO

-- Create SalesDetails Table
CREATE TABLE SalesDetails (
    SaleDetailId INT IDENTITY(1,1) PRIMARY KEY,
    SaleId INT FOREIGN KEY REFERENCES Sales(SaleId),
    ProductId INT FOREIGN KEY REFERENCES Products(ProductId),
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18, 2) NOT NULL,
    SubTotal DECIMAL(18, 2) NOT NULL
);
GO

-- Insert Default Admin User (Password: admin123)
-- In a real-world application, passwords must be hashed. For this desktop POS, it's stored in plain text for simplicity as per common simple projects, wait I should use plain text for simplicity in this example or comment it.
INSERT INTO Users (Username, Password, Role) VALUES ('admin', 'admin', 'Admin');

GO
