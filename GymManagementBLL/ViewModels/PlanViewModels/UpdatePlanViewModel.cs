using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels.PlanViewModels
{
    internal class UpdatePlanViewModel
    {
        [Required(ErrorMessage ="Plan Name Is Required")]
        [StringLength(50 , ErrorMessage ="Plan Name Must Be less Than 51 char")]
        public string PlanName { get; set; } = null!;

        [Required(ErrorMessage = "Plan Description  Is Required")]
        [StringLength(200,MinimumLength =5, ErrorMessage = "Plan Description  Must Be Between 5 and 200 char")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Plan DurationDays  Is Required")]
        [Range(1,365, ErrorMessage = "Plan DurationDays  Must Be Between 1 and 365 char")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Plan Price Is Required")]
        [Range(0.1, 10000, ErrorMessage = "Plan Price  Must Be Between 0.1 and 10000 char")]
        public Decimal Price { get; set; }
       
    }
}
