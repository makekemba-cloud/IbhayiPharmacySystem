using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class MedictionStockViewModel
    {
        public int? MedicationID { get; set; }
        public string? Medication { get; set; }
        public string? SupplierName { get; set; }
        public string? SupplierEmail { get; set; }
        public int? SupplierID { get; set; }
        public int? ReOrderLevel { get; set; }
        public int? QuantityInHand { get; set; }
        public string? Status { get; set; }
    }
}
