using IbhayiPharmacy.Data.Models.PharmacyManager;

namespace IbhayiPharmacy.Data.Repository
{
    public interface IMedicationRepository
    {
      
        Task<int> AddMedicationAsync(MedicationViewModel model);
        Task AddMedicationIngredientsAsync(int medicationId, List<MedicationIngredientVM> ingredients);
        
        Task<IEnumerable<MedicationDisplayVM>> GetAllMedicationsAsync();

        Task<IEnumerable<DosageForm>> GetDosageFormsAsync();
        Task<IEnumerable<Supplier>> GetSuppliersAsync();
        Task<IEnumerable<ActiveIngredient>> GetActiveIngredientsAsync();
        Task<IEnumerable<MedicationDisplayVM>> SearchMedications(string searchTerm);
        Task<MedicationViewModel?> GetMedicationByIdAsync(int medicationId);
        Task UpdateMedicationWithIngredientsAsync(MedicationViewModel model);
        Task<List<MedicationIngredientVM>> GetIngredientsByMedicationIdAsync(int medicationId);
        Task SoftDeleteMedicationAsync(int medicationId);
        Task<decimal> GetCurrentPriceById(int medicationId);
        Task<IEnumerable<MedicationDisplayVM>> SearchInactiveMedicationsAsync(string searchTerm);
        Task<IEnumerable<MedicationDisplayVM>> GetInactiveMedicationsAsync();
        Task<bool> RestoreMedicationAsync(int medicationID);
        Task<MedicationDisplayVM?> GetByMedicationName(string name);
        Task UpdateMedicationAsync(MedicationViewModel model);
        Task UpdateMedicationIngredientsAsync(int medicationId, List<MedicationIngredientVM> ingredients);
    }
}