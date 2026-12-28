USE HotelDB;
GO
IF DB_NAME() <> N'HotelDB' THROW 50003, N'Выберите HotelDB', 1;
IF N'<SET_PASSWORD>' = N'<SET_' + N'PASSWORD>' THROW 50005, N'Задайте пароль в Accounts.sql перед запуском.', 1;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.Accounts',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Accounts (
        AccountID int IDENTITY PRIMARY KEY,
        EmployeeID int NOT NULL UNIQUE REFERENCES dbo.Employees(EmployeeID),
        Login nvarchar(50) NOT NULL UNIQUE,
        [Password] nvarchar(128) NOT NULL,
        IsActive bit NOT NULL DEFAULT 1,
        [Role] nvarchar(5) COLLATE Latin1_General_100_BIN2 NOT NULL
            CONSTRAINT DF_Accounts_Role DEFAULT (N'user')
            CONSTRAINT CK_Accounts_Role CHECK ([Role] IN (N'admin', N'user') AND DATALENGTH([Role]) = DATALENGTH(RTRIM([Role]))),
        FailedAttempts int NOT NULL DEFAULT 0,
        LockedUntilUtc datetime2(3) NULL
    );
    EXEC(N'INSERT dbo.Accounts(EmployeeID, Login, [Password], [Role]) VALUES (3, N''admin'', N''<SET_PASSWORD>'', N''admin'')');
END
ELSE IF COL_LENGTH('dbo.Accounts','Password') IS NULL
BEGIN
    -- Переход со старой учебной схемы только для базы с одним администратором.
    IF (SELECT COUNT(*) FROM dbo.Accounts WITH (TABLOCKX)) <> 1
       OR NOT EXISTS (SELECT 1 FROM dbo.Accounts WHERE Login = N'admin')
        THROW 50004, N'Сначала задайте пароли для остальных пользователей.', 1;

    EXEC(N'ALTER TABLE dbo.Accounts ADD [Password] nvarchar(128) NULL');
    EXEC(N'UPDATE dbo.Accounts SET [Password] = N''<SET_PASSWORD>'' WHERE Login = N''admin''');
    EXEC(N'ALTER TABLE dbo.Accounts ALTER COLUMN [Password] nvarchar(128) NOT NULL');
    DECLARE @constraintName sysname;
    SELECT @constraintName = name FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID(N'dbo.Accounts')
      AND parent_column_id = COLUMNPROPERTY(OBJECT_ID(N'dbo.Accounts'), 'Iterations', 'ColumnId');
    IF @constraintName IS NOT NULL
    BEGIN
        DECLARE @drop nvarchar(300) = N'ALTER TABLE dbo.Accounts DROP CONSTRAINT ' + QUOTENAME(@constraintName);
        EXEC sp_executesql @drop;
    END;
    EXEC(N'ALTER TABLE dbo.Accounts DROP COLUMN PasswordSalt, PasswordHash, Iterations');
END;
IF COL_LENGTH('dbo.Accounts', 'FailedAttempts') IS NULL
    EXEC(N'ALTER TABLE dbo.Accounts ADD FailedAttempts int NOT NULL DEFAULT 0');
IF COL_LENGTH('dbo.Accounts', 'LockedUntilUtc') IS NULL
    EXEC(N'ALTER TABLE dbo.Accounts ADD LockedUntilUtc datetime2(3) NULL');
COMMIT;
GO

