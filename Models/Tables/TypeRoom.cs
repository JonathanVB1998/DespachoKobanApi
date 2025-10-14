using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Tables
{
    [Table("TypeRoom")]
    public partial class TypeRoom
    {
        public TypeRoom()
        {
            RoomCatalog = new HashSet<RoomCatalog>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int TypeRoomId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        public DateTime CreateDate { get; set; }

        public virtual ICollection<RoomCatalog> RoomCatalog { get; set; }
    }
}