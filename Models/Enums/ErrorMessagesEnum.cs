using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Enums
{
    public class ErrorMessagesEnum
    {
        public enum ErrorMessageValues
        {
            [System.ComponentModel.Description("Usuario Incorrecto")]
            IncorrectUser,

            [System.ComponentModel.Description("Fechas Incorrectas")]
            IncorrectDateTime,

            [System.ComponentModel.Description("Cliente Incorrecto")]
            IncorrectClient,

            [System.ComponentModel.Description("Huespedes sin seleccionar")]
            IncorrectHuesped,

            [System.ComponentModel.Description("Limite a Cancelar")]
            CancelReservation,

            [System.ComponentModel.Description("Reservacion Ocupada")]
            ReservationTaken
        }
    }
}