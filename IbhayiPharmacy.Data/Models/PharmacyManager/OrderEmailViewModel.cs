using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class OrderEmailViewModel
    {
        public string SupplierName { get; set; }
        public string SupplierEmail { get; set; }
        public string OrderNumber { get; set; }
        public string Medication { get; set; }
        public string QtyOrder { get; set; }
    }
}
