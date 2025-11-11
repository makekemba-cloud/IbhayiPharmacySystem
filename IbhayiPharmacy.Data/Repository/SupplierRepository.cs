using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models.PharmacyManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly ISqlDataAccess _db;

        public SupplierRepository(ISqlDataAccess db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Supplier>> GetAllAsync()
        {
            return await _db.GetData<Supplier, dynamic>("sp_GetAllSuppliers", new { });
        }

        public async Task<Supplier?> GetByIdAsync(int id)
        {
            var result = await _db.GetData<Supplier, dynamic>("sp_GetSupplierById", new { SupplierID = id });
            return result.FirstOrDefault();
        }

        public async Task<bool> AddAsync(Supplier supplier)
        {
            try
            {
                await _db.SaveData("sp_AddSupplier", new
                {
                    supplier.Name,
                    supplier.ContactPersonName,
                    supplier.Surname,
                    supplier.Email
                });
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Supplier supplier)
        {
            try
            {
                await _db.SaveData("sp_UpdateSupplier", new
                {
                    supplier.SupplierID,
                    supplier.Name,
                    supplier.ContactPersonName,
                    supplier.Surname,
                    supplier.Email
                });
                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                await _db.SaveData("sp_DeleteSupplier", new { SupplierID = id });
                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<int> CountSuppliersAsync()
        {               

            try
            {
                var result = await _db.GetData<int, dynamic>(
                   "sp_CountSuppliers", new {}
                );
                return result.FirstOrDefault();
            }
            catch
            {
                return 0;
            }

        }
        public async Task<IEnumerable<Supplier>> SearchAsync(string searchTerm)
        {
            return await _db.GetData<Supplier, dynamic>(
                "sp_SearchSupplier",
                new { SearchTerm = searchTerm });
        }
        public async Task<Supplier?> GetExistingNameAsync(string name)
        {
            IEnumerable<Supplier?> result = await _db.GetData<Supplier, dynamic>("sp_CheckExistingSupplierName", new { Name = name});
            return result.FirstOrDefault();
        }
        public async Task<Supplier?> GetExistingEmailAsync(string email)
        {
            IEnumerable<Supplier?> result = await _db.GetData<Supplier, dynamic>("sp_CheckExistingSupplierEmail", new { Email = email });
            return result.FirstOrDefault();
        }
        public Task<IEnumerable<Supplier>> GetInactiveSuppliersAsync()
        {
            return _db.GetData<Supplier, dynamic>("sp_GetInactiveSuppliers", new { });
        }

        public Task<IEnumerable<Supplier>> SearchInactiveSuppliersAsync(string searchTerm)
        {
            var parameters = new { SearchTerm = searchTerm };
            return _db.GetData<Supplier, dynamic>("sp_SearchInactiveSuppliers", parameters);
        }

        public Task RestoreSupplierAsync(int supplierID)
        {
            var parameters = new { SupplierID = supplierID };
            return _db.SaveData("sp_RestoreSupplier", parameters);
        }
    }
}
