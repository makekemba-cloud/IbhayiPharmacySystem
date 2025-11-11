using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.Pharmacist
{
    public class Medication
    {
        public int MedicationID { get; set; }
        public string Name { get; set; }
        public int Schedule { get; set; }
        public decimal CurrentPrice { get; set; }
        public int ReOrderLevel { get; set; }
        public int QuantityInHand { get; set; }
        public bool IsActive { get; set; }
    }
}
