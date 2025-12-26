-- ==============================================
-- FLOWER SHOP DATABASE - CLEAN INSTALL
-- ==============================================

USE master;
GO

-- Eski veritabanýný temizle
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'FlowerShop')
BEGIN
    ALTER DATABASE FlowerShop SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE FlowerShop;
END
GO

-- Yeni veritabaný oluþtur
CREATE DATABASE FlowerShop;
GO

USE FlowerShop;
GO

-- ==============================================
-- TABLOLAR
-- ==============================================

-- Categories
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL
);

-- Flowers
CREATE TABLE Flowers (
    FlowerID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    CategoryID INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL,
    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);

-- Customers
CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NULL,
    Phone NVARCHAR(20) NULL,
    Address NVARCHAR(200) NULL
);

-- Orders
CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NOT NULL,
    FlowerID INT NOT NULL,
    Quantity INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    DiscountPercent INT DEFAULT 0,
    TotalPrice AS (Quantity * Price * (1 - DiscountPercent / 100.0)) PERSISTED,
    OrderDate DATETIME DEFAULT GETDATE(),
    DeliveryDate DATETIME NULL,
    Status NVARCHAR(30) DEFAULT 'Preparing',
    PaymentType NVARCHAR(20) NULL,
    NoteText NVARCHAR(300) NULL,
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
    FOREIGN KEY (FlowerID) REFERENCES Flowers(FlowerID)
);
GO

-- ==============================================
-- BAÞLANGIÇ VERÝLERÝ
-- ==============================================

-- Kategoriler
INSERT INTO Categories (CategoryName) VALUES
(N'Güller'),
(N'Orkideler'),
(N'Laleler'),
(N'Özel Buketler'),
(N'Papatyalar');

-- Çiçekler
INSERT INTO Flowers (Name, CategoryID, Price, Stock) VALUES
(N'Kýrmýzý Gül', 1, 25.00, 50),
(N'Beyaz Gül', 1, 28.00, 40),
(N'Sarý Gül', 1, 22.00, 35),
(N'Mavi Orkide', 2, 85.00, 15),
(N'Mor Orkide', 2, 90.00, 12),
(N'Kýrmýzý Lale', 3, 18.00, 60),
(N'Sarý Lale', 3, 16.00, 55),
(N'Pembe Lale', 3, 17.00, 45),
(N'Romantik Buket', 4, 120.00, 20),
(N'Doðum Günü Buketi', 4, 95.00, 25),
(N'Beyaz Papatya', 5, 12.00, 80),
(N'Renkli Papatya', 5, 15.00, 70);

-- Müþteriler
INSERT INTO Customers (FullName, Email, Phone, Address) VALUES
(N'Ahmet Yýlmaz', N'ahmet@email.com', N'0532-111-2233', N'Ýstanbul, Kadýköy'),
(N'Ayþe Demir', N'ayse@email.com', N'0533-222-3344', N'Ankara, Çankaya'),
(N'Mehmet Kaya', N'mehmet@email.com', N'0534-333-4455', N'Ýzmir, Karþýyaka'),
(N'Fatma Þahin', N'fatma@email.com', N'0535-444-5566', N'Bursa, Nilüfer'),
(N'Ali Çelik', N'ali@email.com', N'0536-555-6677', N'Antalya, Muratpaþa');
GO

PRINT '================================================';
PRINT 'FlowerShop Veritabaný Baþarýyla Oluþturuldu!';
PRINT 'Kategoriler: 5 adet';
PRINT 'Çiçekler: 12 adet';
PRINT 'Müþteriler: 5 adet';
PRINT '================================================';
GO