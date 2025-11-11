using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class DosageForm
    {
        public int DosageFormID { get; set; }

        [Required(ErrorMessage = "Field is required")]
        public string? Name { get; set; }
    }
}
