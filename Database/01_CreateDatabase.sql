USE master;
GO

-- Создание базы данных
CREATE DATABASE Atelier_Demo_DB;
GO

-- Настройка файла данных
ALTER DATABASE Atelier_Demo_DB
MODIFY FILE (
    NAME = N'Atelier_Demo_DB',
    SIZE = 1024MB,
    FILEGROWTH = 128MB
);
GO

-- Настройка файла журнала транзакций
ALTER DATABASE Atelier_Demo_DB
MODIFY FILE (
    NAME = N'Atelier_Demo_DB_log',
    SIZE = 256MB,
    FILEGROWTH = 64MB
);
GO

-- Установка модели восстановления
ALTER DATABASE Atelier_Demo_DB
SET RECOVERY SIMPLE;
GO

USE Atelier_Demo_DB;
GO