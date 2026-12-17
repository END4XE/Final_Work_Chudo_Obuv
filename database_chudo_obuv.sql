IF DB_ID(N'ChudoObuvDB') IS NULL
BEGIN
    CREATE DATABASE ChudoObuvDB;
END;
GO
USE ChudoObuvDB;
GO

CREATE TABLE Roles (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    LastName NVARCHAR(100) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    MiddleName NVARCHAR(100) NOT NULL,
    Login NVARCHAR(100) NOT NULL UNIQUE,
    RoleId INT NOT NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);

CREATE TABLE Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Subcategories (
    SubcategoryId INT IDENTITY(1,1) PRIMARY KEY,
    SubcategoryName NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Manufacturers (
    ManufacturerId INT IDENTITY(1,1) PRIMARY KEY,
    ManufacturerName NVARCHAR(150) NOT NULL UNIQUE
);

CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryId INT NOT NULL,
    SubcategoryId INT NOT NULL,
    ManufacturerId INT NOT NULL,
    ProductName NVARCHAR(250) NOT NULL,
    ImageFile NVARCHAR(255) NULL,
    Description NVARCHAR(MAX) NULL,
    Composition NVARCHAR(MAX) NULL,
    Price DECIMAL(10, 2) NOT NULL CHECK (Price >= 0),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId),
    CONSTRAINT FK_Products_Subcategories FOREIGN KEY (SubcategoryId) REFERENCES Subcategories(SubcategoryId),
    CONSTRAINT FK_Products_Manufacturers FOREIGN KEY (ManufacturerId) REFERENCES Manufacturers(ManufacturerId)
);

CREATE TABLE Sizes (
    SizeId INT IDENTITY(1,1) PRIMARY KEY,
    SizeValue DECIMAL(4, 1) NOT NULL UNIQUE
);

CREATE TABLE StockItems (
    StockItemId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL,
    SizeId INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity >= 0),
    CONSTRAINT UQ_StockItems_Product_Size UNIQUE (ProductId, SizeId),
    CONSTRAINT FK_StockItems_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId) ON DELETE CASCADE,
    CONSTRAINT FK_StockItems_Sizes FOREIGN KEY (SizeId) REFERENCES Sizes(SizeId)
);

CREATE TABLE Orders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    OrderDate DATE NOT NULL,
    UserId INT NOT NULL,
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

CREATE TABLE OrderItems (
    OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    StockItemId INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(10, 2) NOT NULL CHECK (UnitPrice >= 0),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES Orders(OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_StockItems FOREIGN KEY (StockItemId) REFERENCES StockItems(StockItemId)
);
GO

SET IDENTITY_INSERT Roles ON;
INSERT INTO Roles (RoleId, RoleName) VALUES (1, N'Авторизованный пользователь');
INSERT INTO Roles (RoleId, RoleName) VALUES (2, N'Администратор');
INSERT INTO Roles (RoleId, RoleName) VALUES (3, N'Менеджер');
SET IDENTITY_INSERT Roles OFF;

SET IDENTITY_INSERT Users ON;
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (1, N'Иванов', N'Иван', N'Сергеевич', N'isivanov', 2);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (2, N'Петров', N'Пётр', N'Алексеевич', N'papetrov', 3);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (3, N'Сидорова', N'Анна', N'Дмитриевна', N'asidorova', 1);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (4, N'Кузнецова', N'Екатерина', N'Андреевна', N'ekuznetsova', 3);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (5, N'Смирнов', N'Дмитрий', N'Владимирович', N'dsmirnov', 1);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (6, N'Попов', N'Алексей', N'Николаевич', N'apopov', 2);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (7, N'Васильева', N'Ольга', N'Игоревна', N'ovasileva', 1);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (8, N'Соколов', N'Павел', N'Викторович', N'psokolov', 3);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (9, N'Михайлова', N'Татьяна', N'Юрьевна', N'tmikhailova', 1);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (10, N'Новикова', N'Наталья', N'Сергеевна', N'nnovikova', 3);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (11, N'Фёдоров', N'Андрей', N'Максимович', N'afedorov', 2);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (12, N'Морозов', N'Сергей', N'Павлович', N'smorozov', 1);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (13, N'Волкова', N'Юлия', N'Александровна', N'jvolkova', 3);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (14, N'Алексеев', N'Артём', N'Евгеньевич', N'aalekseev', 1);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (15, N'Лебедева', N'Ирина', N'Владимировна', N'ilebedeva', 1);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (16, N'Егоров', N'Никита', N'Денисович', N'negorov', 3);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (17, N'Павлова', N'Елена', N'Петровна', N'epavlova', 1);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (18, N'Козлов', N'Роман', N'Олегович', N'rkozlov', 2);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (19, N'Степанова', N'Виктория', N'Романовна', N'vstepanova', 3);
INSERT INTO Users (UserId, LastName, FirstName, MiddleName, Login, RoleId) VALUES (20, N'Николаев', N'Владимир', N'Иванович', N'vnikolaev', 1);
SET IDENTITY_INSERT Users OFF;

SET IDENTITY_INSERT Categories ON;
INSERT INTO Categories (CategoryId, CategoryName) VALUES (1, N'Детская обувь');
INSERT INTO Categories (CategoryId, CategoryName) VALUES (2, N'Женская обувь');
INSERT INTO Categories (CategoryId, CategoryName) VALUES (3, N'Мужская обувь');
SET IDENTITY_INSERT Categories OFF;

SET IDENTITY_INSERT Subcategories ON;
INSERT INTO Subcategories (SubcategoryId, SubcategoryName) VALUES (1, N'Босоножки');
INSERT INTO Subcategories (SubcategoryId, SubcategoryName) VALUES (2, N'Ботинки');
INSERT INTO Subcategories (SubcategoryId, SubcategoryName) VALUES (3, N'Кроссовки');
INSERT INTO Subcategories (SubcategoryId, SubcategoryName) VALUES (4, N'Сапоги');
INSERT INTO Subcategories (SubcategoryId, SubcategoryName) VALUES (5, N'Туфли');
SET IDENTITY_INSERT Subcategories OFF;

SET IDENTITY_INSERT Manufacturers ON;
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (1, N'Азимут');
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (2, N'Барбари');
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (3, N'Берестов');
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (4, N'Весна');
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (5, N'Здоровый шаг');
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (6, N'Карапуз');
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (7, N'Кожевенные традиции');
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (8, N'Лапушка');
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (9, N'Маленький франт');
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (10, N'Малыш-Спорт');
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (11, N'Модный силуэт');
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (12, N'Северята');
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (13, N'Стиль и комфорт');
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (14, N'Твой комфорт');
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (15, N'Топ-Топ');
INSERT INTO Manufacturers (ManufacturerId, ManufacturerName) VALUES (16, N'Тёплые ножки');
SET IDENTITY_INSERT Manufacturers OFF;

SET IDENTITY_INSERT Products ON;
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (1, 1, 3, 10, N'Кроссовки детские «Звёздочка» экокожа', N'IMG_KS_195217.png', N'Кроссовки детские «Звёздочка» экокожа. Производитель: ООО «Малыш-Спорт», г. Смоленск', N'Верх — экокожа (полиуретан на хлопковой основе), подкладка — хлопок 100%, подошва — ПВХ', 2190.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (2, 1, 3, 15, N'Кроссовки детские «Гонщик» экокожа', N'IMG_KS_195213.png', N'Кроссовки детские «Гонщик» экокожа. Производитель: Фабрика «Топ-Топ», г. Киров', N'Верх — экокожа (микрофибра), подкладка — текстиль сетчатый (полиэстер), подошва — термопластичная резина (ТЭП)', 2490.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (3, 1, 3, 8, N'Кроссовки детские «Радуга» экокожа перфорированная', N'IMG_KS_195222.png', N'Кроссовки детские «Радуга» экокожа перфорированная. Производитель: ИП Смирнова Л.В. (бренд «Лапушка»), г. Вологда', N'Верх — экокожа перфорированная, вставки — нейлон, стелька — ортопедическая с латексной подушкой, подошва — ЭВА', 1990.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (4, 1, 4, 16, N'Сапожки детские «Снежинка» зимние на меху', N'IMG_KB_185501.png', N'Сапожки детские «Снежинка» зимние на меху. Производитель: ООО «Тёплые ножки», г. Новосибирск', N'Верх — экокожа морозостойкая, утеплитель — искусственный мех (акрил 70%, полиэстер 30%), подкладка — флис, подошва — термоэластопласт (ТЭП)', 3490.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (5, 1, 4, 12, N'Сапожки детские «Медвежонок» демисезонные непромокаемые', N'IMG_KB_164816.png', N'Сапожки детские «Медвежонок» демисезонные непромокаемые. Производитель: Компания «Северята», г. Архангельск', N'Верх — плащёвая ткань с водоотталкивающей пропиткой (полиэстер 100%), отделка — экокожа, подкладка — микрофибра, мембрана — AirTex, подошва — резина', 3190.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (6, 1, 4, 4, N'Сапожки детские «Принцесса» кожаные', N'IMG_KB_164811.png', N'Сапожки детские «Принцесса» кожаные. Производитель: Мастерская «Весна», г. Тула', N'Верх — натуральная кожа (КРС), подкладка — шерсть натуральная (70%), байка (30%), стелька — войлочная, подошва — полиуретан', 4290.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (7, 1, 1, 5, N'Сандалии детские «Пчёлка» ортопедические летние', N'IMG_KSd_195207.png', N'Сандалии детские «Пчёлка» ортопедические летние. Производитель: ООО «Здоровый шаг», г. Воронеж', N'Верх — нубук натуральный, подкладка — кожа растительного дубления, стелька — анатомическая с супинатором (латекс + пробка), подошва — каучук', 2790.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (8, 1, 1, 6, N'Сандалии детские «Морячок» текстильные с фиксатором', N'IMG_KSd_185508.png', N'Сандалии детские «Морячок» текстильные с фиксатором. Производитель: ИП Кузнецов А.Д. (бренд «Карапуз»), г. Краснодар', N'Верх — джинсовая ткань (хлопок 100%), окантовка — искусственная кожа, подкладка — хлопок, подошва — ЭВА лёгкая', 1690.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (9, 1, 5, 9, N'Туфли детские «Бантик» лаковые праздничные', N'IMG_KSho_185512.png', N'Туфли детские «Бантик» лаковые праздничные. Производитель: Дом обуви «Маленький франт», г. Москва', N'Верх — искусственная лаковая кожа (ПВХ), носок усиленный — термопластичный полиуретан, подкладка — кожа искусственная дышащая, стелька — анатомическая с амортизацией, подошва — полиуретан', 2390.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (10, 2, 4, 2, N'Сапоги зимние натуральная кожа', N'IMG_WB_170905.png', N'Сапоги женские зимние, нескользящая, устойчивая подошва, натуральный мех. Производитель: Дом обуви «Барбари», г. Новороссийск', N'Верх — натуральная кожа, подкладка — евромех, натуральный мех, текстильный утеплитель, подошва — резина', 25000.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (11, 2, 4, 2, N'Сапоги осенние натуральная кожа', N'IMG_WB_170859.png', N'Сапоги женские демисезонные из высококачественной натуральной кожи. Производитель: Дом обуви «Барбари», г. Новороссийск', N'Верх — натуральная кожа, подкладка — текстильный утеплитель, стелька — текстиль, подошва — ТПР', 15000.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (12, 2, 4, 14, N'Сапоги трубы демисезонные замшевые', N'IMG_WB_170906.png', N'Сапоги женские демисезонные замшевые. Производитель: ОАО «Твой комфорт», г. Ярославль', N'Верх — натуральная замша, утепленные, тракторная подошва, стелька — байка, подошва — резина', 17000.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (13, 2, 1, 13, N'Босоножки «Песчаный берег» коричневые', N'IMG_WSd_174332.png', N'Коричневая кожаная модель с открытым носком, боковой пряжкой и закрытым каблуком. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург', N'Верх — 100% козья кожа, подкладка — 100% кожа; подошва: 100% кожа', 7500.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (14, 2, 1, 7, N'Женские босоножки «Черный кофе» со скульптурным каблуком', N'IMG_WSd_185156.png', N'Открытый носок и ремешок со сборной пряжкой, низкий каблук и резиновая подошва гарантируют комфорт. Производитель: ЗАО «Кожевенные традиции», г. Вятка', N'Верх — кожа собственного производств, подкладка — кожа; подошва: резина', 5600.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (15, 2, 1, 11, N'Босоножки женские «Летний бриз»', N'IMG_WSd_185551.png', N'Босоножки женские кожаные белые, регулируемый ремешок, закрытый каблук и кожаная подошва. Производитель: ООО «Модный силуэт», г. Кострома', N'Верх — натуральная кожа, подкладка — натуральная кожа, подошва — кожа', 7130.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (16, 2, 5, 11, N'Демисезонные туфли натуральная кожа', N'IMG_WSho_174409.png', N'Комфортные лаконичные лодочки, классический дизайна с современными акцентами. Производитель: ООО «Модный силуэт», г. Кострома', N'Верх — натуральная овечья кожа, подкладка и стелька — натуральная овечья кожа, подошва — резина', 12340.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (17, 2, 5, 7, N'Туфли женские натуральная кожа с металлическими вставками', N'IMG_WSho_185202.png', N'Стильные туфли для весеннего и летнего сезона. Производитель: ЗАО «Кожевенные традиции», г. Вятка', N'Верх — натуральная телячьей кожа, металлическая пряжка, подкладка и стелька— натуральная овечья кожа, подошва — резина', 7757.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (18, 2, 5, 13, N'Туфли классические лодочки натуральная кожа', N'IMG_WSho_185545.png', N'Модель из натуральной кожи, классический острый носок и изящная шпилька. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург', N'Верх — натуральная кожа, подкладка и стелька — натуральная кожа, подошва — тунит', 7550.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (19, 2, 3, 15, N'Кроссовки белые с оранжевым и красным', N'IMG_WS_174110.png', N'Многослойный верх из кожи и текстиля. Производитель: Фабрика «Топ-Топ», г. Киров', N'Верх — 70% кожа, 30% текстиль, подкладка — текстиль, подошва — резина', 9450.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (20, 2, 3, 15, N'Кроссовки летние кожаные', N'IMG_WS_185528.png', N'Уверенность на каждом шагу. Материал обеспечивает долговечность и комфорт при носке. Производитель: Фабрика «Топ-Топ», г. Киров', N'Верх — 87% кожа, 11% текстиль, 2% синтетика; подкладка: 100% текстиль; подошва: резина, пластик', 8565.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (21, 2, 3, 13, N'Кроссовки кожаные', N'IMG_WS_185535.png', N'Кроссовки женские из натуральной кожи. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург', N'Верх — натуральная кожа, подкладка — кожа, подошва — полиуретан', 8765.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (22, 2, 3, 13, N'Кроссовки «Стиль и комфорт»', N'IMG_WS_185538.png', N'Кроссовки женские из натуральной кожи и синтетических материалов, сетчатые вставки. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург', N'Верх — 70% кожа, 20% полиамид, 10% полиуретан; подкладка — текстиль, подошва — ТПУ', 7795.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (23, 3, 3, 1, N'Кроссовки для бега «Драйв»', N'IMG_MS_185531.png', N'Сочетание стиля, комфорта и современных технологий. Производитель: Фабрика «Азимут», г. Санкт-Петербург', N'Верх —  сетка, подкладка — текстиль, подошва —  резина', 6550.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (24, 3, 3, 1, N'Кроссовки «Азимут Бег»', N'IMG_MS_185532.png', N'Универсальный выбор для повседневного использования. Производитель: Фабрика «Азимут», г. Санкт-Петербург', N'Верх — 6% кожа, 29% текстиль, 15% полимерные материалы; подкладка — 100% текстиль; подошва — полимерные материалы, резина', 7890.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (25, 3, 3, 15, N'Кроссовки', N'IMG_MS_185533.png', N'Кроссовки для мужчин, идеальное сочетание стиля и комфорта. Производитель: Фабрика «Топ-Топ», г. Киров', N'Верх — 56% кожа, 29% текстиль, 15% полимерные материалы; подкладка — 100% текстиль; подошва — полимерные материалы, резина', 9567.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (26, 3, 5, 2, N'Черные туфли в классическом стиле — база для деловых образов', N'IMG_MSho_190514.png', N'Модель выполнена из натуральной кожи, на резиновой подошве. Производитель: Дом обуви «Барбари», г. Новороссийск', N'Верх — натуральная кожа, подкладка — текстиль, стелька — натуральная кожа, подошва — резина', 24569.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (27, 3, 5, 3, N'Туфли мужские светлые классика демисезонные', N'IMG_MSho_190518.png', N'Туфли на низком каблуке кожаные', N'Верх — натуральная кожа, подкладка — текстиль, стелька — натуральная кожа, подошва — ТЭП', 10155.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (28, 3, 5, 3, N'Туфли из натуральной кожи', N'IMG_MSho_191612.png', N'Модель выполнена из натуральной кожи, на резиновой подошве, поддеживает классический и деловой стиль образов. Производитель: Дом обуви «Берестов», г. Москва', N'Верх — натуральная кожа, подкладка — натуральная кожа, стелька — натуральная кожа, подошва — резина', 25625.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (29, 3, 2, 2, N'Ботинки мужские демисезонные', N'IMG_MB_174349.png', N'Ботинки из натуральной кожи темно-коричневого и черного цвета на шнурках. Производитель: Дом обуви «Берестов», г. Москва', N'Верх — натуральная кожа, подкладка — текстиль, подошва — искусственный материал', 21500.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (30, 3, 2, 7, N'Ботинки черные из натуральной кожи', N'IMG_MB_191200.png', N'Ботинки представляют баланс традиций и современности. Выполнены из натуральной кожи насыщенного черного цвета. Производитель: ЗАО «Кожевенные традиции», г. Вятка', N'Верх — натуральная кожа, подкладка — ворсин, стелька — ворсин, подошва — тунит', 14567.00);
INSERT INTO Products (ProductId, CategoryId, SubcategoryId, ManufacturerId, ProductName, ImageFile, Description, Composition, Price) VALUES (31, 3, 2, 2, N'Ботинки зимние классические', N'IMG_MB_191205.png', N'Выбор на каждый день — натуральная кожа, натуральный мех. Производитель: Дом обуви «Барбари», г. Новороссийск', N'Верх — натуральная кожа, подкладка — натуральный мех, стелька — натуральный мех, подошва — ТЭП', 15670.00);
SET IDENTITY_INSERT Products OFF;

SET IDENTITY_INSERT Sizes ON;
INSERT INTO Sizes (SizeId, SizeValue) VALUES (1, 18.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (2, 19.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (3, 20.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (4, 21.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (5, 22.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (6, 23.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (7, 24.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (8, 25.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (9, 26.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (10, 27.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (11, 28.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (12, 29.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (13, 30.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (14, 31.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (15, 32.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (16, 33.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (17, 34.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (18, 35.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (19, 36.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (20, 36.5);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (21, 37.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (22, 37.5);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (23, 38.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (24, 38.5);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (25, 39.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (26, 39.5);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (27, 40.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (28, 40.5);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (29, 41.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (30, 41.5);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (31, 42.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (32, 42.5);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (33, 43.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (34, 44.0);
INSERT INTO Sizes (SizeId, SizeValue) VALUES (35, 45.0);
SET IDENTITY_INSERT Sizes OFF;

SET IDENTITY_INSERT StockItems ON;
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (1, 1, 3, 20);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (2, 1, 4, 20);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (3, 1, 5, 20);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (4, 1, 6, 20);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (5, 1, 7, 20);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (6, 1, 8, 20);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (7, 2, 16, 2);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (8, 2, 17, 2);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (9, 3, 2, 30);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (10, 3, 3, 30);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (11, 4, 2, 15);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (12, 4, 3, 15);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (13, 5, 4, 5);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (14, 5, 5, 5);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (15, 5, 6, 5);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (16, 6, 1, 4);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (17, 6, 2, 4);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (18, 6, 3, 4);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (19, 7, 4, 4);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (20, 7, 5, 4);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (21, 7, 6, 4);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (22, 7, 7, 4);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (23, 8, 10, 7);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (24, 8, 11, 7);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (25, 8, 12, 7);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (26, 8, 13, 7);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (27, 9, 1, 7);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (28, 9, 2, 7);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (29, 9, 3, 7);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (30, 10, 19, 12);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (31, 10, 21, 12);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (32, 11, 25, 2);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (33, 11, 27, 2);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (34, 12, 21, 5);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (35, 12, 25, 5);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (36, 12, 27, 5);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (37, 13, 19, 10);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (38, 13, 21, 10);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (39, 13, 23, 10);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (40, 13, 25, 10);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (41, 13, 27, 10);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (42, 14, 18, 3);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (43, 15, 21, 23);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (44, 15, 25, 23);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (45, 15, 27, 23);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (46, 16, 19, 25);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (47, 16, 21, 25);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (48, 16, 23, 25);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (49, 17, 19, 4);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (50, 17, 23, 4);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (51, 17, 25, 4);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (52, 17, 27, 4);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (53, 18, 18, 9);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (54, 18, 23, 9);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (55, 19, 18, 2);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (56, 19, 19, 2);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (57, 20, 21, 5);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (58, 20, 22, 5);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (59, 20, 23, 5);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (60, 20, 24, 5);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (61, 21, 18, 16);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (62, 21, 19, 16);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (63, 21, 23, 16);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (64, 21, 25, 16);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (65, 22, 18, 3);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (66, 22, 23, 3);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (67, 23, 30, 18);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (68, 23, 31, 18);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (69, 23, 32, 18);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (70, 23, 33, 18);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (71, 24, 23, 50);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (72, 24, 24, 50);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (73, 24, 25, 50);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (74, 24, 26, 50);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (75, 24, 27, 50);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (76, 24, 29, 50);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (77, 25, 29, 3);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (78, 25, 31, 3);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (79, 25, 34, 3);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (80, 26, 27, 23);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (81, 26, 29, 23);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (82, 26, 33, 23);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (83, 27, 31, 15);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (84, 27, 33, 15);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (85, 27, 34, 15);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (86, 28, 34, 3);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (87, 29, 29, 1);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (88, 29, 31, 1);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (89, 30, 31, 20);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (90, 30, 33, 20);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (91, 31, 29, 30);
INSERT INTO StockItems (StockItemId, ProductId, SizeId, Quantity) VALUES (92, 31, 31, 30);
SET IDENTITY_INSERT StockItems OFF;

SET IDENTITY_INSERT Orders ON;
INSERT INTO Orders (OrderId, OrderDate, UserId) VALUES (1, '2026-04-02', 3);
INSERT INTO Orders (OrderId, OrderDate, UserId) VALUES (2, '2026-04-05', 17);
INSERT INTO Orders (OrderId, OrderDate, UserId) VALUES (3, '2026-04-08', 7);
INSERT INTO Orders (OrderId, OrderDate, UserId) VALUES (4, '2026-04-12', 15);
INSERT INTO Orders (OrderId, OrderDate, UserId) VALUES (5, '2026-04-18', 12);
INSERT INTO Orders (OrderId, OrderDate, UserId) VALUES (6, '2026-04-22', 9);
INSERT INTO Orders (OrderId, OrderDate, UserId) VALUES (7, '2026-04-25', 14);
INSERT INTO Orders (OrderId, OrderDate, UserId) VALUES (8, '2026-04-28', 20);
INSERT INTO Orders (OrderId, OrderDate, UserId) VALUES (9, '2026-05-05', 5);
INSERT INTO Orders (OrderId, OrderDate, UserId) VALUES (10, '2026-05-08', 17);
SET IDENTITY_INSERT Orders OFF;

SET IDENTITY_INSERT OrderItems ON;
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (1, 1, 1, 1, 2190.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (2, 1, 20, 1, 2790.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (3, 2, 30, 1, 25000.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (4, 2, 39, 1, 7500.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (5, 3, 34, 1, 17000.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (6, 3, 57, 1, 8565.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (7, 3, 65, 1, 7795.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (8, 4, 50, 1, 7757.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (9, 4, 48, 1, 12340.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (10, 4, 44, 1, 7130.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (11, 4, 62, 1, 8765.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (12, 4, 32, 1, 15000.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (13, 5, 77, 1, 9567.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (14, 5, 87, 1, 21500.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (15, 5, 73, 1, 7890.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (16, 6, 80, 1, 24569.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (17, 6, 89, 1, 14567.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (18, 6, 91, 1, 15670.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (19, 7, 16, 1, 4290.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (20, 7, 2, 2, 2190.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (21, 7, 24, 1, 1690.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (22, 8, 86, 1, 25625.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (23, 8, 75, 3, 7890.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (24, 8, 70, 2, 6550.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (25, 9, 7, 1, 2490.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (26, 9, 14, 2, 3190.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (27, 10, 53, 1, 7550.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (28, 10, 43, 1, 7130.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (29, 10, 46, 1, 12340.00);
INSERT INTO OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice) VALUES (30, 10, 61, 2, 8765.00);
SET IDENTITY_INSERT OrderItems OFF;
GO