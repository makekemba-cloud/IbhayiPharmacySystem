using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.Pharmacist
{
    public class PrescriptionLine
    {
        public int PrescriptionLineID { get; set; }
        public int PrescriptionID { get; set; }
        public int MedicationID { get; set; }
        public string Dosage { get; set; }
        public string Instructions { get; set; }
        public int? Repeats { get; set; }
        public int? RepeatsLeft { get; set; }
        public string Notes { get; set; }
        public Medication Medication { get; set; }
    }
}
