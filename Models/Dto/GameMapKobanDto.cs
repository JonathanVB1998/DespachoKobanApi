using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Dto
{
    public class GameMapKobanDto
    {
        public int GameMapId { get; set; }
        public int LevelId { get; set; }
        public string Map { get; set; }
        public bool IsActive { get; set; }
    }
}