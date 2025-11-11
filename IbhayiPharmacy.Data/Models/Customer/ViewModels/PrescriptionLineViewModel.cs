using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.Customer.ViewModels
{
    public class PrescriptionLineViewModel
    {
        public int PrescriptionLineID { get; set; }
        public int PrescriptionID { get; set; }
        public int MedicationID { get; set; }
        public string MedicationName { get; set; }
        public float MedicationPrice { get; set; }
        public string Instructions { get; set; }
        public int Repeat { get; set; }
        public int RepeatLeft { get; set; }
    }
}
