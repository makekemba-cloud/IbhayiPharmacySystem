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
    public class PharmacistsRepository : IPharmacistsRepository
    {
        private readonly string _connectionString;
        private readonly ISqlDataAccess _db;

        public PharmacistsRepository(IConfiguration configuration, ISqlDataAccess db)
        {
            _connectionString = configuration.GetConnectionString("conn");
            _db = db;
        }
        public async Task<bool> AddPharmacistAsync(Pharmacist pharmacist, string password)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert user
                        var user = new
                        {
                            Username = pharmacist.Email,
                            Password = password,
                            Role = "Pharmacist"
                        };

                        var userId = await connection.ExecuteScalarAsync<int>(
                            "sp_InsertUser",
                            user,
                            commandType: CommandType.StoredProcedure,
                            transaction: transaction);

                        // 2. Insert pharmacist
                        var pharmacistParams = new
                        {
                            pharmacist.Name,
                            pharmacist.Surname,
                            pharmacist.IDNumber,
                            pharmacist.CellphoneNumber,
                            pharmacist.HCRN,
                            pharmacist.Email,
                            UserID = userId
                        };

                        await connection.ExecuteAsync(
                            "sp_AddPharmacist",
                            pharmacistParams,
                            commandType: CommandType.StoredProcedure,
                            transaction: transaction);

                        transaction.Commit();
                        return true;
                    }
                    catch (SqlException ex)
                    {
                  
                        return false;
                    }
                }
            }
        }
        public async Task<bool> UpdatePharmacistAsync(Pharmacist pharmacist)
        {

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var rowsAffected = await connection.ExecuteAsync(
                        "sp_UpdatePharmacist",
                        new
                        {
                            pharmacist.PharmacistID,
                            pharmacist.Name,
                            pharmacist.Surname,
                            pharmacist.IDNumber,
                            pharmacist.CellphoneNumber,
                            pharmacist.HCRN,
                            pharmacist.Email
                        },
                        commandType: CommandType.StoredProcedure);

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
              
        }

        public async Task<bool> DeletePharmacistAsync(int id)
        {
            try
            {
                await _db.SaveData("sp_DeletePharmacist", new { PharmacistID = id });
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<IEnumerable<Pharmacist>> GetAllPharmacistsAsync()
        {
            return await _db.GetData<Pharmacist, dynamic>(
                "sp_GetAllPharmacists", new { });
        }

        public async Task<Pharmacist?> GetPharmacistByIdAsync(int id)
        {
            var result = await _db.GetData<Pharmacist, dynamic>(
                "sp_GetPharmacistById", new { PharmacistID = id });
            return result.FirstOrDefault();
        }
        public async Task<IEnumerable<Pharmacist>> GetPharmacists()
        {
            return await _db.GetData<Pharmacist, dynamic>("spGetPharmacists", new { });
        }
        public async Task<IEnumerable<Pharmacist>> SearchAsync(string searchTerm)
        {
            string spName = "sp_SearchPharmacists";
            var parameters = new { SearchTerm = searchTerm };
            return await _db.GetData<Pharmacist, dynamic>(spName, parameters);
        }
        public async Task<Pharmacist?> GetByPracticeNumber(string practiceNumber)
        {
            IEnumerable<Pharmacist?> result = await _db.GetData<Pharmacist, dynamic>("sp_CheckPharmacistByPracticeNumber", new { HCRN = practiceNumber });
            return result.FirstOrDefault();
        }
        public async Task<Pharmacist?> GetByEmail(string email)
        {
            IEnumerable<Pharmacist?> result = await _db.GetData<Pharmacist, dynamic>("sp_CheckPharmacistByEmail", new { Email = email });
            return result.FirstOrDefault();
        }
        
        public async Task<Pharmacist?> GetByContactNumber(string cellphone)
        {
            IEnumerable<Pharmacist?> result = await _db.GetData<Pharmacist, dynamic>("sp_CheckPharmacistByContact", new { CellphoneNumber = cellphone });
            return result.FirstOrDefault();
        }
        
        public async Task<Pharmacist?> GetByIDNumber(string idNumber)
        {
            IEnumerable<Pharmacist?> result = await _db.GetData<Pharmacist, dynamic>("sp_CheckPharmacistByIDNumber", new { IDNumber = idNumber });
            return result.FirstOrDefault();
        }
        public async Task<IEnumerable<Pharmacist>> GetInactivePharmacistsAsync()
        {
            return await _db.GetData<Pharmacist, dynamic>("sp_GetInactivePharmacists", new { });
        }

        // Search inactive pharmacists
        public async Task<IEnumerable<Pharmacist>> SearchInactivePharmacistsAsync(string searchTerm)
        {
            return await _db.GetData<Pharmacist, dynamic>(
                "sp_SearchInactivePharmacists", new { SearchTerm = searchTerm });
        }

        // Restore pharmacist
        public async Task<bool> RestorePharmacistAsync(int pharmacistID)
        {
            try
            {
                await _db.SaveData("sp_RestorePharmacist", new { PharmacistID = pharmacistID });
                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}
