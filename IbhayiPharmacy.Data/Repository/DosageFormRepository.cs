using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models.PharmacyManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
    public class DosageFormRepository : IDosageFormRepository
    {
        private readonly ISqlDataAccess _db;

        public DosageFormRepository(ISqlDataAccess db)
        {
            _db = db;
        }

        public async Task<IEnumerable<DosageForm>> GetAllDosagesAsync()
        {
            return await _db.GetData<DosageForm, dynamic>("sp_GetAllDosageForms", new { });
        }

        public async Task<DosageForm?> GetDosageByIdAsync(int id)
        {
            var result = await _db.GetData<DosageForm, dynamic>("sp_GetDosageFormById", new { DosageFormID = id });
            return result.FirstOrDefault();
        }

        public async Task<bool> AddDosageAsync(DosageForm dosageForm)
        {
            try
            {
                await _db.SaveData("sp_AddDosageForm", new { dosageForm.Name });
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateDosageAsync(DosageForm dosageForm)
        {
            try
            {
                await _db.SaveData("sp_UpdateDosageForm", new { dosageForm.DosageFormID, dosageForm.Name });
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteDosageAsync(int id)
        {
            try
            {
                await _db.SaveData("sp_DeleteDosageForm", new { DosageFormID = id });
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> CountDosageAsync()
        {
            try
            {
                var result = await _db.GetData<int, dynamic>(
                    "sp_CountDosageForms",
                    new { }
                );
                return result.FirstOrDefault();
            }
            catch
            {
                return 0;
            }
        }
        public async Task<IEnumerable<DosageForm>> SearchAsync(string searchTerm)
        {
            return await _db.GetData<DosageForm, dynamic>(
                "sp_SearchDosageForm",
                new { SearchTerm = searchTerm });
        }
        public async Task<DosageForm?> GetByNameAsync(string name)
        {
            IEnumerable<DosageForm?> result = await _db.GetData<DosageForm, dynamic>("sp_CheckExistingDosageForm", new { Name = name });
            return result.FirstOrDefault();
        }
        public async Task<IEnumerable<DosageForm>> GetInActiveDosagesAsync()
        {
            return await _db.GetData<DosageForm, dynamic>(
                "sp_GetInActiveDosageForms",
                new { } 
            );
        }
        // Search inactive dosage forms by a search term
        public async Task<IEnumerable<DosageForm>> SearchInactiveDosageFormsAsync(string searchTerm)
        {
            var parameters = new { SearchTerm = searchTerm };
            return await _db.GetData<DosageForm, dynamic>("sp_SearchInactiveDosageForms", parameters);
        }

        // Get all inactive dosage forms
        public async Task<IEnumerable<DosageForm>> GetInactiveDosageFormsAsync()
        {
            return await _db.GetData<DosageForm, dynamic>("sp_GetInactiveDosageForms", new { });
        }

        // Count inactive dosage forms
        public async Task<int> CountInactiveDosageFormsAsync()
        {
            return await _db.GetData<int, dynamic>("sp_CountInactiveDosageForms", new { }).ContinueWith(t => t.Result.FirstOrDefault());
        }

        // Restore a deleted dosage form
        public async Task RestoreDosageFormAsync(int dosageFormID)
        {
            var parameters = new { DosageFormID = dosageFormID };
            await _db.SaveData("sp_RestoreDosageForm", parameters);
        }

    }
}
