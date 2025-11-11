using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models.PharmacyManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
    public class ActiveIngredientRepository : IActiveIngredientRepository
    {
        private readonly ISqlDataAccess _db;

        public ActiveIngredientRepository(ISqlDataAccess db)
        {
            _db = db;
        }

        public async Task<IEnumerable<ActiveIngredient>> GetAllAsync()
        {
            return await _db.GetData<ActiveIngredient, dynamic>("sp_GetAllActiveIngredients", new { });
        }
        public async Task<IEnumerable<ActiveIngredient>> GetInactiveActiveIngredientsAsync()
        {
            string spName = "sp_GetInactiveActiveIngredients";
            return await _db.GetData<ActiveIngredient, dynamic>(spName, new { });
        }
        public async Task<ActiveIngredient?> GetByIdAsync(int id)
        {
            IEnumerable<ActiveIngredient?> result = await _db.GetData<ActiveIngredient, dynamic>("sp_GetActiveIngredientById", new { ActiveIngredientID = id });
            return result.FirstOrDefault();
        }

        public async Task<bool> AddAsync(ActiveIngredient ingredient)
        {
            try
            {
                await _db.SaveData("sp_AddActiveIngredient", new
                { 
                    ingredient.Name 
                });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            
        }

        public async Task<bool> UpdateAsync(ActiveIngredient ingredient)
        {
            try
            {
                await _db.SaveData("sp_UpdateActiveIngredient", new 
                {
                    ingredient.ActiveIngredientID,
                    ingredient.Name 
                });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                await _db.SaveData("sp_DeleteActiveIngredient", new 
                { 
                    ActiveIngredientID = id
                });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            
        }

        public async Task<int> CountAsync()
        {
            try
            {
                var result = await _db.GetData<int, dynamic>(
                    "sp_CountActiveIngredients",
                    new { }
                );
                return result.FirstOrDefault();
            }
            catch
            {
                return 0;
            }
        }
        public async Task<IEnumerable<ActiveIngredient>> SearchAsync(string searchTerm)
        {
            return await _db.GetData<ActiveIngredient, dynamic>(
                "sp_SearchActiveIngredient",
                new { SearchTerm = searchTerm });
        }
        public async Task<ActiveIngredient?> GetByNameAsync(string name)
        {
            IEnumerable<ActiveIngredient?> result = await _db.GetData<ActiveIngredient, dynamic>("sp_CheckExistingActiveIngredient", new {Name = name});
            return result.FirstOrDefault();           
        }
        public async Task<IEnumerable<ActiveIngredient>> SearchInactiveIngredientsAsync(string searchTerm)
        {
            try
            {
                var parameters = new { SearchTerm = searchTerm };
                return await _db.GetData<ActiveIngredient, dynamic>(
                    "sp_SearchInactiveIngredients",
                    parameters
                );
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while searching inactive ingredients.", ex);
            }
        }

        public async Task<int> CountInactiveIngredientsAsync()
        {
            try
            {
                var result = await _db.GetData<dynamic, dynamic>(
                    "sp_CountInactiveIngredients",
                    new { }
                );

                // Extract the count value
                return result.Select(r => (int)r.InactiveIngredientCount).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while counting inactive ingredients.", ex);
            }
        }
        public async Task<bool> RestoreAsync(int activeIngredientID)
        {
            var parameters = new { ActiveIngredientID = activeIngredientID };
            try
            {
                await _db.SaveData("sp_RestoreInactiveIngredient", parameters, "conn");
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
