CREATE TABLE MST_User (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    UserName VARCHAR(100) NOT NULL,
    Password VARCHAR(100) NOT NULL
);
GO

INSERT INTO MST_User (UserName, Password) VALUES ('admin', 'admin123');
GO

CREATE PROCEDURE PR_MST_User_SelectForLogin
    @Username VARCHAR(100),
    @Password VARCHAR(100)
AS
BEGIN
    SELECT * FROM MST_User WHERE UserName = @Username AND Password = @Password;
END;
GO
