using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class MedicationIngredientVM
    {
        [Required(ErrorMessage = "Please select an active ingredient")]
        public int ActiveIngredientID { get; set; }

        [Required(ErrorMessage = "Strength is required")]
        public string Strength { get; set; }
        public int MedicationIngredientID { get; set; }
        public string? ActiveIngredientName { get; set; }
    }
}
