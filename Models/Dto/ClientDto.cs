using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Dto
{
    public class ClientDto
    {
        public int ClientId { get; set; }

        public int UserId { get; set; }

        public string Name { get; set; }

        public string LastName { get; set; }

        public string Phone { get; set; }
    }
}