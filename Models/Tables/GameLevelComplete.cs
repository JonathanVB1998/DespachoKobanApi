using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Tables
{
    [Table("GameLevelComplete")]
    public partial class GameLevelComplete
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GameLevelCompleteId {  get; set; }

        [Required]
        public int UserId {  get; set; }

        [Required]
        public int GameMapId {  get; set; }

        [Required]
        public TimeSpan TimeFinish {  get; set; }
        
        [Required]
        public int Score { get; set; }
        public virtual GameMapKoban GameMapKoban { get; set; }
        public virtual UserKoban UserKoban { get; set; }
    }
}