using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class SelectedMedication
    {
        public int MedicationID { get; set; }
        public int SupplierID { get; set; }      // MUST exist for TVP
        public int QuantityOrdered { get; set; }
        public bool IsSelected { get; set; }
    }

}
