using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Tables
{
    [Table("UserAccount")]
    public partial class UserAccount
    {
        public UserAccount()
        {
            Client = new HashSet<Client>();
            UserHistory = new HashSet<UserHistory>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [Required]
        public string Name { get; set; }
        
        [Required]
        public string Email { get; set; }

        [Required]
        public string Paswoord { get; set; }

        [Required]
        public int RolId { get; set; }

        [Required]
        public DateTime CreateDate { get; set; }

        [Required]
        public DateTime UpdateDate { get; set; }

        [Required]
        public int UserStatusId { get; set; }

        [ForeignKey("RolId")]
        public virtual Rol Rol { get; set; }

        [ForeignKey("UserStatusId")]
        public virtual UserStatus UserStatus { get; set; }

        public virtual ICollection<Client> Client { get; set; }
        public virtual ICollection<UserHistory> UserHistory { get; set; }

    }
}