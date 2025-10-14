CREATE DATABASE ReservationManagement

IF OBJECT_ID('dbo.Rol', 'U') IS NULL
BEGIN
   CREATE TABLE Rol(
		RolId INT PRIMARY KEY NOT NULL,
		Name VARCHAR(50) NOT NULL,
		IsActive BIT NOT NULL,
		CreateDate DATETIME NOT NULL
	)
END
ELSE
BEGIN
    PRINT 'The table Rol exists, so its script could not be executed';
END


IF OBJECT_ID('dbo.UserStatus', 'U') IS NULL
BEGIN
   CREATE TABLE UserStatus(
		UserStatusId INT PRIMARY KEY NOT NULL,
		Name VARCHAR(50) NOT NULL,
		IsActive BIT NOT NULL,
		CreateDate DATETIME NOT NULL
	)
END
ELSE
BEGIN
    PRINT 'The table UserStatus exists, so its script could not be executed';
END

IF OBJECT_ID('dbo.UserAccount', 'U') IS NULL
BEGIN
   CREATE TABLE UserAccount(
		UserId INT IDENTITY PRIMARY KEY NOT NULL,
		Name VARCHAR(250) NOT NULL,
		Email VARCHAR(250) NOT NULL,
		Paswoord VARCHAR(512) NOT NULL,
		RolId INT NOT NULL,
		CreateDate DATETIME NOT NULL,
		UpdateDate DATETIME NOT NULL,
		UserStatusId INT NOT NULL,
		CONSTRAINT FK_UserAccounts_Rol FOREIGN KEY (RolId) REFERENCES Rol(RolId),
		CONSTRAINT FK_UserAccounts_UserStatus FOREIGN KEY (UserStatusId) REFERENCES UserStatus(UserStatusId)
	)
END
ELSE
BEGIN
    PRINT 'The table UserAccount exists, so its script could not be executed';
END


IF OBJECT_ID('dbo.Country', 'U') IS NULL
BEGIN
   CREATE TABLE Country(
		CountryId INT PRIMARY KEY NOT NULL,
		Name VARCHAR(100) NOT NULL,
		IsActive BIT NOT NULL,
		CreateDate DateTime NOT NULL
	)
END
ELSE
BEGIN
    PRINT 'The table Country exists, so its script could not be executed';
END


IF OBJECT_ID('dbo.State', 'U') IS NULL
BEGIN
   CREATE TABLE State(
		StateId INT PRIMARY KEY NOT NULL,
		CountryId INT NOT NULL,
		Name VARCHAR(100) NOT NULL,
		IsActive BIT NOT NULL,
		CreateDate DateTime NOT NULL,
		CONSTRAINT FK_State_Country FOREIGN KEY (CountryId) REFERENCES Country(CountryId)
	)
END
ELSE
BEGIN
    PRINT 'The table State exists, so its script could not be executed';
END


IF OBJECT_ID('dbo.City', 'U') IS NULL
BEGIN
   CREATE TABLE City(
		CityId INT PRIMARY KEY NOT NULL,
		StateId INT NOT NULL,
		Name VARCHAR(100) NOT NULL,
		IsActive BIT NOT NULL,
		CreateDate DateTime NOT NULL,
		CONSTRAINT FK_City_StateId FOREIGN KEY (StateId) REFERENCES State(StateId)
	)
END
ELSE
BEGIN
    PRINT 'The table Country exists, so its script could not be executed';
END


IF OBJECT_ID('dbo.Client', 'U') IS NULL
BEGIN
   CREATE TABLE Client(
		ClientId INT IDENTITY PRIMARY KEY NOT NULL,
		UserId INT NOT NULL,
		Name VARCHAR(100) NOT NULL,
		LastName VARCHAR(100) NOT NULL,
		Phone VARCHAR(8) NOT NULL,
	)
END
ELSE
BEGIN
    PRINT 'The table Client exists, so its script could not be executed';
END


IF OBJECT_ID('dbo.Address', 'U') IS NULL
BEGIN
   CREATE TABLE Address(
		AddressId INT IDENTITY PRIMARY KEY NOT NULL,
		ClientId INT NOT NULL,
		Street VARCHAR(100) NOT NULL,
		NumberInt VARCHAR(10) NOT NULL,
		NumberExt VARCHAR(10) NOT NULL,
		ZipCode VARCHAR(7) NOT NULL,
		CityId INT NOT NULL,
		CONSTRAINT FK_Address_Client FOREIGN KEY (ClientId) REFERENCES Client(ClientId),
		CONSTRAINT FK_Address_City FOREIGN KEY (CityId) REFERENCES City(CityId)
	)
END
ELSE
BEGIN
    PRINT 'The table Address exists, so its script could not be executed';
END


IF OBJECT_ID('dbo.TypeRoom', 'U') IS NULL
BEGIN
   CREATE TABLE TypeRoom(
		TypeRoomId INT PRIMARY KEY NOT NULL,
		Name VARCHAR(50) NOT NULL,
		IsActive BIT NOT NULL,
		CreateDate DATETIME NOT NULL
	)
END
ELSE
BEGIN
    PRINT 'The table TypeRoom exists, so its script could not be executed';
END


IF OBJECT_ID('dbo.RoomCatalog', 'U') IS NULL
BEGIN
   CREATE TABLE RoomCatalog(
		RoomCatalogId INT IDENTITY PRIMARY KEY NOT NULL,
		Number VARCHAR(20) NOT NULL,
		TypeRoomId INT NOT NULL,
		NumberPeople INT NOT NULL,
		Price DECIMAL NOT NULL,
		IsActive BIT NOT NULL,
		Description VARCHAR(500)
	)
END
ELSE
BEGIN
    PRINT 'The table RoomCatalog exists, so its script could not be executed';
END



IF OBJECT_ID('dbo.PaymentMethod', 'U') IS NULL
BEGIN
   CREATE TABLE PaymentMethod(
		PaymentMethodId INT PRIMARY KEY NOT NULL,
		Name VARCHAR(50) NOT NULL,
		IsActive BIT NOT NULL,
		CreateDate DATETIME NOT NULL
	)
END
ELSE
BEGIN
    PRINT 'The table PaymentMethod exists, so its script could not be executed';
END



IF OBJECT_ID('dbo.StatusReservation', 'U') IS NULL
BEGIN
	CREATE TABLE StatusReservation(
		StatusReservationId INT PRIMARY KEY NOT NULL,
		Name VARCHAR(50) NOT NULL,
		IsActive BIT NOT NULL,
		CreateDate DATETIME NOT NULL
	)
END
ELSE
BEGIN
    PRINT 'The table StatusReservation exists, so its script could not be executed';
END



IF OBJECT_ID('dbo.Reservation', 'U') IS NULL
BEGIN
	CREATE TABLE Reservation(
		ReservationId INT IDENTITY PRIMARY KEY NOT NULL,
		ClientId INT NULL,
		GuestClientId INT NULL,
		RoomCatalogId INT NOT NULL,
		CreateDate DATETIME NOT NULL,
		StartDate DATETIME NOT NULL,
		EndDate DATETIME NOT NULL,
		StatusReservationId INT NOT NULL,
		NumberPeople INT NOT NULL,
		CONSTRAINT FK_Reservation_Client FOREIGN KEY (ClientId) REFERENCES CLIENT(ClientId),
		CONSTRAINT FK_Reservation_RoomCatalog FOREIGN KEY (RoomCatalogId) REFERENCES RoomCatalog(RoomCatalogId),
		CONSTRAINT FK_Reservation_StatusReservation FOREIGN KEY (StatusReservationId) REFERENCES StatusReservation(StatusReservationId)
	)
END
ELSE
BEGIN
    PRINT 'The table Reservation exists, so its script could not be executed';
END



IF OBJECT_ID('dbo.ReservationPayment', 'U') IS NULL
BEGIN
	CREATE TABLE ReservationPayment(
		ReservationPaymentId INT IDENTITY PRIMARY KEY NOT NULL,
		ReservationId INT NOT NULL,
		TotalAmount DECIMAL NOT NULL,
		AmountPaid DECIMAL NOT NULL,
		PaymentMethodId INT NOT NULL,
		PaymentDate DATETIME NOT NULL,
		CreatedDate DATETIME NOT NULL,
		CONSTRAINT FK_ReservationPayment_Reservation FOREIGN KEY (ReservationId) REFERENCES Reservation(ReservationId),
		CONSTRAINT FK_ReservationPayment_PaymentMethod FOREIGN KEY (PaymentMethodId) REFERENCES PaymentMethod(PaymentMethodId),

	)
END
ELSE
BEGIN
    PRINT 'The table ReservationPayment exists, so its script could not be executed';
END


IF OBJECT_ID('dbo.UserHistory', 'U') IS NULL
BEGIN
	CREATE TABLE UserHistory(
		UserHistoryId INT IDENTITY PRIMARY KEY NOT NULL,
		UserId INT NOT NULL,
		OwnerId INT NOT NULL,
		LastValue VARCHAR(250),
		NewValue VARCHAR(250),
		CreateDate DATETIME NOT NULL,
		CONSTRAINT FK_UserHistory FOREIGN KEY (UserId) REFERENCES UserAccount(UserId)
	)
END
ELSE
BEGIN
    PRINT 'The table UserHistory exists, so its script could not be executed';
END


IF OBJECT_ID('dbo.ErrorMessage', 'U') IS NULL
BEGIN
	CREATE TABLE ErrorMessage(
		ErrorMessageId INT PRIMARY KEY NOT NULL,
		Description VARCHAR(100) NOT NULL,
		ErrorName VARCHAR(100) NOT NULL
	)
END
ELSE
BEGIN
    PRINT 'The table ErrorMessage exists, so its script could not be executed';
END
