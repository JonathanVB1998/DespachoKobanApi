using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Tables
{
    [Table("RecordKoban")]
    public partial class RecordKoban
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RecordId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public string NameGamer { get; set; }

        [Required]
        public int Point {  get; set; }
        
        [Required]
        public DateTime time { get; set; }
        public virtual UserKoban UserKoban { get; set; }

    }
}