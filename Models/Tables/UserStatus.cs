using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Tables
{
    [Table("UserStatus")]
    public partial class UserStatus
    {
        public UserStatus()
        {
            UserAccount = new HashSet<UserAccount>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int UserStatusId { get; set; }
        
        [Required]
        public string Name { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        public DateTime CreateDate { get; set; }

        public virtual ICollection<UserAccount> UserAccount { get; set; }


    }
}