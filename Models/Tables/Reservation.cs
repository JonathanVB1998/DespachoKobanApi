using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Tables
{
    [Table("Reservation")]
    public partial class Reservation
    {
        public Reservation()
        {
            ReservationPayment = new HashSet<ReservationPayment>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReservationId { get; set; }
        
        public int? ClientId { get; set; }
        
        public int? GuestClientId { get; set; }
        
        [Required]
        public int RoomCatalogId { get; set; }
        
        [Required]
        public DateTime CreateDate { get; set; }
        
        [Required]
        public DateTime StartDate { get; set; }
        
        [Required]
        public DateTime EndDate { get; set; }
        
        [Required]
        public int StatusReservationId { get; set; }
        
        [Required]
        public int NumberPeople { get; set; }

        public virtual Client Client { get; set; }
        public virtual RoomCatalog RoomCatalog { get; set; }

        public virtual ICollection<ReservationPayment> ReservationPayment { get; set; }


    }
}