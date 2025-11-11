using IbhayiPharmacy.Data.Models.PharmacyManager;

namespace IbhayiPharmacy.Data.Repository
{
    public interface IActiveIngredientRepository
    {
        Task<IEnumerable<ActiveIngredient>> GetAllAsync();
        Task<IEnumerable<ActiveIngredient>> GetInactiveActiveIngredientsAsync();
        Task<ActiveIngredient?> GetByIdAsync(int id);
        Task<bool> AddAsync(ActiveIngredient ingredient);
        Task<bool> UpdateAsync(ActiveIngredient ingredient);
        Task<bool> DeleteAsync(int id);
        Task<int> CountAsync();
        Task<IEnumerable<ActiveIngredient>> SearchAsync(string searchTerm);
        Task<ActiveIngredient?> GetByNameAsync(string name);
        Task<IEnumerable<ActiveIngredient>> SearchInactiveIngredientsAsync(string searchTerm);
        Task<int> CountInactiveIngredientsAsync();
        Task<bool> RestoreAsync(int activeIngredientID);
    }
}