-- ============================================================
-- 01_create_database.sql
-- Развернуть на своём instance SQL Server (пункт 2 билета):
--   sqlcmd -S .\SQLEXPRESS -i sql\01_create_database.sql
-- Если instance другой: sqlcmd -S ИМЯ_ПК\ИМЯ_ИНСТАНСА -i ...
-- Проверка:  sqlcmd -S .\SQLEXPRESS -d ExamDb -Q "SELECT COUNT(*) FROM Products"
-- ============================================================

CREATE DATABASE ExamDb;
GO
USE ExamDb;
GO

-- Страница входа (пункт 3): логин + пароль + кнопка «Войти»
CREATE TABLE dbo.Users
(
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Login    NVARCHAR(50)  NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL   -- на экзамене храним открыто; в жизни — хеш
);
GO

INSERT INTO dbo.Users (Login, Password) VALUES
    (N'admin', N'admin888'),
    (N'user',  N'123');
GO

-- Страница вывода (пункты 4, 7, 8). Демо-предметная область «Товары» —
-- под свой документ меняешь ТОЛЬКО имена полей (см. 4 места в README).
CREATE TABLE dbo.Products
(
    Id             INT IDENTITY(1,1) PRIMARY KEY,
    Name           NVARCHAR(200) NOT NULL,
    Category       NVARCHAR(100) NOT NULL,
    Price          DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    DiscountPercent DECIMAL(5,2) NOT NULL DEFAULT 0
                    CHECK (DiscountPercent >= 0 AND DiscountPercent <= 100),
    Photo          VARBINARY(MAX) NULL,          -- NULL = «фото в БД нет» (пункт 5)
    CreatedAt      DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Ускоряет поиск (пункт 7) — спросят «зачем индекс», ответ: WHERE Name LIKE ...
CREATE INDEX IX_Products_Name ON dbo.Products (Name);
GO

INSERT INTO dbo.Products (Name, Category, Price, DiscountPercent, Photo) VALUES
    (N'Кофе в зёрнах 1 кг',  N'Продукты',    1299.00, 0,    NULL),            -- заглушка фото (пункт 5)
    (N'Мышь беспроводная',   N'Электроника',  799.00, 15.00, NULL),            -- скидка красным (пункт 8)
    (N'Куртка зимняя',       N'Одежда',      8990.00, 30.00, NULL),
    (N'Хлеб Бородинский',    N'Продукты',     64.50,  0,    NULL),
    (N'Наушники',            N'Электроника', 2499.00, 5.00,  NULL);
GO