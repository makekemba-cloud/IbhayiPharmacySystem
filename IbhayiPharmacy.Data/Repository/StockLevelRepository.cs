using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models.PharmacyManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
    public class StockLevelRepository : IStockLevelRepository
    {
        private readonly ISqlDataAccess _db;

        public StockLevelRepository(ISqlDataAccess db)
        {
            _db = db;
        }
        public async Task<IEnumerable<MedicationDisplayVM>> GetAllMedicationsAsync()
        {
            var data = await _db.GetData<MedicationRawVM, dynamic>(
                "sp_GetAllMedications", new { });

            var result = data.GroupBy(m => m.MedicationID)
                             .Select(g => new MedicationDisplayVM
                             {
                                 MedicationID = g.Key,
                                 MedicationName = g.First().MedicationName,
                                 Schedule = g.First().Schedule,
                                 CurrentPrice = g.First().CurrentPrice,
                                 ReorderLevel = g.First().ReOrderLevel,
                                 StockOnHand = g.First().QuantityInHand,
                                 DosageFormName = g.First().DosageFormName,
                                 SupplierID = g.First().SupplierID,         
                                 SupplierName = g.First().SupplierName,
                                 SupplierEmail = g.First().SupplierEmail,
                                 Ingredients = g.Where(x => !string.IsNullOrEmpty(x.ActiveIngredientName))
                                                .Select(x => new MedicationIngredientDisplay
                                                {
                                                    MedicationIngredientID = x.MedicationIngredientID ?? 0,
                                                    ActiveIngredientID = x.ActiveIngredientID ?? 0,
                                                    ActiveIngredientName = x.ActiveIngredientName,
                                                    Strength = x.Strength
                                                }).ToList()
                             }).ToList();

            return result;
        }

    }
}
