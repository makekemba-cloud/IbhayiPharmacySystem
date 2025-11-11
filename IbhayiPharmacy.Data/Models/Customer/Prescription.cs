namespace IbhayiPharmacy.Data.Models.Customer
{
    public class Prescription
    {
        public int PrescriptionID { get; set; }
        public int CustomerID { get; set; }
        public string? FilePath { get; set; }
        public int? PharmacistID { get; set; }
        public int? DoctorID { get; set; }
        public bool Dispense { get; set; }
        public string Status { get; set; }
        public DateTime Date { get; set; }
    }
}
