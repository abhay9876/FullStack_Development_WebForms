CREATE DATABASE Bookstore;
GO

USE Bookstore;
GO

CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100),
    Email NVARCHAR(100),
    Age INT,
    Password NVARCHAR(100)
);

CREATE TABLE Admins (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100),
    Email NVARCHAR(100),
    Password NVARCHAR(100)
);

CREATE TABLE Books (
    Id INT PRIMARY KEY IDENTITY(1,1),
    BookName NVARCHAR(200),
    Author NVARCHAR(100),
    Price INT,
    Genre NVARCHAR(100)
);

CREATE TABLE Cart (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT,
    BookName NVARCHAR(200),
    Price INT,
    Quantity INT
);

CREATE TABLE Wishlist (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT,
    BookName NVARCHAR(200),
    Price INT
);

CREATE TABLE Orders (
    OrderId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT,
    TotalAmount INT,
    OrderDate DATETIME,
    Status NVARCHAR(50)
);

CREATE TABLE OrderItems (
    Id INT PRIMARY KEY IDENTITY(1,1),
    OrderId INT,
    BookName NVARCHAR(200),
    Price INT,
    Quantity INT,
    TotalPrice INT
);

INSERT INTO Books (BookName, Author, Price, Genre) VALUES
('The Alchemist', 'Paulo Coelho', 299, 'Fiction'),
('Atomic Habits', 'James Clear', 499, 'Self-Help'),
('Rich Dad Poor Dad', 'Robert Kiyosaki', 350, 'Finance'),
('Harry Potter and the Sorcerers Stone', 'J.K. Rowling', 399, 'Fantasy'),
('The Monk Who Sold His Ferrari', 'Robin Sharma', 275, 'Self-Help');
