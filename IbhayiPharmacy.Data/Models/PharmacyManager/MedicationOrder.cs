using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class MedicationOrder
    {
        [Required]
        public int SupplierID { get; set; }
        public List<SelectedMedication> SelectedMedications { get; set; } = new List<SelectedMedication>();
    }
}
