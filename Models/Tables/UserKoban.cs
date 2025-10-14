using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Tables
{
    [Table("UserKoban")]
    public partial class UserKoban
    {
        public UserKoban()
        {
            RecordKoban = new HashSet<RecordKoban>();
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }
        
        [Required]
        public string Name { get; set; }

        [Required]
        public bool IsActive { get; set; }
        
        [Required]
        public DateTime CreateDate { get; set; }
        public virtual ICollection<RecordKoban> RecordKoban { get; set; }


    }
}