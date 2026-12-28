USE HotelDB;
GO
SET XACT_ABORT ON;

IF DB_NAME() <> N'HotelDB' THROW 50003, N'Выберите HotelDB', 1;
IF OBJECT_ID(N'dbo.Accounts', N'U') IS NULL
    THROW 50006, N'Сначала создайте таблицу Accounts скриптом Accounts.sql.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    IF COL_LENGTH(N'dbo.Accounts', N'Role') IS NULL
    BEGIN
        ALTER TABLE dbo.Accounts ADD [Role] nvarchar(5) COLLATE Latin1_General_100_BIN2 NOT NULL
            CONSTRAINT DF_Accounts_Role DEFAULT (N'user')
            CONSTRAINT CK_Accounts_Role CHECK ([Role] IN (N'admin', N'user') AND DATALENGTH([Role]) = DATALENGTH(RTRIM([Role])));
        EXEC sys.sp_executesql N'UPDATE dbo.Accounts SET [Role] = N''admin'' WHERE Login = N''admin'';';
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
