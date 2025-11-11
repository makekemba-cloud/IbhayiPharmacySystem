using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class Manager
    {
        public int ManagerID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        public int UserID { get; set; }

        [Required(ErrorMessage = "Surname is required")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; }      

        [Required(ErrorMessage = "Cellphone Number is required.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Cellphone Number must be exactly 10 digits.")]
        [StringLength(10)]
        public string CellPhone { get; set; }

        public string? ProfileImage { get; set; }   

    }
}
