using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class ResetPasswordViewModel
    {
        public string Username { get; set; }

        [Required (ErrorMessage = "Type new password")]
        public string NewPassword { get; set; }
        [Required (ErrorMessage = "Retype new password")]
        public string ConfirmPassword { get; set; }
    }
}
