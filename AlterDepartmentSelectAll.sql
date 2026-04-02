ALTER PROCEDURE PR_MOM_Department_SelectAll
    @SearchText VARCHAR(255) = NULL
AS 
BEGIN 
    SELECT DepartmentID, DepartmentName, DepartmentCode, Description, Created, Modified 
    FROM MOM_Department 
    WHERE (@SearchText IS NULL OR DepartmentName LIKE '%' + @SearchText + '%')
    ORDER BY DepartmentName; 
END;
