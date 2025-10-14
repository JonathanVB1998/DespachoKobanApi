using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Tables
{
    [Table("Address")]
    public partial class Address
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AddressId { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        public string Street { get; set; }

        [Required]
        public string NumberInt { get; set; }

        [Required]
        public string NumberExt { get; set; }

        [Required]
        public string ZipCode { get; set; }

        [Required]
        public int CityId { get; set; }

        public virtual Client Client { get; set; }
        public virtual City City { get; set; }
    }
}