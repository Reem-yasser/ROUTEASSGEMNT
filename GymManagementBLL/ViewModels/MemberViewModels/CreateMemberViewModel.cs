using GYMMANGMENTDAL.Entities;
using GYMMANGMENTDAL.Entities.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels.MemberViewModels
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage ="Profile Photo Is Required")]
        [Display(Name="Profile Photo")]
        public IFormFile PhotoFile { get; set; } = null!;


        [Required(ErrorMessage ="Name Is Required")]
        [StringLength(50,MinimumLength = 2, ErrorMessage ="Name Must Be Between 2 And 50 Char")]
        //^ start $ end  [] group of letter allowed \s means space are allowed + means we han have one or more of the expression if i change + to * means zero or more  
        [RegularExpression(@"^[a-zA-Z\s]+$",ErrorMessage ="Name Can Contain only Letters And Spaces")]  
        public string Name { get; set; } = null!;

        [Required(ErrorMessage ="Email Is Required")]
        [EmailAddress(ErrorMessage ="Invaild Email Format")] //VALIDATION
        [DataType(DataType.EmailAddress)] // UI HINT
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Email Must Be Between 5 And 100 Char")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Phone Is Required")]
        [Phone(ErrorMessage ="Invaild Phone Format")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$" , ErrorMessage ="Phone Number Must Be Vaild Egyption PhoneNumber")]
        [DataType(DataType.PhoneNumber)] 
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "Date Of Birth Is Required")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender Is Required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = " BuildingNumber Is Required")]
        [Range(1,9000 , ErrorMessage ="Building Number Must Be Between 1 to 9000")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = " Street Is Required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Street Must Be Between 2 And 50 Char")]
        public string Street { get; set; } = null!;

        [Required(ErrorMessage = " City Is Required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "City Must Be Between 2 And 50 Char")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City Can Contain only Letters And Spaces")]
        public string City { get; set; } = null!;

        [Required(ErrorMessage ="Health Record Is Required")]
        public HealthRecordViewModel HealthRecordViewModel { get; set; } = null!;
    }
}
