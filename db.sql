CREATE DATABASE DataBase_of_the_Library;
GO

USE DataBase_of_the_Library;
GO

CREATE TABLE users (
    UserID INT PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    NIC NVARCHAR(20) UNIQUE,
    HomeAddress NVARCHAR(200),
    Gender VARCHAR(20),
    Email NVARCHAR(100)
);

CREATE TABLE Books (
    BookID NVARCHAR(10) PRIMARY KEY,
    ClassificationCode CHAR(1),
    Title NVARCHAR(200) NOT NULL,
    Publisher NVARCHAR(100),
    ISBN NVARCHAR(20),
    Genre NVARCHAR(20),
    ReferenceOnly BIT NOT NULL
);

CREATE TABLE Copies (
    CopyID NVARCHAR(11) PRIMARY KEY,
    BookID NVARCHAR(10) NOT NULL,
    CopyStatus NVARCHAR(20) NOT NULL,
    DueDate DATE,
    BorrowerID INT,
    FOREIGN KEY (BookID) REFERENCES Books(BookID),
    FOREIGN KEY (BorrowerID) REFERENCES users(UserID)
);

CREATE TABLE Loans (
    LoanID INT IDENTITY PRIMARY KEY,
    UserID INT NOT NULL,
    CopyID NVARCHAR(11) NOT NULL,
    LoanDate DATE NOT NULL,
    ReturnDueDate DATE NOT NULL,
    FOREIGN KEY (UserID) REFERENCES users(UserID),
    FOREIGN KEY (CopyID) REFERENCES Copies(CopyID)
);

CREATE TABLE Reservations (
    ReservationID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    BookID NVARCHAR(10) NOT NULL,
    ReservationDate DATE NOT NULL,
    ReservationTime TIME NOT NULL,
    FOREIGN KEY (UserID) REFERENCES users(UserID),
    FOREIGN KEY (BookID) REFERENCES Books(BookID)
);
