using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class StockOrderViewModel
    {
        public int StockOrderID { get; set; }
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string Status { get; set; }
        public int StockOrderLineID { get; set; }
        public int MedicationID { get; set; }
        public string MedicationName { get; set; }
        public int QuantityOrdered { get; set; }
        public decimal UnitCost { get; set; }

        public string PharmacistName { get; set; }
        public string ContactPerson { get; set; }
        public string Email { get; set; }
        public string BusinessEmail { get; set; }
        public string Contact { get; set; }
        public string StaffPhonenumber { get; set; }
    }
}
