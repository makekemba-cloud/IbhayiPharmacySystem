using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class MedicationDisplayVM
    {
        public int MedicationID { get; set; }
        public string MedicationName { get; set; }
        public int Schedule { get; set; }
        public string DosageFormName { get; set; }
        public string SupplierName { get; set; }
        public string SupplierEmail { get; set; }
        public int ReorderLevel { get; set; }
        public int StockOnHand { get; set; }
        public decimal CurrentPrice { get; set; }
        public int SupplierID { get; set; }
        public List<MedicationIngredientDisplay> Ingredients { get; set; } = new List<MedicationIngredientDisplay>();
        public string ActiveIngredient { get; set; } // replace List<MedicationIngredientDisplay> for search

    }
}

