using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels.MemberViewModels
{
    internal class HealthRecordViewModel
    {
        [Required(ErrorMessage ="Height Is Required")]
        [Range(0.1 , 300 , ErrorMessage ="Heright Must Be Between 0.1 To 300 Cm")]
        public decimal Height { get; set; }

        [Required(ErrorMessage = "Weight Is Required")]
        [Range(0.1, 500, ErrorMessage = "Weight Must Be Between 0.1 To 300 Cm")]
        public decimal Weight { get; set; }

        [Required(ErrorMessage = "Blood Type Is Required")]
        [StringLength(3 , ErrorMessage ="Blood Type Must Be 3 Char Or Less")]
        public string BloodType { get; set; } = null!;


        public string? Note { get; set; }
    }
}
