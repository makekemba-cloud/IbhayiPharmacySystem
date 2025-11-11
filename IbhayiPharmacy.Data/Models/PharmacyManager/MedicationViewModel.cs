using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class MedicationViewModel
    {
        public int MedicationID { get; set; }

        [Required(ErrorMessage = "Medication Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Schedule is required")]
        public int? Schedule { get; set; }

        [Required(ErrorMessage = "Dosage form is required")]
        public int DosageFormID { get; set; }

        [Required(ErrorMessage = "Supplier is required")]
        public int SupplierID { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Current Price must be greater than 0")]
        public double CurrentPrice { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Re-order level must be greater than 0")]
        public int ReOrderLevel { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity in hand must be greater than 0")]
        public int QuantityInHand { get; set; }

        [Required (ErrorMessage = "Please select an active ingredient")]
        public List<MedicationIngredientVM> Ingredients { get; set; } = new List<MedicationIngredientVM>();
        public List<ActiveIngredientViewModel> ActiveIngredients { get; set; } = new();
    }



}

