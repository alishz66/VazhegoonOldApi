using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblUserToken
    {
        public int ID { get; set; }
        public int UserID { get; set; }
        [Required]
        [StringLength(500)]
        public string Token { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime ExpireTime { get; set; }
        [Required]
        public bool? IsValid { get; set; }
    }
}
