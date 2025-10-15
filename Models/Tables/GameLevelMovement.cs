using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Tables
{
    [Table("GameLevelMovement")]
    public partial class GameLevelMovement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GameLevelMovementId { get; set; }

        [Required]
        public int GameMapId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int Movement { get; set; }

        [Required]
        public DateTime CreateDate { get; set; }

        public virtual GameMapKoban GameMapKoban { get; set; }
        public virtual UserKoban UserKoban { get; set; }

    }
}