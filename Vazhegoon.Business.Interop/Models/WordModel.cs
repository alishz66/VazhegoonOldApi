using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Vazhegoon.Business.Interop.Models
{
    public class WordModel
    {
        public int ID { get; set; }
        [Required]
        [StringLength(7)]
        public string Word { get; set; }
        public byte? Length { get; set; }
        public int ChooseCount { get; set; }
    }
}
