using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class Doctor
    {
        public int DoctorID { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Practice Number is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Practice Number must be exactly 6 digits.")]
        [StringLength(6)]
        public string PracticeNumber { get; set; }

        [Required(ErrorMessage = "Cellphone Number is required.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Cellphone Number must be exactly 10 digits.")]
        [StringLength(10)]
        public string ContactNumber { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; }

    }
}
