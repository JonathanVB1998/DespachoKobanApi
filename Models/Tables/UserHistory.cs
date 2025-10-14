using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Tables
{
    [Table("UserHistory")]
    public partial class UserHistory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserHistoryId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int OwnerId { get; set; }

        [Required]
        public string LastValue { get; set; }

        [Required]
        public string NewValue { get; set; }

        [Required]
        public DateTime CreateDate { get; set; }
        public virtual UserAccount UserAccount { get; set; }
    }
}