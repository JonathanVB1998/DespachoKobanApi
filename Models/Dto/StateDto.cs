using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Dto
{
    public class StateDto
    {
        public int StateId { get; set; }

        public int CountryId { get; set; }

        public string Name { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreateDate { get; set; }
    }
}