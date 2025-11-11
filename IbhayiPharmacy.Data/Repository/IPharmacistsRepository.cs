using IbhayiPharmacy.Data.Models.PharmacyManager;

namespace IbhayiPharmacy.Data.Repository
{
    public interface IPharmacistsRepository
    {
        Task<bool> AddPharmacistAsync(Pharmacist pharmacist, string password);
        Task<bool> UpdatePharmacistAsync(Pharmacist pharmacist);
        Task<bool> DeletePharmacistAsync(int id);
        Task<IEnumerable<Pharmacist>> GetAllPharmacistsAsync();
        Task<Pharmacist?> GetPharmacistByIdAsync(int id);
        Task<IEnumerable<Pharmacist>> GetPharmacists();
        Task<IEnumerable<Pharmacist>> SearchAsync(string searchTerm);
        Task<Pharmacist?> GetByPracticeNumber(string practiceNumber);
        Task<Pharmacist?> GetByEmail(string email);
        Task<Pharmacist?> GetByContactNumber(string cellphone);
        Task<Pharmacist?> GetByIDNumber(string idNumber);
        Task<bool> RestorePharmacistAsync(int pharmacistID);
        Task<IEnumerable<Pharmacist>> SearchInactivePharmacistsAsync(string searchTerm);
        Task<IEnumerable<Pharmacist>> GetInactivePharmacistsAsync();

    }
}