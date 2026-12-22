Create Database EmployeeManagementDB;
go 

use EmployeeManagementDB
go
--s.no 8
Create table EmployeeMaster(EmployeeID int identity(1,1) primary key,Code varchar(20) not null unique, Name varchar(100) not null,
Phone varchar(15) not null, Gender varchar(10) not null, Email varchar(100) not null, Role varchar(50) not null,
Address varchar (250), DOB date not null,Salary decimal (10,2) not null );

go

select * from EmployeeMaster

create table AttendanceMaster(AttendanceID int identity(1,1) primary key, employeeid int not null, attendancedate date not null, 
starttime time not null, 
endtime time not null, foreign key(EmployeeID) references EmployeeMaster(EmployeeID) 
);


create table Settlement(settlementid int identity(1,1) primary key, employeeid int not null, settlementdate date not null, 
amount decimal(10,2) not null, foreign key(EmployeeID) references EmployeeMaster(EmployeeID) 
);

--s.no 9
create table studentmarks1(student varchar(10), totalmark int);

insert into studentmarks1 values ('A',450),('B',420),('C',430),('D',460)

select max(case when student ='A' then totalmark end) as A,
max(case when student ='B' then totalmark end) as B,
max(case when student ='C' then totalmark end) as C,
max(case when student ='D' then totalmark end) as D from studentmarks1

select * from studentmarks1

--s.no 10
create table yearmaster(yearid int primary key, yearname varchar(20))

insert into yearmaster values(1, 'first'),(2,'second'),(3,'third')

create table studentmaekdetails(yearid int, student varchar(10), subject VARCHAR(20), mark int);

INSERT INTO studentmaekdetails values (1,'A','OOPS',78),
(1,'A','Physics',90),
(1,'A','English',80),
(1,'B','Subject 1',80),(1,'B','Subject 2',50),(1,'B','Subject 3',78),
(1,'C','OOPS',60),(1,'C','Physics',80),(1,'C','English',0),
(1,'D','Subject 1',90),(1,'D','Subject 2',70),(1,'D','Subject 3',75)

select y.yearname as [Year], y.yearid as [Year ID], ISNULL (sum(s.mark),0 ) as [total marks] from yearmaster y
left join studentmaekdetails s on y.yearid=s.yearid group by y.yearname,y.yearid order by y.yearid

select y.yearname as [year] , s.student, avg(cast(s.mark as decimal(10,2))) as [ave mark] from studentmaekdetails s inner join yearmaster y 
 on s.yearid=y.yearid group  by y.yearname,s.yearid,s.student order by s.yearid,s.student


 select y.yearname as [year],count (distinct s.student) as [total student],
 count (distinct s.subject) as [total subject]
 from yearmaster y  left join studentmaekdetails s on y.yearid=s.yearid group by y.yearname,y.yearid order by y.yearid