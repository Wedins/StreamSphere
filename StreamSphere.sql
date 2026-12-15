USE StreamSphere
GO

CREATE TABLE Actor(
	ActorId INT PRIMARY KEY Identity(1,1) NOT NULL, 
	FirstName NVARCHAR(50) NOT NULL,
	LastName NVARCHAR(50),
);
GO


CREATE TABLE Genre(
	GenreId INT PRIMARY KEY Identity(1,1) NOT NULL,
	Category NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE Movie(
	MovieId INT PRIMARY KEY Identity(1,1) NOT NULL,
	Title NVARCHAR(150) NOT NULL,
	ReleaseDate INT NOT NULL,
	Rating DECIMAL NOT NULL,
	GenreId INT NOT NULL
		CONSTRAINT FK_Movie_Genre FOREIGN KEY (GenreId) REFERENCES Genre(GenreId),
);
GO

CREATE TABLE Series(
	SeriesId INT PRIMARY KEY Identity(1,1) NOT NULL,
	Title NVARCHAR(150) NOT NULL,
	ReleaseDate INT NOT NULL,
	Rating DECIMAL NOT NULL,
	Episodes NVARCHAR(50) NOT NULL,
	GenreId INT NOT NULL
		CONSTRAINT FK_Series_Genre FOREIGN KEY (GenreId) REFERENCES Genre(GenreId),
	ActorId INT 
		CONSTRAINT FK_Series_Actor FOREIGN KEY (ActorId) REFERENCES Actor(ActorId),
);
GO

CREATE TABLE Movie_Actor(
	Id INT PRIMARY KEY Identity(1,1),
	MovieId INT NOT NULL 
		CONSTRAINT FK_Movie_Actor_Movie FOREIGN KEY (MovieId) REFERENCES Movie(MovieId),
	ActorId INT NOT NULL 
		CONSTRAINT FK_Movie_Actor_Actor FOREIGN KEY (ActorId) REFERENCES Actor(ActorId)


);
GO

INSERT INTO Actor(FirstName, LastName)
VALUES
	('Al', 'Pacino'),
	('Jack', 'Black'),
	('Morgan', 'Freeman'),
	('Bill', 'Skarsgård'),
	('Dwayne', 'Johnson'),
	('Bryan', 'Cranston'),
    ('Aaron', 'Paul'),
    ('Millie', 'Bobby Brown'),
    ('Pedro', 'Pascal'),
    ('Kit', 'Harington')

GO

INSERT INTO Genre(Category)
VALUES
	('Action'),
	('Comedy'),
	('Drama'),
	('Horror')
GO

INSERT INTO Movie(Title, ReleaseDate, Rating, GenreId)
VALUES 
	('Heat', 1995, 8.3, 1),
	('Kung Fu Panda', 2008, 7.6, 2),
	('Shawshank Redemption', 1994, 9.3, 3),
	('IT', 2017, 7.3, 4),
	('Jumanji, The Next Level', 2019, 6.6, 2);
GO

INSERT INTO Series(Title, ReleaseDate, Rating, Episodes, GenreId, ActorId)
VALUES
	('Breaking Bad', 2008, 9.5, '62', 3, 6),
    ('Game of Thrones', 2011, 9.2, '73', 1, 10),
    ('Stranger Things', 2016, 8.7, '42', 4, 8),
    ('The Last of Us', 2023, 8.7, '16', 1, 9),
    ('Wednesday', 2022, 8.0, '16', 4, 8);
GO

INSERT INTO Movie_Actor(ActorId, MovieId)
VALUES
	(2, 5),
	(5, 5),
	(1, 1), 
    (2, 2), 
    (3, 3), 
    (4, 4)
  GO

  SELECT * FROM Genre