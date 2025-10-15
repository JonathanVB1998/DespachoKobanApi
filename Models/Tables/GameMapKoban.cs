using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Tables
{
    [Table("GameMapKoban")]
    public partial class GameMapKoban
    {
        public GameMapKoban()
        {
            GameLevelMovement = new HashSet<GameLevelMovement>();
            GameLevelComplete = new HashSet<GameLevelComplete>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int GameMapId { get; set; }

        [Required]
        public int LevelId { get; set; }

        [Required]
        public string Map {  get; set; }

        [Required]
        public bool IsActive { get; set; }
        public virtual LevelKoban LevelKoban { get; set; }
        public virtual ICollection<GameLevelMovement> GameLevelMovement { get; set; }
        public virtual ICollection<GameLevelComplete> GameLevelComplete { get; set; }


    }
}