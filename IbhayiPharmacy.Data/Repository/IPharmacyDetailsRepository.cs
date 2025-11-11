using IbhayiPharmacy.Data.Models.PharmacyManager;

namespace IbhayiPharmacy.Data.Repository
{
    public interface IPharmacyDetailsRepository
    {
        Task<bool> AddPharmacyAsync(PharmacyDetails pharmacy);
        Task<bool> UpdatePharmacyDetails(PharmacyDetails details);
        Task<bool> DeletePharmacyAsync(int id);
        Task<IEnumerable<PharmacyDetails>> GetAllPharmacyAsync();
        Task<PharmacyDetails?> GetPharmacyByIdAsync(int id);

    }
}