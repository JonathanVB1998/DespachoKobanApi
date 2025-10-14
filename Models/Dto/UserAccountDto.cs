using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Dto
{
    public class UserAccountDto
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Paswoord { get; set; }
        public int RolId { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public int UserStatusId { get; set; }
    }
}