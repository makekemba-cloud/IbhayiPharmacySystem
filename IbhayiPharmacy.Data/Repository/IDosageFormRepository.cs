using IbhayiPharmacy.Data.Models.PharmacyManager;

namespace IbhayiPharmacy.Data.Repository
{
    public interface IDosageFormRepository
    {
        Task<IEnumerable<DosageForm>> GetAllDosagesAsync();
        Task<DosageForm?> GetDosageByIdAsync(int id);
        Task<bool> AddDosageAsync(DosageForm dosageForm);
        Task<bool> UpdateDosageAsync(DosageForm dosageForm);
        Task<bool> DeleteDosageAsync(int id);
        Task<int> CountDosageAsync();
        Task<IEnumerable<DosageForm>> SearchAsync(string searchTerm);
        Task<DosageForm?> GetByNameAsync(string name);
        Task<IEnumerable<DosageForm>> GetInActiveDosagesAsync();
        Task<IEnumerable<DosageForm>> SearchInactiveDosageFormsAsync(string searchTerm);
        Task<IEnumerable<DosageForm>> GetInactiveDosageFormsAsync();
        Task<int> CountInactiveDosageFormsAsync();
        Task RestoreDosageFormAsync(int dosageFormID);
    }
}