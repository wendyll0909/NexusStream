-- NEXUS STREAM ISCMS DATABASE
-- Run this in SQL Server Management Studio or SQLCMD

-- Create Database
CREATE DATABASE NexusStreamDB;
GO

USE NexusStreamDB;
GO

-- 1. USERS TABLE
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(50) NOT NULL,
    Role NVARCHAR(25) NOT NULL CHECK (Role IN ('Admin', 'ProcurementOfficer', 'InventoryManager', 'LogisticsCoordinator')),
    UserName NVARCHAR(25) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- 2. SUPPLIERS TABLE
CREATE TABLE Suppliers (
    SupplierID INT IDENTITY(1,1) PRIMARY KEY,
    CompanyName NVARCHAR(50) NOT NULL,
    ContactPerson NVARCHAR(50) NOT NULL,
    ContactEmail NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Rating DECIMAL(3,2) DEFAULT 0.00 CHECK (Rating >= 0 AND Rating <= 5),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- 3. INVENTORY TABLE
CREATE TABLE Inventory (
    ItemID INT IDENTITY(1,1) PRIMARY KEY,
    SKU NVARCHAR(20) UNIQUE NOT NULL,
    ItemName NVARCHAR(50) NOT NULL,
    StockLevel INT DEFAULT 0,
    ReorderPoint INT DEFAULT 10,
    UnitPrice DECIMAL(18,2) NOT NULL,
    WarehouseLocation NVARCHAR(50),
    LastUpdated DATETIME DEFAULT GETDATE()
);

-- 4. BIDS TABLE
CREATE TABLE Bids (
    BidID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    SupplierID INT NOT NULL,
    ItemID INT NOT NULL,
    BidAmount DECIMAL(18,2) NOT NULL,
    Quantity INT NOT NULL,
    Status NVARCHAR(15) DEFAULT 'Pending' CHECK (Status IN ('Pending', 'Accepted', 'Rejected')),
    SubmittedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    FOREIGN KEY (SupplierID) REFERENCES Suppliers(SupplierID),
    FOREIGN KEY (ItemID) REFERENCES Inventory(ItemID)
);

-- 5. SHIPMENTS TABLE
CREATE TABLE Shipments (
    ShipmentID INT IDENTITY(1,1) PRIMARY KEY,
    TrackingNumber NVARCHAR(30) UNIQUE NOT NULL,
    Status NVARCHAR(20) DEFAULT 'Processing' CHECK (Status IN ('Processing', 'In Transit', 'Delivered', 'Cancelled')),
    DeliveryDate DATETIME,
    BidID INT NOT NULL,
    ShippedDate DATETIME,
    DeliveredDate DATETIME,
    FOREIGN KEY (BidID) REFERENCES Bids(BidID)
);

-- 6. AUDIT LOGS TABLE (for Security)
CREATE TABLE AuditLogs (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT,
    Action NVARCHAR(100) NOT NULL,
    Entity NVARCHAR(50),
    EntityID INT,
    Details NVARCHAR(MAX),
    IPAddress NVARCHAR(45),
    Timestamp DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

-- Insert Default Admin User (Password: Admin123!)
INSERT INTO Users (FullName, Role, UserName, PasswordHash, Email, IsActive)
VALUES ('System Administrator', 'Admin', 'admin', 
        '$2a$11$K8X9Y7Z6W5V4U3T2S1Q0wE9R8T7Y6U5I4O3P2Q1W.E5R7T8Y9U0I', 
        'admin@nexusstream.com', 1);

-- Insert Sample Inventory Items
INSERT INTO Inventory (SKU, ItemName, StockLevel, ReorderPoint, UnitPrice, WarehouseLocation)
VALUES 
('SKU-001', 'Industrial Motor Type A', 150, 20, 299.99, 'Warehouse North'),
('SKU-002', 'Hydraulic Pump V2', 75, 15, 450.00, 'Warehouse South'),
('SKU-003', 'Control Panel PCB', 200, 30, 89.99, 'Warehouse East'),
('SKU-004', 'Steel Brackets (Box)', 500, 50, 25.50, 'Warehouse North'),
('SKU-005', 'Rubber Seals Kit', 120, 25, 15.75, 'Warehouse West');

-- Insert Sample Suppliers
INSERT INTO Suppliers (CompanyName, ContactPerson, ContactEmail, Phone, Rating)
VALUES 
('TechSupply Co.', 'John Reyes', 'john@techsupply.com', '09123456789', 4.5),
('Global Parts Inc.', 'Maria Santos', 'maria@globalparts.com', '09876543210', 4.8),
('Industrial Solutions', 'Robert Gomez', 'robert@industrialsol.com', '09234567890', 4.2);