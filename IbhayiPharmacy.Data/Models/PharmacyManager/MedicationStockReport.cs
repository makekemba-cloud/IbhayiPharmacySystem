using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class MedicationStockReport
    {
        public string GroupName { get; set; }
        public string Medication { get; set; }
        public int ReOrderLevel { get; set; }
        public int QuantityInHand { get; set; }
    }
}
