using Dapper;
using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models.PharmacyManager;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
    public class MedicationRepository : IMedicationRepository
    {
        private readonly ISqlDataAccess _db;
        private readonly string _connectionString;

        public MedicationRepository(ISqlDataAccess db, IConfiguration configuration)
        {
            _db = db;
            _connectionString = configuration.GetConnectionString("conn");
        }
        //public async Task<IEnumerable<MedicationViewModel>> GetAllMedicationsAsync()
        //{
        //    return await _db.GetData<MedicationViewModel, dynamic>(
        //        "spMedication_GetAll", new { });
        //}

        public async Task<int> AddMedicationAsync(MedicationViewModel model)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var medicationId = await conn.ExecuteScalarAsync<int>(
                "sp_AddMedication",
                new
                {
                    model.Name,
                    model.Schedule,
                    model.SupplierID,
                    model.DosageFormID,
                    model.CurrentPrice,
                    model.QuantityInHand,
                    model.ReOrderLevel
                },
                commandType: CommandType.StoredProcedure
            );

            return medicationId;
        }

        public async Task AddMedicationIngredientsAsync(int medicationId, List<MedicationIngredientVM> ingredients)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            foreach (var ingredient in ingredients)
            {
                await conn.ExecuteAsync(
                    "sp_AddMedicationIngredient",
                    new
                    {
                        MedicationID = medicationId,
                        ActiveIngredientID = ingredient.ActiveIngredientID,
                        Strength = ingredient.Strength
                    },
                    commandType: CommandType.StoredProcedure
                );
            }
        }
        public async Task<IEnumerable<DosageForm>> GetDosageFormsAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<DosageForm>("SELECT DosageFormID, Name FROM tblDosageForm ORDER BY Name");
        }

        public async Task<IEnumerable<Supplier>> GetSuppliersAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<Supplier>("SELECT SupplierID, Name FROM tblSupplier ORDER BY Name");
        }

        public async Task<IEnumerable<ActiveIngredient>> GetActiveIngredientsAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<ActiveIngredient>("SELECT ActiveIngredientID, Name FROM tblActiveIngredient ORDER BY Name");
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
                                 SupplierName = g.First().SupplierName,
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
        public async Task<IEnumerable<MedicationDisplayVM>> SearchMedications(string searchTerm)
        {
            var parameters = new { SearchTerm = searchTerm };

            return await _db.GetData<MedicationDisplayVM, dynamic>(
                "sp_MedicationSearch",
                parameters
            );
        }
        public async Task<MedicationViewModel?> GetMedicationByIdAsync(int medicationId)
        {
            using var conn = new SqlConnection(_connectionString);
            var result = await conn.QueryFirstOrDefaultAsync<MedicationViewModel>(
                "sp_GetMedicationById",
                new { MedicationID = medicationId },
                commandType: CommandType.StoredProcedure
            );
            return result;
        }
        public async Task<decimal> GetCurrentPriceById(int medicationId)
        {
            string sp = "sp_GetMedicationPrice";
            var result = await _db.GetData<decimal, dynamic>(sp, new { MedicationID = medicationId }, "conn");
            return result.FirstOrDefault();
        }





        public async Task UpdateMedicationWithIngredientsAsync(MedicationViewModel model)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            // 1️⃣ Update main medication
            await conn.ExecuteAsync(
                "spMedication_Update",
                new
                {
                    model.MedicationID,
                    model.Name,
                    model.Schedule,
                    model.SupplierID,
                    model.DosageFormID,
                    model.CurrentPrice,
                    model.QuantityInHand,
                    model.ReOrderLevel
                },
                commandType: CommandType.StoredProcedure
            );

            // 2️⃣ Update or insert ingredients
            foreach (var ingredient in model.Ingredients)
            {
                if (ingredient.MedicationIngredientID > 0)
                {
                    // Existing ingredient → update
                    await conn.ExecuteAsync(
                        "sp_UpdateMedicationIngredient",
                        new
                        {
                            ingredient.MedicationIngredientID,
                            ingredient.ActiveIngredientID,
                            ingredient.Strength
                        },
                        commandType: CommandType.StoredProcedure
                    );
                }
                else
                {
                    // New ingredient → insert
                    await conn.ExecuteAsync(
                        "sp_AddMedicationIngredient",
                        new
                        {
                            MedicationID = model.MedicationID,
                            ingredient.ActiveIngredientID,
                            ingredient.Strength
                        },
                        commandType: CommandType.StoredProcedure
                    );
                }
            }
        }

        public async Task<List<MedicationIngredientVM>> GetIngredientsByMedicationIdAsync(int medicationId)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var ingredients = await conn.QueryAsync<MedicationIngredientVM>(
                "sp_GetMedicationIngredientsByMedicationId",
                new { MedicationID = medicationId },
                commandType: CommandType.StoredProcedure
            );

            return ingredients.ToList();
        }
        public async Task SoftDeleteMedicationAsync(int medicationId)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            await conn.ExecuteAsync(
                "sp_DeleteMedication",
                new { MedicationID = medicationId },
                commandType: CommandType.StoredProcedure
            );
        }
        public async Task<IEnumerable<MedicationDisplayVM>> SearchInactiveMedicationsAsync(string searchTerm)
        {
            var parameters = new { SearchTerm = searchTerm?.Trim() };
            return await _db.GetData<MedicationDisplayVM, dynamic>(
                "sp_SearchInactiveMedications", parameters);
        }

        public async Task<IEnumerable<MedicationDisplayVM>> GetInactiveMedicationsAsync()
        {
            return await _db.GetData<MedicationDisplayVM, dynamic>(
                "sp_GetInactiveMedications", new { });
        }

        public async Task<bool> RestoreMedicationAsync(int medicationID)
        {
            var parameters = new { MedicationID = medicationID };
            await _db.SaveData("sp_RestoreMedication", parameters);
            return true;
        }

        public async Task<MedicationDisplayVM?> GetByMedicationName(string name)
        {
            IEnumerable<MedicationDisplayVM?> result = await _db.GetData<MedicationDisplayVM, dynamic>("sp_CheckDuplicateMedication", new { Name = name });
            return result.FirstOrDefault();
        }

        //edit medication
        public async Task UpdateMedicationAsync(MedicationViewModel model)
        {
            var parameters = new
            {
                model.MedicationID,
                model.Name,
                model.Schedule,
                model.DosageFormID,
                model.SupplierID,
                model.CurrentPrice,
                model.QuantityInHand,
                model.ReOrderLevel
            };

            await _db.SaveData("sp_UpdateMedication", parameters);
        }

        public async Task UpdateMedicationIngredientsAsync(int medicationId, List<MedicationIngredientVM> ingredients)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using var tran = conn.BeginTransaction();

            try
            {
                // 1️⃣ Get existing ingredients from DB
                var existing = await conn.QueryAsync<MedicationIngredientVM>(
                    "sp_GetMedicationIngredientsByMedicationId",
                    new { MedicationID = medicationId },
                    transaction: tran,
                    commandType: CommandType.StoredProcedure
                );

                // 2️⃣ Delete removed ingredients
                var toDelete = existing.Where(e => !ingredients.Any(i => i.MedicationIngredientID == e.MedicationIngredientID))
                                       .Select(e => e.MedicationIngredientID)
                                       .ToList();

                foreach (var id in toDelete)
                {
                    await _db.SaveData("sp_DeleteMedicationIngredients", new { MedicationIngredientID = id });
                }

                // 3️⃣ Insert or update remaining ingredients
                foreach (var ingredient in ingredients)
                {
                    if (ingredient.MedicationIngredientID == 0)
                    {
                        // New ingredient → insert
                        await conn.ExecuteAsync(
                            "sp_AddMedicationIngredient",
                            new
                            {
                                MedicationID = medicationId,
                                ingredient.ActiveIngredientID,
                                ingredient.Strength
                            },
                            transaction: tran,
                            commandType: CommandType.StoredProcedure
                        );
                    }
                    else
                    {
                        // Existing ingredient → update
                        await conn.ExecuteAsync(
                            "sp_UpdateMedicationIngredient",
                            new
                            {
                                ingredient.MedicationIngredientID,
                                ingredient.ActiveIngredientID, // ✅ include this
                                ingredient.Strength
                            },
                            transaction: tran,
                            commandType: CommandType.StoredProcedure
                        );
                    }
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }


    }





}

