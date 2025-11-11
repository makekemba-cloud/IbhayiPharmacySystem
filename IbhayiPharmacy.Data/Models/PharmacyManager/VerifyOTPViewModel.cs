using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class VerifyOTPViewModel
    {
        public string Username { get; set; }
        public string OTPCode { get; set; }
        public string NewPassword { get; set; }
    }
}
