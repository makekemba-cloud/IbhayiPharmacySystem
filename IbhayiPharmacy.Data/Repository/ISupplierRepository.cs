using IbhayiPharmacy.Data.Models.PharmacyManager;

namespace IbhayiPharmacy.Data.Repository
{
    public interface ISupplierRepository
    {
        Task<IEnumerable<Supplier>> GetAllAsync();
        Task<Supplier?> GetByIdAsync(int id);
        Task<bool> AddAsync(Supplier supplier);
        Task<bool> UpdateAsync(Supplier supplier);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Supplier>> SearchAsync(string searchTerm);
        Task<int> CountSuppliersAsync();
        Task<Supplier?> GetExistingNameAsync(string name);
        Task<Supplier?> GetExistingEmailAsync(string email);
        Task RestoreSupplierAsync(int supplierID);
        Task<IEnumerable<Supplier>> SearchInactiveSuppliersAsync(string searchTerm);
        Task<IEnumerable<Supplier>> GetInactiveSuppliersAsync();


    }
}