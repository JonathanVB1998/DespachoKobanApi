using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Request
{
    public class ReservationRequest
    {
        public int reservationId {  get; set; } 
        public int clientId {  get; set; } 
        public int roomCatalogId {  get; set; } 
        public DateTime? startDate {  get; set; } 
        public DateTime? endDate {  get; set; } 
        public int numberPeople {  get; set; } 

    }
}