using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Net;
using System.Web;

namespace Reservacion.Models.Tables
{
    [Table("LevelKoban")]
    public partial class LevelKoban
    {
        public LevelKoban()
        {
            GameMapKoban = new HashSet<GameMapKoban>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LevelId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        public DateTime CreateDate { get; set; }
        public virtual ICollection<GameMapKoban> GameMapKoban { get; set; }

    }
}