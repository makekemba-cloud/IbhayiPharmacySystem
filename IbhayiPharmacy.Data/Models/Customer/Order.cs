using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.Customer
{
    public class Order
    {
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public int PharmacistID { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public double TotalDue { get; set; }
        public double VAT { get; set; }
    }
}
