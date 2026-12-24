/* SQL Server 2019+ / EF Core 9. Execute in SSMS against the current database. */
IF DB_ID(N'AirlineBooking424') IS NULL CREATE DATABASE AirlineBooking424;
GO
USE AirlineBooking424;
GO
CREATE TABLE dbo.Customers (
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
 FullName nvarchar(80) NOT NULL,
 Email nvarchar(120) NOT NULL,
 PasswordHash nvarchar(max) NOT NULL,
 Role nvarchar(max) NOT NULL CONSTRAINT DF_Customers_Role DEFAULT N'Customer',
 RewardPoints int NOT NULL CONSTRAINT DF_Customers_Rewards DEFAULT 0,
 AnnualAirKilometers int NOT NULL CONSTRAINT DF_Customers_Km DEFAULT 0,
 CONSTRAINT UQ_Customers_Email UNIQUE (Email),
 CONSTRAINT CK_Customers_Rewards CHECK (RewardPoints >= 0),
 CONSTRAINT CK_Customers_Km CHECK (AnnualAirKilometers >= 0)
);
CREATE TABLE dbo.Flights (
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Flights PRIMARY KEY,
 Number nvarchar(10) NOT NULL,
 Origin nvarchar(80) NOT NULL,
 Destination nvarchar(80) NOT NULL,
 DepartureUtc datetime2 NOT NULL,
 ArrivalUtc datetime2 NOT NULL,
 EconomyCapacity int NOT NULL,
 VipCapacity int NOT NULL,
 EconomyFare decimal(12,2) NOT NULL,
 VipFare decimal(12,2) NOT NULL,
 Status nvarchar(max) NOT NULL CONSTRAINT DF_Flights_Status DEFAULT N'По расписанию',
 CONSTRAINT UQ_Flights_Number_Departure UNIQUE (Number, DepartureUtc),
 CONSTRAINT CK_Flights_Capacity CHECK (EconomyCapacity >= 0 AND VipCapacity >= 0),
 CONSTRAINT CK_Flights_Fares CHECK (EconomyFare >= 0 AND VipFare >= 0),
 CONSTRAINT CK_Flights_Time CHECK (ArrivalUtc > DepartureUtc)
);
CREATE TABLE dbo.Bookings (
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Bookings PRIMARY KEY,
 CustomerId int NOT NULL,
 CreatedUtc datetime2 NOT NULL,
 RoundTrip bit NOT NULL,
 ServiceClass nvarchar(max) NOT NULL,
 SeatCount int NOT NULL,
 RewardRedemption bit NOT NULL,
 RewardUpgrade bit NOT NULL,
 TotalPrice decimal(12,2) NOT NULL,
 Status nvarchar(max) NOT NULL,
 CONSTRAINT FK_Bookings_Customers_CustomerId FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(Id),
 CONSTRAINT CK_Bookings_Seats CHECK (SeatCount BETWEEN 1 AND 6),
 CONSTRAINT CK_Bookings_Total CHECK (TotalPrice >= 0)
);
CREATE TABLE dbo.BookingLegs (
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_BookingLegs PRIMARY KEY,
 BookingId int NOT NULL,
 FlightId int NOT NULL,
 TravelDate datetime2 NOT NULL,
 CONSTRAINT FK_BookingLegs_Bookings_BookingId FOREIGN KEY (BookingId) REFERENCES dbo.Bookings(Id) ON DELETE CASCADE,
 CONSTRAINT FK_BookingLegs_Flights_FlightId FOREIGN KEY (FlightId) REFERENCES dbo.Flights(Id)
);
CREATE INDEX IX_BookingLegs_FlightId_TravelDate ON dbo.BookingLegs(FlightId, TravelDate);
GO
/* учебные расписание и тарифы; вылеты заданы на 2027 год */
INSERT dbo.Flights(Number,Origin,Destination,DepartureUtc,ArrivalUtc,EconomyCapacity,VipCapacity,EconomyFare,VipFare,Status) VALUES
(N'АВ101',N'Санкт-Петербург',N'Москва','2027-01-15T07:00:00', '2027-01-15T08:30:00',120,12,6500,18500,N'По расписанию'),
(N'АВ102',N'Москва',N'Санкт-Петербург','2027-01-15T18:00:00', '2027-01-15T19:30:00',120,12,6800,19000,N'По расписанию'),
(N'АВ205',N'Санкт-Петербург',N'Казань','2027-01-18T09:15:00', '2027-01-18T11:10:00',90,8,8200,22000,N'По расписанию'),
(N'АВ206',N'Казань',N'Санкт-Петербург','2027-01-20T14:00:00', '2027-01-20T15:55:00',90,8,7900,21500,N'По расписанию'),
(N'АВ310',N'Москва',N'Сочи','2027-02-02T06:40:00', '2027-02-02T09:05:00',150,15,9700,26000,N'По расписанию');
GO
