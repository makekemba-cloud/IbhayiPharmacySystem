using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class ViewModelMedicationStock
    {
        public IEnumerable<MedicationDisplayVM> Stocks { get; set; }
        public IEnumerable<PharmacyDetails> Details { get; set; }
        public string SupplierName { get; set; }
        public string SupplierEmail { get; set; }
        public int? SupplierID { get; set; }
        public int? MedicationID { get; set; }

        public List<MedicationOrderLine> SelectedMedications { get; set; } = new List<MedicationOrderLine>();
    }
}
