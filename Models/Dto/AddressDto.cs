using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Dto
{
    public class AddressDto
    {
        public int AddressId { get; set; }

        public int ClientId { get; set; }

        public string Street { get; set; }

        public string NumberInt { get; set; }

        public string NumberExt { get; set; }

        public string ZipCode { get; set; }

        public int CityId { get; set; }
    }
}