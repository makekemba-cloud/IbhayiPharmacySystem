using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.Pharmacist
{
    public class Prescription
    {
        public int PrescriptionID { get; set; }
        public DateTime PrescriptionDate { get; set; }
        public byte[] PrescriptionFile { get; set; }
        public int? DoctorID { get; set; }
        public int CustomerID { get; set; }
        public int? PharmacistID { get; set; }
        public string Notes { get; set; }
        public bool IsActive { get; set; }
        public List<PrescriptionLine> Lines { get; set; } = new List<PrescriptionLine>();
    }
}
