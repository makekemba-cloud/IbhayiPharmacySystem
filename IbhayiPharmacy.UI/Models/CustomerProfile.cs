//namespace Web_demo_2025.Models
//{
//    public class CustomerProfile
//    {
//    }
//}

using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Channels;
using System.ComponentModel;
using IbhayiPharmacy.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace IbhayiPharmacy.Models
{
    public class CustomerProfile
    {
        public int CustomerProfileId { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string IDNumber { get; set; }

        [Phone]
        public string Cellphone { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        public string UserID { get; set; }

        // Navigation
        public ICollection<CustomerAllergy> CustomerAllergies { get; set; }
    }



}

