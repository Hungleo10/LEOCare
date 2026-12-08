-- Run first on the local SQL Server instance, outside any transaction.
USE [master];
SET NOCOUNT ON;

IF @@TRANCOUNT <> 0 OR (@@OPTIONS & 2) = 2
    THROW 51000, N'Run with autocommit and no open transaction.', 1;
IF DB_ID(N'QLPhongKham_Demo') IS NOT NULL
    THROW 51001, N'QLPhongKham_Demo already exists. No changes made.', 1;

BEGIN TRY
    EXEC sys.sp_executesql N'CREATE DATABASE [QLPhongKham_Demo];';

    EXEC sys.sp_executesql N'
        USE [QLPhongKham_Demo];
        EXEC sys.sp_addextendedproperty
            @name = N''LEOCareDemoInstallStage'', @value = N''Created'';';
END TRY
BEGIN CATCH
    THROW;
END CATCH;
