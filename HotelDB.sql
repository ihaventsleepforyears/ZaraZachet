-- Гостиница. Выполните весь файл в SSMS. Повторный запуск сохраняет данные.
USE master;
GO
IF DB_ID(N'HotelDB') IS NULL
    CREATE DATABASE HotelDB;
GO
USE HotelDB;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() <> N'HotelDB' THROW 50000, N'Не удалось выбрать HotelDB.', 1;
IF EXISTS (SELECT 1 FROM sys.objects WHERE is_ms_shipped = 0 AND type IN ('U','V','P'))
BEGIN
    PRINT N'В базе уже есть объекты. Данные оставлены без изменений.';
    RETURN;
END;

BEGIN TRY
BEGIN TRANSACTION;

CREATE TABLE dbo.RoomTypes (
    RoomTypeID int IDENTITY PRIMARY KEY,
    TypeName nvarchar(50) NOT NULL UNIQUE,
    Capacity int NOT NULL CHECK (Capacity BETWEEN 1 AND 10),
    BaseRate decimal(10,2) NOT NULL CHECK (BaseRate > 0)
);

CREATE TABLE dbo.Rooms (
    RoomID int IDENTITY PRIMARY KEY,
    RoomNumber nvarchar(10) NOT NULL UNIQUE,
    FloorNumber int NOT NULL,
    RoomTypeID int NOT NULL REFERENCES dbo.RoomTypes(RoomTypeID),
    IsInService bit NOT NULL DEFAULT 1
);

CREATE TABLE dbo.Guests (
    GuestID int IDENTITY PRIMARY KEY,
    LastName nvarchar(60) NOT NULL,
    FirstName nvarchar(60) NOT NULL,
    MiddleName nvarchar(60) NULL,
    Phone nvarchar(25) NOT NULL,
    Email nvarchar(120) NULL
);

CREATE TABLE dbo.Employees (
    EmployeeID int IDENTITY PRIMARY KEY,
    FullName nvarchar(150) NOT NULL,
    JobTitle nvarchar(60) NOT NULL,
    HireDate date NOT NULL
);

-- Одна бронь относится к одному номеру. GuestID указывает на заказчика.
-- Цена за ночь фиксируется при бронировании и не зависит от дальнейших изменений тарифа.
CREATE TABLE dbo.Bookings (
    BookingID int IDENTITY PRIMARY KEY,
    GuestID int NOT NULL REFERENCES dbo.Guests(GuestID),
    RoomID int NOT NULL REFERENCES dbo.Rooms(RoomID),
    EmployeeID int NOT NULL REFERENCES dbo.Employees(EmployeeID),
    CheckInDate date NOT NULL,
    CheckOutDate date NOT NULL,
    GuestCount int NOT NULL CHECK (GuestCount > 0),
    NightRate decimal(10,2) NOT NULL CHECK (NightRate > 0),
    Status nvarchar(20) NOT NULL DEFAULT N'Забронировано'
        CHECK (Status IN (N'Забронировано',N'Заселён',N'Завершено',N'Отменено')),
    CONSTRAINT CK_BookingDates CHECK (CheckOutDate > CheckInDate)
);
CREATE INDEX IX_Bookings_RoomDates ON dbo.Bookings(RoomID,CheckInDate,CheckOutDate) INCLUDE(Status);
CREATE INDEX IX_Bookings_Guest ON dbo.Bookings(GuestID);

CREATE TABLE dbo.Services (
    ServiceID int IDENTITY PRIMARY KEY,
    ServiceName nvarchar(80) NOT NULL UNIQUE,
    Price decimal(10,2) NOT NULL CHECK (Price >= 0)
);

CREATE TABLE dbo.BookingServices (
    BookingServiceID int IDENTITY PRIMARY KEY,
    BookingID int NOT NULL REFERENCES dbo.Bookings(BookingID),
    ServiceID int NOT NULL REFERENCES dbo.Services(ServiceID),
    ServiceDate date NOT NULL,
    Quantity int NOT NULL DEFAULT 1 CHECK (Quantity > 0),
    UnitPrice decimal(10,2) NOT NULL CHECK (UnitPrice >= 0)
);
CREATE INDEX IX_BookingServices_Booking ON dbo.BookingServices(BookingID);

CREATE TABLE dbo.Payments (
    PaymentID int IDENTITY PRIMARY KEY,
    BookingID int NOT NULL REFERENCES dbo.Bookings(BookingID),
    PaymentDate date NOT NULL DEFAULT CONVERT(date,GETDATE()),
    Amount decimal(12,2) NOT NULL CHECK (Amount > 0),
    Method nvarchar(20) NOT NULL CHECK (Method IN (N'Карта',N'Наличные',N'Перевод'))
);
CREATE INDEX IX_Payments_Booking ON dbo.Payments(BookingID);

-- В день выезда можно заселить следующего гостя.
EXEC(N'CREATE TRIGGER dbo.TR_Bookings_Check ON dbo.Bookings
AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN dbo.Rooms r ON r.RoomID=i.RoomID
        JOIN dbo.RoomTypes t ON t.RoomTypeID=r.RoomTypeID
        WHERE i.Status IN (N''Забронировано'',N''Заселён'')
          AND (i.GuestCount>t.Capacity OR r.IsInService=0)
    ) THROW 50001, N''Номер недоступен или превышена вместимость.'', 1;

    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN dbo.Bookings b WITH (UPDLOCK,HOLDLOCK) ON b.RoomID=i.RoomID
          AND b.BookingID<>i.BookingID
          AND b.CheckInDate<i.CheckOutDate AND b.CheckOutDate>i.CheckInDate
        WHERE i.Status<>N''Отменено'' AND b.Status<>N''Отменено''
    ) THROW 50002, N''Номер уже занят на эти даты.'', 1;
END');

INSERT dbo.RoomTypes(TypeName,Capacity,BaseRate) VALUES
(N'Одноместный',1,2500),(N'Стандарт',2,3500),(N'Семейный',4,5500),(N'Люкс',2,8000);

INSERT dbo.Rooms(RoomNumber,FloorNumber,RoomTypeID,IsInService) VALUES
('101',1,1,1),('102',1,1,1),('103',1,2,1),('104',1,2,0),
('201',2,2,1),('202',2,2,1),('203',2,3,1),('204',2,3,1),
('301',3,3,1),('302',3,4,1),('303',3,4,1),('304',3,4,1);

INSERT dbo.Employees(FullName,JobTitle,HireDate) VALUES
(N'Анна Соколова',N'Администратор','20220110'),
(N'Илья Миронов',N'Администратор','20230515'),
(N'Мария Волкова',N'Старший администратор','20200301'),
(N'Нина Белова',N'Горничная','20240902');

INSERT dbo.Guests(LastName,FirstName,MiddleName,Phone,Email) VALUES
(N'Иванов',N'Алексей',N'Игоревич','+70000000001','ivanov@example.com'),
(N'Смирнова',N'Ольга',N'Петровна','+70000000002','olga@example.com'),
(N'Кузнецов',N'Денис',NULL,'+70000000003',NULL),
(N'Орлова',N'Елена',N'Андреевна','+70000000004','orlova@example.com'),
(N'Лебедев',N'Павел',N'Олегович','+70000000005',NULL),
(N'Морозова',N'Дарья',NULL,'+70000000006','daria@example.com'),
(N'Новиков',N'Роман',N'Ильич','+70000000007',NULL),
(N'Попова',N'Алина',N'Ивановна','+70000000008','alina@example.com'),
(N'Фролов',N'Максим',NULL,'+70000000009',NULL),
(N'Зайцева',N'Вера',N'Алексеевна','+70000000010','vera@example.com');

INSERT dbo.Services(ServiceName,Price) VALUES
(N'Завтрак',600),(N'Парковка',400),(N'Трансфер',1500),
(N'Прачечная',350),(N'Сауна',2000),(N'Ужин',950);

DECLARE @today date=CONVERT(date,GETDATE());
INSERT dbo.Bookings(GuestID,RoomID,EmployeeID,CheckInDate,CheckOutDate,GuestCount,NightRate,Status)
SELECT v.g,v.r,v.e,DATEADD(day,v.d1,@today),DATEADD(day,v.d2,@today),v.n,t.BaseRate,v.s
FROM (VALUES
(1,1,1,-35,-32,1,N'Завершено'),(2,3,2,-25,-23,2,N'Завершено'),
(3,7,3,-14,-10,4,N'Завершено'),(4,10,1,-8,-6,2,N'Завершено'),
(5,2,2,-3,0,1,N'Завершено'),(1,2,1,0,3,1,N'Заселён'),
(6,5,2,-2,2,2,N'Заселён'),(7,8,3,-1,4,3,N'Заселён'),
(8,11,1,-1,1,2,N'Заселён'),(9,1,2,1,5,1,N'Забронировано'),
(2,3,1,3,7,2,N'Забронировано'),(3,9,3,6,9,4,N'Забронировано'),
(4,12,2,2,5,2,N'Отменено'),(5,12,1,2,6,2,N'Забронировано'),
(6,5,2,8,10,1,N'Отменено')
) v(g,r,e,d1,d2,n,s)
JOIN dbo.Rooms r ON r.RoomID=v.r JOIN dbo.RoomTypes t ON t.RoomTypeID=r.RoomTypeID
ORDER BY CASE WHEN v.s=N'Завершено' THEN 1 WHEN v.s=N'Заселён' THEN 2 ELSE 3 END,v.d1,v.g;

-- Связываем услуги с бронью по номеру и дате заезда.
INSERT dbo.BookingServices(BookingID,ServiceID,ServiceDate,Quantity,UnitPrice)
SELECT b.BookingID,s.ServiceID,b.CheckInDate,v.qty,s.Price
FROM (VALUES (1,-35,1,3),(3,-25,3,1),(7,-14,2,4),(7,-14,1,8),
(10,-8,5,1),(2,-3,4,1),(2,0,3,1),(5,-2,1,4),(5,-2,2,2),
(8,-1,6,3),(11,-1,5,1)) v(r,d,id,qty)
JOIN dbo.Bookings b ON b.RoomID=v.r AND b.CheckInDate=DATEADD(day,v.d,@today)
JOIN dbo.Services s ON s.ServiceID=v.id;

-- Суммируем услуги и платежи отдельно, чтобы избежать удвоения сумм.
EXEC(N'CREATE VIEW dbo.vBookingSummary AS
SELECT b.BookingID,g.LastName,g.FirstName,r.RoomNumber,b.Status,
 b.CheckInDate,b.CheckOutDate,c.Nights,c.RoomCost,c.ServiceCost,
 c.RoomCost+c.ServiceCost AS TotalCost,c.Paid,
 c.RoomCost+c.ServiceCost-c.Paid AS Balance
FROM dbo.Bookings b
JOIN dbo.Guests g ON g.GuestID=b.GuestID
JOIN dbo.Rooms r ON r.RoomID=b.RoomID
LEFT JOIN (SELECT BookingID,SUM(Quantity*UnitPrice) AS Cost FROM dbo.BookingServices GROUP BY BookingID) s ON s.BookingID=b.BookingID
LEFT JOIN (SELECT BookingID,SUM(Amount) AS Paid FROM dbo.Payments GROUP BY BookingID) p ON p.BookingID=b.BookingID
CROSS APPLY (SELECT DATEDIFF(day,b.CheckInDate,b.CheckOutDate) AS Nights,
 CAST(CASE WHEN b.Status=N''Отменено'' THEN 0 ELSE DATEDIFF(day,b.CheckInDate,b.CheckOutDate)*b.NightRate END AS decimal(18,2)) AS RoomCost,
 CAST(ISNULL(s.Cost,0) AS decimal(18,2)) AS ServiceCost,
 CAST(ISNULL(p.Paid,0) AS decimal(18,2)) AS Paid) c');

EXEC(N'INSERT dbo.Payments(BookingID,PaymentDate,Amount,Method)
SELECT BookingID,CheckOutDate,TotalCost,N''Карта'' FROM dbo.vBookingSummary WHERE Status=N''Завершено'';');

INSERT dbo.Payments(BookingID,PaymentDate,Amount,Method)
SELECT b.BookingID,DATEADD(day,v.d,@today),v.amount,v.method
FROM (VALUES (2,0,5000,N'Наличные'),(5,-2,7000,N'Карта'),(5,0,3000,N'Перевод'),
(8,-1,15000,N'Карта'),(11,-1,18000,N'Карта'),(1,0,2500,N'Перевод'),(9,0,5500,N'Карта')) v(r,d,amount,method)
JOIN dbo.Bookings b ON b.RoomID=v.r AND b.Status IN (N'Заселён',N'Забронировано');

COMMIT;
PRINT N'HotelDB создана и заполнена.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT>0 ROLLBACK;
    THROW;
END CATCH;
GO
