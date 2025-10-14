using Reservacion.Models.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Dto
{
    public class CityDto
    {
        public int CityId { get; set; }

        public int StateId { get; set; }

        public string Name { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreateDate { get; set; }
    }
}