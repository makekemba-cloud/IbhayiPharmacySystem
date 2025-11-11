using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; } // Email
        public string Password { get; set; }
        public string Role { get; set; }
    }
}
