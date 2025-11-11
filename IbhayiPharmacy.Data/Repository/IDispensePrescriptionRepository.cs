using IbhayiPharmacy.Data.Models.Pharmacist;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
    public interface IDispensePrescriptionRepository
    {
        Task<IEnumerable<PendingPrescriptionModel>> GetPendingPrescriptionsAsync();
        Task<PrescriptionManagementSPModel> GetPrescriptionDetailsAsync(int prescriptionID);
        Task<IEnumerable<DoctorsModel>> GetDoctorsAsync();
        Task<IEnumerable<MedicationDispensingModel>>GetAvailableMedicationsAsync();

        Task<int> DispensePrescriptionAsync(
         int prescriptionID,
         int customerID,
         bool isExistingDoctor,
         int? doctorID,
         string doctorName,
         string doctorSurname,
         string practiceNumber,
         string contactNumber,
         string email,
         int pharmacistID,
         string medicationsXml,
         decimal vat,
         decimal totalDue);

    }
}