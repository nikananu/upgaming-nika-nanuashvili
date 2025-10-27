
-- Drop tables if they exist (for re-runs)
DROP TABLE IF EXISTS Books;
DROP TABLE IF EXISTS Authors;

-- 1. CREATE 
CREATE TABLE Authors (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL
);

CREATE TABLE Books (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(200) NOT NULL,
    AuthorID INT NOT NULL,
    PublicationYear INT NOT NULL,
    CONSTRAINT FK_Books_Authors FOREIGN KEY (AuthorID)
        REFERENCES Authors(ID)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);

-- 2. INSERT 
INSERT INTO Authors (Name)
VALUES
('Robert C. Martin'),
('Jeffrey Richter');

INSERT INTO Books (Title, AuthorID, PublicationYear)
VALUES
('Clean Code', 1, 2008),
('CLR via C#', 2, 2012),
('The Clean Coder', 1, 2011),
('Clean Architecture', 1, 2017);

-- 3. UPDATE
UPDATE Books
SET PublicationYear = 2013
WHERE ID = 2;


DELETE FROM Books
WHERE ID = 3;

-- 5. SELECT
SELECT
    b.Title AS BookTitle,
    a.Name AS AuthorName,
    b.PublicationYear
FROM Books b
INNER JOIN Authors a ON b.AuthorID = a.ID
WHERE b.PublicationYear > 2010;
