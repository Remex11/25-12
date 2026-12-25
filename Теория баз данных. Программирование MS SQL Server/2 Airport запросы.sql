use [Airport];
go

--1
declare @city nvarchar(50) = N'Москва';
declare @date date = getdate();

select F.[Number], C.[Name] as [City], A.[Model], F.[DepartureTime], F.[ArrivalTime]
from [Flights] as F
join [Cities] as C on C.[Id] = F.[CityId]
join [Airplanes] as A on A.[Id] = F.[AirplaneId]
where C.[Name] = @city and cast(F.[DepartureTime] as date) = @date
order by F.[DepartureTime];
go

--2
select top 1 F.[Number], C.[Name] as [City], A.[Model], F.[DepartureTime], F.[ArrivalTime],
    datediff(minute, F.[DepartureTime], F.[ArrivalTime]) as [Minutes]
from [Flights] as F
join [Cities] as C on C.[Id] = F.[CityId]
join [Airplanes] as A on A.[Id] = F.[AirplaneId]
order by [Minutes] desc, F.[DepartureTime];
go

--3
select F.[Number], C.[Name] as [City], F.[DepartureTime], F.[ArrivalTime],
    datediff(minute, F.[DepartureTime], F.[ArrivalTime]) as [Minutes]
from [Flights] as F
join [Cities] as C on C.[Id] = F.[CityId]
where datediff(minute, F.[DepartureTime], F.[ArrivalTime]) > 120
order by F.[DepartureTime];
go

--4
select C.[Name] as [City], count(F.[Id]) as [FlightsCount]
from [Cities] as C
left join [Flights] as F on F.[CityId] = C.[Id]
group by C.[Id], C.[Name];
go

--5
select top 1 with ties C.[Name] as [City], count(F.[Id]) as [FlightsCount]
from [Cities] as C
join [Flights] as F on F.[CityId] = C.[Id]
group by C.[Id], C.[Name]
order by count(F.[Id]) desc;
go

--6
declare @month int = month(getdate());
declare @year int = year(getdate());

select C.[Name] as [City], count(F.[Id]) as [FlightsCount]
from [Cities] as C
left join [Flights] as F on F.[CityId] = C.[Id]
    and month(F.[DepartureTime]) = @month and year(F.[DepartureTime]) = @year
group by C.[Id], C.[Name]
union all
select N'Всего', count(*)
from [Flights]
where month([DepartureTime]) = @month and year([DepartureTime]) = @year;
go

--7
select F.[Number], C.[Name] as [City], F.[DepartureTime],
    A.[BusinessSeats] - count(T.[Id]) as [FreeSeats]
from [Flights] as F
join [Cities] as C on C.[Id] = F.[CityId]
join [Airplanes] as A on A.[Id] = F.[AirplaneId]
left join [Tickets] as T on T.[FlightId] = F.[Id]
    and T.[ClassId] = (select [Id] from [TicketClasses] where [Name] = N'Бизнес')
where cast(F.[DepartureTime] as date) = cast(getdate() as date)
group by F.[Id], F.[Number], C.[Name], F.[DepartureTime], A.[BusinessSeats]
having A.[BusinessSeats] > count(T.[Id])
order by F.[DepartureTime];
go

--8
declare @flightDate date = getdate();

select count(T.[Id]) as [TicketsCount], isnull(sum(T.[Price]), 0) as [TotalPrice]
from [Flights] as F
join [Tickets] as T on T.[FlightId] = F.[Id]
where cast(F.[DepartureTime] as date) = @flightDate;
go

--9
declare @nextDate date = dateadd(day, 1, getdate());

select F.[Number], C.[Name] as [City], F.[DepartureTime], count(T.[Id]) as [TicketsCount]
from [Flights] as F
join [Cities] as C on C.[Id] = F.[CityId]
left join [Tickets] as T on T.[FlightId] = F.[Id] and T.[SaleDate] < @nextDate
where cast(F.[DepartureTime] as date) = @nextDate
group by F.[Id], F.[Number], C.[Name], F.[DepartureTime]
order by F.[DepartureTime];
go

--10
select distinct F.[Number], C.[Name] as [City]
from [Flights] as F
join [Cities] as C on C.[Id] = F.[CityId]
order by C.[Name], F.[Number];
go
