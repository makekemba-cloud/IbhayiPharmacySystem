using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.Customer.ViewModels
{
    public class OrderViewModel
    {
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public int PharmacistID { get; set; }
        public string PharmacistName { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public double TotalDue { get; set; }
        public double VAT { get; set; }
        public IEnumerable<OrderLineViewModel> OrderItems { get; set; } = new List<OrderLineViewModel>();
    }

    public class OrderLineViewModel
    {
        public int OrderLineID { get; set; }
        public int OrderID { get; set; }
        public int PrescriptionLineID { get; set; }
        public int MedicationID { get; set; }
        public string MedicationName { get; set; }
        public float MedicationPrice { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
        public double TotalPrice { get; set; }
    }
}
