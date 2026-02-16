using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblSetting
    {
        [Key]
        [StringLength(64)]
        public string Title { get; set; }
        [Required]
        [Column(TypeName = "ntext")]
        public string Value { get; set; }
        public long id { get; set; }
    }
}
