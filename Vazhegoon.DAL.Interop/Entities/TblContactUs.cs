using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblContactUs
    {
        public long Id { get; set; }
        [StringLength(64)]
        public string Name { get; set; }
        [StringLength(32)]
        public string Number { get; set; }
        [StringLength(128)]
        public string Email { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? Date { get; set; }
        public string Description { get; set; }
        public string Answere { get; set; }
    }
}
