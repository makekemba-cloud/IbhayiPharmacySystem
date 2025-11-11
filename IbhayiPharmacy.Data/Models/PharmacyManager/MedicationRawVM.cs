using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class MedicationRawVM
    {
        public int MedicationID { get; set; }
        public string MedicationName { get; set; }
        public int Schedule { get; set; }
        public decimal CurrentPrice { get; set; }
        public int ReOrderLevel { get; set; }
        public int QuantityInHand { get; set; }
        public string DosageFormName { get; set; }
        public string SupplierName { get; set; }
        public string SupplierEmail { get; set; }

        public int SupplierID { get; set; }

        // Ingredient details
        public int? MedicationIngredientID { get; set; }
        public int? ActiveIngredientID { get; set; }
        public string ActiveIngredientName { get; set; }
        public string Strength { get; set; }
    }
}
