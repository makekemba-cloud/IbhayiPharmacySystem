using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public  class Pharmacist
    {
        public int PharmacistID { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }

        [Required(ErrorMessage = "ID Number is required.")]
        [RegularExpression(@"^\d{13}$", ErrorMessage = "ID Number must be exactly 13 digits.")]
        [StringLength(13)]
        public string IDNumber { get; set; }
        [Required(ErrorMessage = "Cellphone Number is required.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Cellphone Number must be exactly 10 digits.")]
        [StringLength(10)]
        public string CellphoneNumber { get; set; }

        [Required(ErrorMessage = "Health Council Registration Number is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "HCRN must be exactly 6 digits.")]
        [StringLength(6)]
        public string HCRN { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; }
        public int UserID { get; set; }
    }
}
