using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.Pharmacist
{
    public class PrescriptionManagementModel
    {
        public PrescriptionManagementModel()
        {
            Medications = new List<PrescriptionLineModel>();
            Allergies = new List<AllergyModel>();
        }

        // Prescription Header
        public int PrescriptionID { get; set; }
        public DateTime PrescriptionDate { get; set; }
        public string Status { get; set; }
        public string PrescriptionFile { get; set; }

        // Doctor
        public int DoctorID { get; set; }
        public string DoctorName { get; set; }

        // Patient
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string IDNumber { get; set; }
        public string Email { get; set; }
        public string Cellphone { get; set; }

        // Order info
        public decimal TotalDue { get; set; }

        // Medications
        // New: comma-separated names for quick listing
        public string MedicationNames { get; set; } = string.Empty;

        // Keep detailed lines if you need them on the details popup
        public List<PrescriptionLineModel> Medications { get; set; } = new List<PrescriptionLineModel>();

        public List<AllergyModel> Allergies { get; set; } = new List<AllergyModel>();
        public bool HasAllergyConflict { get; set; }
    }


    public class PrescriptionLineModel
    {
        public int PrescriptionLineID { get; set; }
        public int MedicationID { get; set; }
        public string MedicationName { get; set; }
        public int Quantity { get; set; }
        public string Instruction { get; set; }
        public int Repeat { get; set; }
        public int RepeatLeft { get; set; }
    }

    public class AllergyModel
    {
        public int ActiveIngredientID { get; set; }
        public string ActiveIngredientName { get; set; }
    }
}
