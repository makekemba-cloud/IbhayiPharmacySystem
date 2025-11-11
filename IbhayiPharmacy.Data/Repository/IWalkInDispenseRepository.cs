using IbhayiPharmacy.Data.Models.Pharmacist;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
    public interface IWalkInDispenseRepository
    {
        Task<DispensingResultModel> ProcessWalkInDispenseAsync(WalkInDispenseModel model);
        Task<List<DoctorModel>> GetDoctorsAsync();
        Task<List<CustomerModel>> GetExistingCustomersAsync();
        Task<List<MedicationModel>> GetAvailableMedicationsAsync();
        Task<int?> GetPharmacistIdByUserId(int userId);
        Task<byte[]> ConvertFileToBytesAsync(Microsoft.AspNetCore.Http.IFormFile file);
        Task<IEnumerable<CustomerRepeatHistory>> GetCustomerRepeatHistoryAsync(int customerId);
    }
}
