-- Drop existing database if it exists
IF DB_ID('ABCRetailers') IS NOT NULL
BEGIN
    ALTER DATABASE ABCRetailers SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ABCRetailers;
END
GO

-- Create the database
CREATE DATABASE ABCRetailers;
GO

USE ABCRetailers;
GO

-- Create Users table
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    UserName NVARCHAR(50) NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL
);
GO

-- Create Cart table
CREATE TABLE Cart (
    CartId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO

-- Insert sample users
INSERT INTO Users (UserName, PasswordHash, Role)
VALUES
('adminuser', 'Admin@123', 'Admin'),
('customer1', 'Customer@123', 'Customer');
GO

-- Insert a cart for the customer
INSERT INTO Cart (UserId)
SELECT UserId FROM Users WHERE UserName = 'customer1';
GO

-- View all users
SELECT * FROM Users;
GO

-- View all carts with their owner
SELECT c.CartId, u.UserName AS CartOwner
FROM Cart c
JOIN Users u ON c.UserId = u.UserId;
GO
