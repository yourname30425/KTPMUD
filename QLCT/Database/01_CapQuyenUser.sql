-- =============================================
-- SCRIPT CAP QUYEN CHO WINDOWS USER
-- Chay script nay trong SSMS truoc khi chay ung dung
-- =============================================

USE master
GO

-- Tao login cho Windows user hien tai
-- Thay 'DESKTOP-CPUD0CG\Admin' bang ten user cua ban neu khac
IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = N'DESKTOP-CPUD0CG\Admin')
BEGIN
    CREATE LOGIN [DESKTOP-CPUD0CG\Admin] FROM WINDOWS WITH DEFAULT_DATABASE=[QLCT]
END
GO

-- Cap quyen sysadmin (full quyen)
ALTER SERVER ROLE [sysadmin] ADD MEMBER [DESKTOP-CPUD0CG\Admin]
GO

-- Chuyen sang database QLCT
USE QLCT
GO

-- Tao user trong database QLCT
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = N'DESKTOP-CPUD0CG\Admin')
BEGIN
    CREATE USER [DESKTOP-CPUD0CG\Admin] FOR LOGIN [DESKTOP-CPUD0CG\Admin]
END
GO

-- Cap quyen db_owner cho user
ALTER ROLE [db_owner] ADD MEMBER [DESKTOP-CPUD0CG\Admin]
GO

PRINT N'Da cap quyen thanh cong cho DESKTOP-CPUD0CG\Admin!'
GO
