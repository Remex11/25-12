use [master];
go

if db_id('Airport') is not null
begin
    alter database [Airport] set single_user with rollback immediate;
    drop database [Airport];
end
go

create database [Airport];
go

use [Airport];
go

create table [Cities]
(
    [Id] int not null identity(1, 1) primary key,
    [Name] nvarchar(50) not null unique check ([Name] <> N'')
);

create table [Airplanes]
(
    [Id] int not null identity(1, 1) primary key,
    [Model] nvarchar(50) not null unique check ([Model] <> N''),
    [EconomySeats] int not null check ([EconomySeats] > 0),
    [BusinessSeats] int not null check ([BusinessSeats] >= 0)
);

create table [Flights]
(
    [Id] int not null identity(1, 1) primary key,
    [Number] nvarchar(10) not null check ([Number] <> N''),
    [CityId] int not null foreign key references [Cities]([Id]),
    [AirplaneId] int not null foreign key references [Airplanes]([Id]),
    [DepartureTime] datetime not null,
    [ArrivalTime] datetime not null,
    check ([ArrivalTime] > [DepartureTime])
);

create table [Passengers]
(
    [Id] int not null identity(1, 1) primary key,
    [Name] nvarchar(50) not null check ([Name] <> N''),
    [Surname] nvarchar(50) not null check ([Surname] <> N''),
    [Passport] nvarchar(20) not null unique
);

create table [TicketClasses]
(
    [Id] int not null identity(1, 1) primary key,
    [Name] nvarchar(20) not null unique
);

create table [Tickets]
(
    [Id] int not null identity(1, 1) primary key,
    [FlightId] int not null foreign key references [Flights]([Id]),
    [PassengerId] int not null foreign key references [Passengers]([Id]),
    [ClassId] int not null foreign key references [TicketClasses]([Id]),
    [Price] money not null check ([Price] > 0),
    [SaleDate] date not null default getdate(),
    unique ([FlightId], [PassengerId])
);
go

insert into [Cities] ([Name]) values
(N'Москва'),
(N'Сочи'),
(N'Казань'),
(N'Новосибирск');

insert into [Airplanes] ([Model], [EconomySeats], [BusinessSeats]) values
(N'Airbus A320', 150, 8),
(N'Boeing 737', 160, 12),
(N'Superjet 100', 85, 2);

insert into [Passengers] ([Name], [Surname], [Passport]) values
(N'Иван', N'Иванов', '6501 111111'),
(N'Анна', N'Петрова', '6502 222222'),
(N'Олег', N'Сидоров', '6503 333333'),
(N'Мария', N'Козлова', '6504 444444'),
(N'Дмитрий', N'Орлов', '6505 555555'),
(N'Елена', N'Смирнова', '6506 666666'),
(N'Павел', N'Кузнецов', '6507 777777'),
(N'Ольга', N'Морозова', '6508 888888');

insert into [TicketClasses] ([Name]) values
(N'Эконом'),
(N'Бизнес');
go

declare @i int = 0;
declare @day datetime;

while @i < 14
begin
    set @day = dateadd(day, @i, cast(cast(getdate() as date) as datetime));

    insert into [Flights] ([Number], [CityId], [AirplaneId], [DepartureTime], [ArrivalTime]) values
    ('SU1401', 1, 1, dateadd(minute, 420, @day), dateadd(minute, 565, @day)),
    ('DP0205', 2, 2, dateadd(minute, 600, @day), dateadd(minute, 805, @day)),
    ('U60301', 3, 1, dateadd(minute, 720, @day), dateadd(minute, 815, @day)),
    ('SU1405', 1, 3, dateadd(minute, 1110, @day), dateadd(minute, 1260, @day));

    if @i % 2 = 0
        insert into [Flights] ([Number], [CityId], [AirplaneId], [DepartureTime], [ArrivalTime]) values
        ('S75310', 4, 3, dateadd(minute, 900, @day), dateadd(minute, 1020, @day));

    set @i = @i + 1;
end
go

insert into [Tickets] ([FlightId], [PassengerId], [ClassId], [Price], [SaleDate])
select F.[Id], P.[Id],
    case when (F.[Id] + P.[Id]) % 6 = 0 then 2 else 1 end,
    case when (F.[Id] + P.[Id]) % 6 = 0 then 18000 else 6500 end,
    dateadd(day, -P.[Id], getdate())
from [Flights] as F
join [Passengers] as P on (F.[Id] + P.[Id]) % 3 = 0;
go
