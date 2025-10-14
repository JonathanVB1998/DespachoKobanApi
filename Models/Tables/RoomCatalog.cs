using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Tables
{
    [Table("RoomCatalog")]
    public partial class RoomCatalog
    {
        public RoomCatalog()
        {
            Reservation = new HashSet<Reservation>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RoomCatalogId { get; set; }

        [Required]
        public string Number { get; set; }

        [Required]
        public int TypeRoomId { get; set; }

        [Required]
        public int NumberPeople { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        public string Description { get; set; }

        [ForeignKey("TypeRoomId")]
        public virtual TypeRoom TypeRoom { get; set; }

        public virtual ICollection<Reservation> Reservation { get; set; }
    }
}