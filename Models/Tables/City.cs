using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Reservacion.Models.Tables
{
    [Table("City")]
    public partial class City
    {
        public City()
        {
            Address = new HashSet<Address>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CityId { get; set; }
        
        [Required]
        public int StateId { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        [Required]
        public bool IsActive { get; set; }
        
        [Required]
        public DateTime CreateDate { get; set; }

        public virtual State State { get; set; }
        public virtual ICollection<Address> Address { get; set; }
    }
}