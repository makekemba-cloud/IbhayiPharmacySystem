using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.Customer
{
    public class UnprocessedPrescription
    {
        public int UnprocessedPrescriptionID { get; set; }
        public int CustomerID { get; set; }
        public string? FilePath { get; set; }
        public bool Dispense { get; set; }
    }
}
