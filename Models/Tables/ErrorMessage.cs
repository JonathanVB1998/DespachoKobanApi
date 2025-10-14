using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Reservacion.Models.Tables
{
    [Table("ErrorMessage")]
    public partial class ErrorMessage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ErrorMessageId { get; set; }
        public string Description { get; set; }
        public string ErrorName { get; set; }
    }
}