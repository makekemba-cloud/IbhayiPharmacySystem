using IbhayiPharmacy.Data.Models.PharmacyManager;

namespace IbhayiPharmacy.Data.Repository
{
    public interface IStockLevelRepository
    {
        Task<IEnumerable<MedicationDisplayVM>> GetAllMedicationsAsync();
    }
}