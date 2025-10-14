use ReservationManagement
INSERT INTO ErrorMessage(ErrorMessageId,Description,ErrorName)
VALUES	(1,'Credenciales Incorrectas', 'Usuario Incorrecto'),
		(2,'Las fechas de Inicio y Fin son incorrectas', 'Fechas Incorrectas'),
		(3,'False seleccionar Cliente', 'Cliente Incorrecto'),
		(4,'False seleccionar numero de huespedes', 'Huespedes sin seleccionar'),
		(5,'No puede Cancelar la reservacion, debe ser dos dias de anticipacion', 'Limite a Cancelar'),
		(6,'No se puede reservar, hay una reservacion agendada en esa fecha', 'Reservacion Ocupada')
