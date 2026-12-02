

CREATE DATABASE RaceDayDB;
GO

USE RaceDayDB;
GO

-- 1. Table Creation

CREATE TABLE Roles (
	RoleID INT IDENTITY(1,1) NOT NULL,
	RoleName NVARCHAR(50) NOT NULL,
	CONSTRAINT PK_Roles PRIMARY KEY (RoleID),
	CONSTRAINT UQ_Roles_RoleName UNIQUE (RoleName)
);
GO 

CREATE TABLE Users (
	UserID INT IDENTITY(1,1) NOT NULL,
	FirstName NVARCHAR(100) NOT NULL,
	LastName NVARCHAR(100) NOT NULL,
	Email NVARCHAR(255) NOT NULL,
	PhoneNumber NVARCHAR(20) NULL,
	PasswordHash NVARCHAR(MAX) NOT NULL,
	RoleID INT NOT NULL,
	CreatedAt DATETIME NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT GETDATE(),
	CONSTRAINT PK_Users PRIMARY KEY (UserID),
	CONSTRAINT UQ_Users_Email UNIQUE (Email),
	CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleID) REFERENCES Roles(RoleID) ON DELETE NO ACTION
);
GO 

CREATE TABLE Events (
	EventID INT IDENTITY(1,1) NOT NULL,
	EventName NVARCHAR(150) NOT NULL,
	Description NVARCHAR(MAX) NULL,
	EventDate DATE NOT NULL,
	EventTime TIME NOT NULL,
	Location NVARCHAR(200) NOT NULL,
	Distance DECIMAL(6,2) NOT NULL,
	EventType NVARCHAR(50) NOT NULL,
	OrganiserID INT NOT NULL,
	CreatedAt DATETIME NOT NULL CONSTRAINT DF_Events_CreatedAt DEFAULT GETDATE(),
	CONSTRAINT PK_Events PRIMARY KEY (EventID),
	CONSTRAINT FK_Events_Users FOREIGN KEY (OrganiserID) REFERENCES Users(UserID) ON DELETE NO ACTION,
	CONSTRAINT CK_Events_EventType CHECK (LOWER(EventType) IN ('run', 'walk', 'cycle'))
);
GO 

CREATE TABLE Categories (
	CategoryID INT IDENTITY(1,1) NOT NULL,
	EventID INT NOT NULL,
	CategoryName NVARCHAR(100) NOT NULL,
	Description NVARCHAR(255) NOT NULL,
	CONSTRAINT PK_Categories PRIMARY KEY (CategoryID),
	CONSTRAINT FK_Categories_Events FOREIGN KEY (EventID) REFERENCES Events(EventID) ON DELETE CASCADE
);	
GO

CREATE TABLE Enrolments (
	EnrolmentID INT IDENTITY(1,1) NOT NULL,
	UserID INT NOT NULL,
	EventID INT NOT NULL,
	CategoryID INT NOT NULL,
	EnrolmentDate DATETIME NOT NULL CONSTRAINT DF_Enrolment_EnrolmentDate DEFAULT GETDATE(),
	CONSTRAINT PK_Enrolments PRIMARY KEY (EnrolmentID),
	CONSTRAINT FK_Enrolments_Users FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE NO ACTION,
	CONSTRAINT FK_Enrolments_Events FOREIGN KEY (EventID) REFERENCES Events(EventID) ON DELETE NO ACTION,
	CONSTRAINT FK_Enrolments_Categories FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID) ON DELETE NO ACTION,
	CONSTRAINT UQ_Enrolments_User_Event UNIQUE (UserID, EventID) -- this will prevent participants from entering the same event multiple times
);
GO 

CREATE TABLE Results(
	ResultID INT IDENTITY(1,1) NOT NULL,
	EnrolmentID INT NOT NULL,
	FinishTime TIME NOT NULL,
	Position INT NOT NULL,
	CapturedDate DATETIME NOT NULL CONSTRAINT DF_Results_CapturedDate DEFAULT GETDATE(),
	CONSTRAiNT PK_Results PRIMARY KEY (ResultID),
	CONSTRAINT FK_Results_Enrolments FOREIGN KEY (EnrolmentID) REFERENCES Enrolments(EnrolmentID) ON DELETE CASCADE,
	CONSTRAINT UQ_Results_Enrolments UNIQUE (EnrolmentID), 
	CONSTRAINT CK_Results_Position CHECK (Position > 0)
);	
GO

-- ==========================
-- 2. Inserting the Seed Data
-- ==========================

-- Seed Data into Roles Table
INSERT INTO Roles (RoleName) VALUES
('Organiser'),
('Participant');
GO

-- Seed Data for the Users Table (Password hashes represent sample secure hashes)
INSERT INTO Users (FirstName, LastName, Email, PhoneNumber, PasswordHash, RoleID) VALUES
('Sipho', 'Nkosi', 'sipho.nskosi@email.com', '0821234567', '$2a$11$e8d3kLqJ5B3W7...hash1', 1),
('Annatjie', 'Van Der Merwe', 'annatjie@email.com', '08398676543', '$2a$11$e8d3kLqJ5B3W7...hash2', 1),
('Thabo', 'Molefe', 'thabo.molefei@email.com', '0715551234', '$2a$11$e8d3kLqJ5B3W7...hash3', 2),
('Lindiwe', 'Zulu', 'lindiwe.zulu@email.com', '0794445678', '$2a$11$e8d3kLqJ5B3W7...hash4', 2),
('David', 'Naidoo', 'david.naidoo@email.com', '0843339012', '$2a$11$e8d3kLqJ5B3W7...hash5', 2);
GO

-- Seed Data for the Events Table
INSERT INTO Events (EventName, Description, EventDate, EventTime, Location, Distance, EventType, OrganiserID) VALUES
('Comrades Marathon 2027', 'The ultimate human race between Durban and Pietermaritzburg.', '2027-06-13', '05:30:00', 'Durban to Pietermaritzburg, KwaZulu-Natal', 89.00, 'run', 1),
('Cape Town Cycle Tour 2027', 'The world-renowned scenic cycling tour around the Cape Peninsula.', '2027-03-14', '06:15:00', 'Grand Parade, Cape Town, Western Cape', 109.00, 'cycle', 2),
('Soweto Community 10km Walk', 'A community walking event celebrating historic landmarks across Soweto.', '2026-11-07', '07:00:00', 'FNB Stadium, Soweto, Gauteng', 10.00, 'walk', 1);
GO

-- Seed Data for the Categories table (with multple distance and age categories per event)
INSERT INTO Categories (EventID, CategoryName, Description) VALUES
-- Comrades Marathon categories
(1, 'Open Senior (20-39)', 'Elite and amateur runners aged 20 to 39 years'),
(1, 'Veteran (40-49)', 'Runners aged 40 to 49 years'),
(1, 'Master (50+)', 'Experienced runners aged 50 and older'),

-- Cape Town Cycle Tour categories
(2, 'Elite Male & Female', 'Seeded competitive racing category for licensed cyclists'),
(2, 'Open Tandem & Standard', 'General cycling entry across standard and tandem bicycles'),
(2, 'Junior (Under 20)', 'Young cyclists under the age of 20 years'),

-- Soweto Community 10km Walk categories
(3, 'Open 10km Walk', 'Standard 10km fitness walking event for all ages'),
(3, 'Fun Walk 5km', 'Short recreational distance suitable for families and seniors');
GO

-- Seed Data for the Enrolments Table (with participants registered for specific events and categories)
INSERT INTO Enrolments (UserID, EventID, CategoryID, EnrolmentDate) VALUES
(3, 1, 1, '2026-09-10 08:30:00'),
(4, 1, 1, '2026-09-11 09:15:00'),
(5, 1, 2, '2026-09-12 11:45:00'),
(3, 2, 5, '2026-09-13 14:20:00'),
(4, 3, 7, '2026-09-15 16:30:00');
GO

-- Seed Data for the Results Table 
-- The official positions and finish times captured by Organisers
INSERT INTO Results (EnrolmentID, FinishTime, Position, CapturedDate) VALUES
(1, '06:45:12', 1, '2027-06-13 14:30:00'),
(2, '07:12:44', 2, '2027-06-13 15:10:00'),
(3, '08:05:30', 3, '2027-06-13 16:00:00');
GO

