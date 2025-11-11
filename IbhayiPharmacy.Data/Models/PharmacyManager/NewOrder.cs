using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class NewOrder
    {
        public string OrderNumber { get; set; }
        public string SupplierName { get; set; }
        public string SupplierEmail { get; set; }
        public string Medication { get; set; }
        public int QtyOrder { get; set; }
        public DataTable Medications { get; set; }
        public int Supplier { get; internal set; }
        public DateTime Date { get; internal set; }
        public string Status { get; internal set; }
        public int SupplierID { get; internal set; }
    }
}
