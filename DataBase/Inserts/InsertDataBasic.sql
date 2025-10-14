IF OBJECT_ID('dbo.Rol', 'U') IS NOT NULL
BEGIN
	INSERT INTO Rol(RolId, Name, IsActive, CreateDate)
	VALUES (1,'Administrador',1,GETDATE()),
	       (2,'Cliente',1,GETDATE())
END
ELSE
BEGIN
    PRINT 'The table Rol not exists, so its script could not be executed';
END


IF OBJECT_ID('dbo.UserStatus', 'U') IS NOT NULL
BEGIN
	INSERT INTO UserStatus(UserStatusId, Name, IsActive, CreateDate)
	VALUES (1,'Activo',1,GETDATE()),
	       (2,'Eliminado',1,GETDATE())
END
ELSE
BEGIN
    PRINT 'The table UserStatus not exists, so its script could not be executed';
END


IF OBJECT_ID('dbo.TypeRoom', 'U') IS NOT NULL
BEGIN
	INSERT INTO TypeRoom(TypeRoomId, Name, IsActive, CreateDate)
	VALUES (1,'Habitación individual',1,GETDATE()),
	       (2,'Habitación doble',1,GETDATE()),
		   (3,'Suite',1,GETDATE())
END
ELSE
BEGIN
    PRINT 'The table TypeRoom not exists, so its script could not be executed';
END


IF OBJECT_ID('dbo.PaymentMethod', 'U') IS NOT NULL
BEGIN
	INSERT INTO PaymentMethod(PaymentMethodId, Name, IsActive, CreateDate)
	VALUES (1,'Contado',1,GETDATE()),
	       (2,'Credito',1,GETDATE())
END
ELSE
BEGIN
    PRINT 'The table PaymentMethod not exists, so its script could not be executed';
END

IF OBJECT_ID('dbo.StatusReservation', 'U') IS NOT NULL
BEGIN
	INSERT INTO StatusReservation (StatusReservationId, Name, IsActive, CreateDate)
	VALUES (1, 'Pendiente', 1, GETDATE()),
		   (2, 'Confirmada', 1, GETDATE()),
		   (3, 'En espera', 1, GETDATE()),
		   (4, 'Registrado', 1, GETDATE()),
		   (5, 'Salido', 1, GETDATE()),
		   (6, 'Cancelada', 1, GETDATE()),
		   (7, 'No se presentó', 1, GETDATE()),
		   (8, 'Expirada', 1, GETDATE());
END	
ELSE
BEGIN
    PRINT 'The table StatusReservation not exists, so its script could not be executed';
END

IF OBJECT_ID('dbo.Country', 'U') IS NOT NULL
BEGIN
	INSERT INTO Country (CountryId, Name, IsActive, CreateDate)
	VALUES (1, 'Mexico', 1, GETDATE())
END	
ELSE
BEGIN
    PRINT 'The table Country not exists, so its script could not be executed';
END

IF OBJECT_ID('dbo.State', 'U') IS NOT NULL
BEGIN
	INSERT INTO State (StateId, CountryId, Name, IsActive, CreateDate)
	VALUES
		(1, 1, 'Aguascalientes', 1, GETDATE()),
		(2, 1, 'Baja California', 1, GETDATE()),
		(3, 1, 'Baja California Sur', 1, GETDATE()),
		(4, 1, 'Campeche', 1, GETDATE()),
		(5, 1, 'Chiapas', 1, GETDATE()),
		(6, 1, 'Chihuahua', 1, GETDATE()),
		(7, 1, 'Ciudad de México', 1, GETDATE()),
		(8, 1, 'Coahuila', 1, GETDATE()),
		(9, 1, 'Colima', 1, GETDATE()),
		(10, 1, 'Durango', 1, GETDATE()),
		(11, 1, 'Estado de México', 1, GETDATE()),
		(12, 1, 'Guanajuato', 1, GETDATE()),
		(13, 1, 'Guerrero', 1, GETDATE()),
		(14, 1, 'Hidalgo', 1, GETDATE()),
		(15, 1, 'Jalisco', 1, GETDATE()),
		(16, 1, 'Michoacán', 1, GETDATE()),
		(17, 1, 'Morelos', 1, GETDATE()),
		(18, 1, 'Nayarit', 1, GETDATE()),
		(19, 1, 'Nuevo León', 1, GETDATE()),
		(20, 1, 'Oaxaca', 1, GETDATE()),
		(21, 1, 'Puebla', 1, GETDATE()),
		(22, 1, 'Querétaro', 1, GETDATE()),
		(23, 1, 'Quintana Roo', 1, GETDATE()),
		(24, 1, 'San Luis Potosí', 1, GETDATE()),
		(25, 1, 'Sinaloa', 1, GETDATE()),
		(26, 1, 'Sonora', 1, GETDATE()),
		(27, 1, 'Tabasco', 1, GETDATE()),
		(28, 1, 'Tamaulipas', 1, GETDATE()),
		(29, 1, 'Tlaxcala', 1, GETDATE()),
		(30, 1, 'Veracruz', 1, GETDATE()),
		(31, 1, 'Yucatán', 1, GETDATE()),
		(32, 1, 'Zacatecas', 1, GETDATE());
END	
ELSE
BEGIN
    PRINT 'The table State not exists, so its script could not be executed';
END


IF OBJECT_ID('dbo.city', 'U') IS NOT NULL
BEGIN
	INSERT INTO City (CityId, StateId, Name, IsActive, CreateDate)
	VALUES
		-- Aguascalientes (StateId = 1)
		(1, 1, 'Aguascalientes', 1, GETDATE()),
		(2, 1, 'Jesús María', 1, GETDATE()),
		(3, 1, 'Calvillo', 1, GETDATE()),

		-- Baja California (StateId = 2)
		(4, 2, 'Tijuana', 1, GETDATE()),
		(5, 2, 'Mexicali', 1, GETDATE()),
		(6, 2, 'Ensenada', 1, GETDATE()),

		-- Baja California Sur (StateId = 3)
		(7, 3, 'La Paz', 1, GETDATE()),
		(8, 3, 'Los Cabos', 1, GETDATE()),
		(9, 3, 'Comondú', 1, GETDATE()),

		-- Campeche (StateId = 4)
		(10, 4, 'Campeche', 1, GETDATE()),
		(11, 4, 'Ciudad del Carmen', 1, GETDATE()),

		-- Chiapas (StateId = 5)
		(12, 5, 'Tuxtla Gutiérrez', 1, GETDATE()),
		(13, 5, 'San Cristóbal de las Casas', 1, GETDATE()),
		(14, 5, 'Tapachula', 1, GETDATE()),

		-- Chihuahua (StateId = 6)
		(15, 6, 'Chihuahua', 1, GETDATE()),
		(16, 6, 'Ciudad Juárez', 1, GETDATE()),
		(17, 6, 'Delicias', 1, GETDATE()),

		-- Ciudad de México (StateId = 7)
		(18, 7, 'Álvaro Obregón', 1, GETDATE()),
		(19, 7, 'Coyoacán', 1, GETDATE()),
		(20, 7, 'Iztapalapa', 1, GETDATE()),

		-- Coahuila (StateId = 8)
		(21, 8, 'Saltillo', 1, GETDATE()),
		(22, 8, 'Torreón', 1, GETDATE()),
		(23, 8, 'Monclova', 1, GETDATE()),

		-- Colima (StateId = 9)
		(24, 9, 'Colima', 1, GETDATE()),
		(25, 9, 'Manzanillo', 1, GETDATE()),

		-- Durango (StateId = 10)
		(26, 10, 'Durango', 1, GETDATE()),
		(27, 10, 'Gómez Palacio', 1, GETDATE()),

		-- Estado de México (StateId = 11)
		(28, 11, 'Toluca', 1, GETDATE()),
		(29, 11, 'Ecatepec', 1, GETDATE()),
		(30, 11, 'Naucalpan', 1, GETDATE()),

		-- Guanajuato (StateId = 12)
		(31, 12, 'León', 1, GETDATE()),
		(32, 12, 'Guanajuato', 1, GETDATE()),
		(33, 12, 'Irapuato', 1, GETDATE()),

		-- Guerrero (StateId = 13)
		(34, 13, 'Acapulco', 1, GETDATE()),
		(35, 13, 'Chilpancingo', 1, GETDATE()),

		-- Hidalgo (StateId = 14)
		(36, 14, 'Pachuca', 1, GETDATE()),
		(37, 14, 'Tulancingo', 1, GETDATE()),

		-- Jalisco (StateId = 15)
		(38, 15, 'Guadalajara', 1, GETDATE()),
		(39, 15, 'Zapopan', 1, GETDATE()),
		(40, 15, 'Tlaquepaque', 1, GETDATE()),

		-- Michoacán (StateId = 16)
		(41, 16, 'Morelia', 1, GETDATE()),
		(42, 16, 'Uruapan', 1, GETDATE()),

		-- Morelos (StateId = 17)
		(43, 17, 'Cuernavaca', 1, GETDATE()),
		(44, 17, 'Jiutepec', 1, GETDATE()),

		-- Nayarit (StateId = 18)
		(45, 18, 'Tepic', 1, GETDATE()),
		(46, 18, 'Bahía de Banderas', 1, GETDATE()),

		-- Nuevo León (StateId = 19)
		(47, 19, 'Monterrey', 1, GETDATE()),
		(48, 19, 'Guadalupe', 1, GETDATE()),
		(49, 19, 'San Nicolás de los Garza', 1, GETDATE()),
		(50, 19, 'Apodaca', 1, GETDATE()),
		(51, 19, 'Santa Catarina', 1, GETDATE()),

		-- Oaxaca (StateId = 20)
		(52, 20, 'Oaxaca de Juárez', 1, GETDATE()),
		(53, 20, 'Santa Cruz Xoxocotlán', 1, GETDATE()),

		-- Puebla (StateId = 21)
		(54, 21, 'Puebla', 1, GETDATE()),
		(55, 21, 'Tehuacán', 1, GETDATE()),

		-- Querétaro (StateId = 22)
		(56, 22, 'Querétaro', 1, GETDATE()),
		(57, 22, 'San Juan del Río', 1, GETDATE()),

		-- Quintana Roo (StateId = 23)
		(58, 23, 'Cancún', 1, GETDATE()),
		(59, 23, 'Chetumal', 1, GETDATE()),

		-- San Luis Potosí (StateId = 24)
		(60, 24, 'San Luis Potosí', 1, GETDATE()),
		(61, 24, 'Ciudad Valles', 1, GETDATE()),

		-- Sinaloa (StateId = 25)
		(62, 25, 'Culiacán', 1, GETDATE()),
		(63, 25, 'Mazatlán', 1, GETDATE()),

		-- Sonora (StateId = 26)
		(64, 26, 'Hermosillo', 1, GETDATE()),
		(65, 26, 'Ciudad Obregón', 1, GETDATE()),

		-- Tabasco (StateId = 27)
		(66, 27, 'Villahermosa', 1, GETDATE()),

		-- Tamaulipas (StateId = 28)
		(67, 28, 'Tampico', 1, GETDATE()),
		(68, 28, 'Reynosa', 1, GETDATE()),

		-- Tlaxcala (StateId = 29)
		(69, 29, 'Tlaxcala', 1, GETDATE()),

		-- Veracruz (StateId = 30)
		(70, 30, 'Veracruz', 1, GETDATE()),
		(71, 30, 'Xalapa', 1, GETDATE()),

		-- Yucatán (StateId = 31)
		(72, 31, 'Mérida', 1, GETDATE()),
		(73, 31, 'Valladolid', 1, GETDATE()),

		-- Zacatecas (StateId = 32)
		(74, 32, 'Zacatecas', 1, GETDATE()),
		(75, 32, 'Fresnillo', 1, GETDATE());
END	
ELSE
BEGIN
    PRINT 'The table City not exists, so its script could not be executed';
END