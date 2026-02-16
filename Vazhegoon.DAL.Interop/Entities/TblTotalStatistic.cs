using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblTotalStatistic
    {
        public int ID { get; set; }
        [StringLength(50)]
        public string OSName { get; set; }
        public int? OSCount { get; set; }
        [StringLength(50)]
        public string BrowserName { get; set; }
        public int? BrowserCount { get; set; }
        [StringLength(50)]
        public string DayOfWeek { get; set; }
        [StringLength(50)]
        public string DayOfWeekP { get; set; }
        public int? DayOfWeekCount { get; set; }
        public int? Month { get; set; }
        public int? MonthCount { get; set; }
        public int? Hour { get; set; }
        public int? HourCount { get; set; }
    }
}
