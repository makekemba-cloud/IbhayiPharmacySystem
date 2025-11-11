using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class PharmacyDetails
    {
        public int PharmacyID { get; set; }

        [Required(ErrorMessage = "Pharmacy name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Health Council Registration Number is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "HCRN must be exactly 6 digits.")]
        [StringLength(6)]
        public string HCRN { get; set; }

        [Required(ErrorMessage = "Physical Address is required")]
        public string PhysicalAddress { get; set; }
        
        [Phone(ErrorMessage = "Invalid contact number")]
        [Required(ErrorMessage = "Contact Number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Cellphone Number must be exactly 10 digits.")]
        [StringLength(10)]
        public string ContactNumber { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Url(ErrorMessage = "Invalid website URL")]
        public string WebsiteURL { get; set; }

        [Required(ErrorMessage = "Please select a responsible pharmacist")]
        [Display(Name = "Responsible Pharmacist")]
        public int PharmacistID { get; set; }

    }
}
