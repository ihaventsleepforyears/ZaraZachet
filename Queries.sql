USE HotelDB;
GO
-- 1. Все бронирования с итоговой стоимостью и остатком к оплате
SELECT * FROM dbo.vBookingSummary ORDER BY CheckInDate;

-- 2. Свободные номера для двух гостей на ближайшие две ночи
DECLARE @arrival date=CAST(GETDATE() AS date), @people int=2;
DECLARE @departure date=DATEADD(day,2,@arrival);
SELECT r.RoomNumber,t.TypeName,t.Capacity,t.BaseRate
FROM dbo.Rooms r JOIN dbo.RoomTypes t ON t.RoomTypeID=r.RoomTypeID
WHERE r.IsInService=1 AND t.Capacity>=@people
AND NOT EXISTS (
    SELECT 1 FROM dbo.Bookings b WHERE b.RoomID=r.RoomID
    AND b.Status<>N'Отменено'
    AND b.CheckInDate<@departure AND b.CheckOutDate>@arrival
)
ORDER BY t.BaseRate;

-- 3. Сколько осталось заплатить заселённым гостям
SELECT LastName,FirstName,RoomNumber,TotalCost,Paid,Balance
FROM dbo.vBookingSummary WHERE Status=N'Заселён' AND Balance>0 ORDER BY Balance DESC;

-- 4. Постоянные клиенты с двумя и более бронями без отмен
SELECT g.GuestID,g.LastName,g.FirstName,COUNT(*) AS BookingCount
FROM dbo.Guests g JOIN dbo.Bookings b ON b.GuestID=g.GuestID
WHERE b.Status<>N'Отменено'
GROUP BY g.GuestID,g.LastName,g.FirstName HAVING COUNT(*)>=2;

-- 5. Поступления за каждый месяц
SELECT YEAR(PaymentDate) AS PaymentYear,MONTH(PaymentDate) AS PaymentMonth,SUM(Amount) AS Income
FROM dbo.Payments GROUP BY YEAR(PaymentDate),MONTH(PaymentDate) ORDER BY PaymentYear,PaymentMonth;

-- 6. Популярность услуг и стоимость заказов
SELECT s.ServiceName,ISNULL(SUM(bs.Quantity),0) AS Units,ISNULL(SUM(bs.Quantity*bs.UnitPrice),0) AS Revenue
FROM dbo.Services s LEFT JOIN dbo.BookingServices bs ON bs.ServiceID=s.ServiceID
GROUP BY s.ServiceID,s.ServiceName ORDER BY Units DESC;

-- 7. Гости без бронирований
SELECT * FROM dbo.Guests g WHERE NOT EXISTS (SELECT 1 FROM dbo.Bookings b WHERE b.GuestID=g.GuestID);

-- 8. Сколько броней оформил каждый сотрудник, включая отмены
SELECT e.FullName,COUNT(b.BookingID) AS BookingCount
FROM dbo.Employees e LEFT JOIN dbo.Bookings b ON b.EmployeeID=e.EmployeeID
GROUP BY e.EmployeeID,e.FullName ORDER BY BookingCount DESC;
