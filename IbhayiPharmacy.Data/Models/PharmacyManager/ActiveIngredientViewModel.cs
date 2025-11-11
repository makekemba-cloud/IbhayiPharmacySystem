using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class ActiveIngredientViewModel
    {
        public int ActiveIngredientID { get; set; }
        public string IngredientName { get; set; } = string.Empty;
        public decimal Strength { get; set; }
        public string Unit { get; set; } = string.Empty;
    }
}
