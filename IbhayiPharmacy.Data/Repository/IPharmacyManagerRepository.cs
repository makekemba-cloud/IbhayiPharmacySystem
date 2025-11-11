using IbhayiPharmacy.Data.Models.PharmacyManager;

namespace IbhayiPharmacy.Data.Repository
{
    public interface IPharmacyManagerRepository
    {
        Task<IEnumerable<NewOrder>> CreateOrders(MedicationOrder order);
        Task<IEnumerable<StockOrderViewModel>> GetAllStockOrders();
        Task<IEnumerable<StockOrderViewModel>> GetStockOrderById(int orderId);
        Task UpdateOrderStatusAsync(int stockOrderId, string status);
        Task<IEnumerable<MedicationStockReport>> GetMedicationStockReportAsync(string groupBy);
        Task<Staff> GetStaffByUsernameAsync(string name);
        Task<IEnumerable<StockOrderViewModel>> SearchStockOrdersAsync(string searchTerm);
        Task<Manager?> GetManagerByUserIdAsync(int userId);
        Task<bool> UpdateManagerProfileAsync(Manager manager);
        Task UpdateUserPasswordAsync(int userId, string newPassword);
        Task<bool> VerifyUserPasswordAsync(int userId, string password);
        Task<DashboardStats> GetDashboardStats();
        Task<bool> UserExistsAsync(string email);

    }
}