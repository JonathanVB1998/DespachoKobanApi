using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Reservacion.Models.Tables
{

    [Table("Country")]
    public partial class Country
    {
        public Country()
        {
            State = new HashSet<State>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CountryId { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        [Required]
        public bool IsActive { get; set; }
        
        [Required]
        public DateTime CreateDate { get; set; }

        public virtual ICollection<State> State { get; set; }
    }
}