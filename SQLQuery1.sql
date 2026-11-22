
USE CampusFindIdentityDb;
GO

CREATE TABLE Categories
(
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE LostItems
(
    LostItemId INT IDENTITY(1,1) PRIMARY KEY,
    UserId NVARCHAR(450) NOT NULL,
    CategoryId INT NOT NULL,
    ItemName NVARCHAR(150) NOT NULL,
    Description NVARCHAR(1000) NOT NULL,
    Location NVARCHAR(200) NOT NULL,
    LostDate DATE NOT NULL,
    ImagePath NVARCHAR(500) NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT 'Active',
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_LostItems_AspNetUsers
        FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id),

    CONSTRAINT FK_LostItems_Categories
        FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);

CREATE TABLE FoundItems
(
    FoundItemId INT IDENTITY(1,1) PRIMARY KEY,
    UserId NVARCHAR(450) NOT NULL,
    CategoryId INT NOT NULL,
    ItemName NVARCHAR(150) NOT NULL,
    Description NVARCHAR(1000) NOT NULL,
    Location NVARCHAR(200) NOT NULL,
    FoundDate DATE NOT NULL,
    ImagePath NVARCHAR(500) NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT 'Available',
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_FoundItems_AspNetUsers
        FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id),

    CONSTRAINT FK_FoundItems_Categories
        FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);

CREATE TABLE Claims
(
    ClaimId INT IDENTITY(1,1) PRIMARY KEY,
    FoundItemId INT NOT NULL,
    UserId NVARCHAR(450) NOT NULL,
    Message NVARCHAR(1000) NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT 'Pending',
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Claims_FoundItems
        FOREIGN KEY (FoundItemId) REFERENCES FoundItems(FoundItemId),

    CONSTRAINT FK_Claims_AspNetUsers
        FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id)
);

INSERT INTO Categories (CategoryName)
VALUES
('Electronics'),
('Books and Notes'),
('Wallets and Cards'),
('Keys'),
('Bags'),
('Clothing'),
('Accessories'),
('Other');
GO
