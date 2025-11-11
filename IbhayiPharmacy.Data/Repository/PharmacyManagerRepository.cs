using Dapper;
using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models.PharmacyManager;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace IbhayiPharmacy.Data.Repository
{
    public class PharmacyManagerRepository : IPharmacyManagerRepository
    {
        private readonly ISqlDataAccess _db;
        private readonly IMedicationRepository _medRepo;

        public PharmacyManagerRepository(ISqlDataAccess db, IMedicationRepository medRepo)
        {
            _db = db;
           _medRepo = medRepo;
        }
        public async Task<IEnumerable<NewOrder>> CreateOrders(MedicationOrder order)
        {
            string spName = "sp_InsertMedicationOrder";

            // Create DataTable matching your SQL TVP
            var medicationsTable = new DataTable();
            medicationsTable.Columns.Add("MedicationID", typeof(int));
            medicationsTable.Columns.Add("QuantityOrdered", typeof(int));
            medicationsTable.Columns.Add("UnitCost", typeof(decimal));

            // Add all selected medication lines to DataTable
            foreach (var line in order.SelectedMedications)
            {
                // Fetch CurrentPrice from your medication repository
                decimal unitCost = await _medRepo.GetCurrentPriceById(line.MedicationID);

                medicationsTable.Rows.Add(
                    line.MedicationID,
                    line.QuantityOrdered,
                    unitCost
                );
            }

            // Prepare parameters for stored procedure
            var parameters = new DynamicParameters();
            parameters.Add("@SupplierID", order.SupplierID);
            parameters.Add("@Status", "Ordered");
            parameters.Add("@OrderDate", DateTime.Now);
            parameters.Add("@Medications", medicationsTable.AsTableValuedParameter("MedicationOrderTable"));

            try
            {
                // Save the order
                await _db.SaveData(spName, parameters, "conn");

                // Retrieve the newly created order(s) from a separate SP
                var getOrderParams = new { SupplierID = order.SupplierID };
                IEnumerable<NewOrder> results = await _db.GetData<NewOrder, dynamic>("sp_NewOrder", getOrderParams, "conn");

                return results;
            }
            catch (Exception ex)
            {
                // Optional: log the exception
                Console.WriteLine(ex.Message);
                return new List<NewOrder>();
            }
        }

        public async Task<ViewModelMedicationStock> GetSupplierName(string name)
        {
            string spName = "sp_GetSupplierName";
            var parameters = new { SupplierName = name };

            var (supplierIds, medications) = await _db.GetMultipleData<int, MedicationDisplayVM, dynamic>(spName, parameters);

            return new ViewModelMedicationStock
            {
                Stocks = medications
            };
        }

        public async Task<IEnumerable<StockOrderViewModel>> GetAllStockOrders()
        {
            var result = await _db.GetData<StockOrderViewModel, dynamic>(
                "sp_GetAllStockOrder",
                new { } // No parameters
            );
            return result;
        }
        public async Task<IEnumerable<StockOrderViewModel>> GetStockOrderById(int orderId)
        {
            var result = await _db.GetData<StockOrderViewModel, dynamic>(
                "sp_GetStockOrderById",
                new { StockOrderID = orderId });

            return result;
        }
        public async Task UpdateOrderStatusAsync(int stockOrderId, string status)
        {
            await _db.SaveData<dynamic>(
                "sp_UpdateOrderStatus",
                new { StockOrderID = stockOrderId, Status = status }
            );
        }
        public async Task<IEnumerable<MedicationStockReport>> GetMedicationStockReportAsync(string groupBy)
        {
            string spName = "spMedicationStockReport_Get";
            var parameters = new { GroupBy = groupBy };

            IEnumerable<MedicationStockReport> pdf = await _db.GetData<MedicationStockReport, dynamic>(spName, parameters);
            return pdf;
        }

        public async Task<Staff> GetStaffByUsernameAsync(string name)
        {
            string spName = "sp_GetStaffByUsername";
            var parameters = new { Username = name };

            // Assuming _db is your SqlDataAccess instance
            var result = await _db.GetData<Staff, dynamic>(spName, parameters);

            // Return the first or default user (or null if none found)
            return result.FirstOrDefault();
        }
        public async Task<IEnumerable<StockOrderViewModel>> SearchStockOrdersAsync(string searchTerm)
        {
            string spName = "sp_SearchStockOrders";
            var parameters = new { SearchTerm = searchTerm };
            return await _db.GetData<StockOrderViewModel, dynamic>(spName, parameters);
        }

        public async Task<Manager?> GetManagerByUserIdAsync(int userId)
        {
            string spName = "sp_GetManagerByUserId";
            var parameters = new { UserID = userId };

            var result = await _db.GetData<Manager, dynamic>(spName, parameters);
            return result.FirstOrDefault();
        }
        public async Task<bool> UpdateManagerProfileAsync(Manager manager)
        {
            try
            {
                string spName = "sp_UpdateManagerProfile";
                await _db.SaveData(spName, new
                {
                    manager.UserID,
                    FirstName = manager.Name,
                    LastName = manager.Surname,
                    Email = manager.Email,
                    CellphoneNumber = manager.CellPhone,
                    ProfileImage = manager.ProfileImage
                });

                return true;
            }
            catch
            {
                // Optional: log the exception somewhere
                return false;
            }
        }
        public async Task UpdateUserPasswordAsync(int userId, string newPassword)
        {
            var parameters = new { UserID = userId, Password = newPassword };
            await _db.SaveData("sp_UpdateManagerPassword", parameters);
        }
        public async Task<bool> VerifyUserPasswordAsync(int userId, string password)
        {
            var parameters = new { UserID = userId, Password = password };
            var result = await _db.GetData<int, dynamic>("sp_VerifyUserPassword", parameters);
            return result.FirstOrDefault() == 1;
        }
        public async Task<DashboardStats> GetDashboardStats()
        {
            var result = await _db.GetData<DashboardStats, dynamic>("sp_GetDashboardStats", new { });
            return result.FirstOrDefault() ?? new DashboardStats();
        }

        public async Task<bool> UserExistsAsync(string email)
        {
            var result = await _db.GetData<int, dynamic>("sp_UserEmailExists", new { Email = email });
            return result.FirstOrDefault() > 0;
        }





    }
}
