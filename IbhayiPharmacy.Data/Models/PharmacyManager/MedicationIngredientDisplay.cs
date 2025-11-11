using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class MedicationIngredientDisplay
    {
        public int MedicationIngredientID { get; set; }
        public int ActiveIngredientID { get; set; }
        public string ActiveIngredientName { get; set; }
        public string Strength { get; set; }
    }
}
