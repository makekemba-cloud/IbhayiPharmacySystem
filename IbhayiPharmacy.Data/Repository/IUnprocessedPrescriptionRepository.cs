using IbhayiPharmacy.Data.Models.Customer;

namespace IbhayiPharmacy.Data.Repository
{
    public interface IUnprocessedPrescriptionRepository
    {
        Task<bool> AddPrescription(Prescription prescription);
        Task<bool> UpdatePrescription(Prescription prescription);
        Task<bool> DeletePrescription(int prescriptionID);
        Task<IEnumerable<Prescription>> GetAllByCustomerID(int customerID);
        Task<Prescription> GetPrescriptionByID(int prescriptionID);

        // ✅ New methods for file-path approach
        Task<Prescription?> GetPrescriptionByUnprocessedID(int unprocessedPrescriptionID);
        //Task<bool> AddPrescription(Prescription prescription);
        //Task<bool> UpdatePrescription(Prescription prescription);
    }
}