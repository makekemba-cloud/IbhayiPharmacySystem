using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
    public class UnprocessedPrescriptionRepository : IUnprocessedPrescriptionRepository
    {
        private readonly ISqlDataAccess _db;

        public UnprocessedPrescriptionRepository(ISqlDataAccess db)
        {
            _db = db;
        }

        public async Task<bool> AddPrescription(Prescription prescription)
        {
            try
            {
                await _db.SaveData(
                    "Customer.sp_AddUnprocessedPrescription",
                    new
                    {
                        prescription.CustomerID,
                        ScriptPDF = prescription.FilePath, // match SP exactly
                        prescription.Dispense
                    }
                );

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding prescription: {ex.Message}");
                throw; // keep for debugging
            }
        }


        public async Task<bool> DeletePrescription(int prescriptionID)
        {
            try
            {
                await _db.SaveData<dynamic>(
                    "Customer.sp_DeletePrescription",
                    new { PrescriptionID = prescriptionID }
                );
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting prescription: {ex.Message}");
                return false;
            }
        }

        public async Task<IEnumerable<Prescription>> GetAllByCustomerID(int customerID)
        {
            try
            {
                return await _db.GetData<Prescription, dynamic>(
                    "Customer.sp_GetPrescriptionsByCustomerId",
                    new { customerID }
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching prescriptions: {ex.Message}");
                return Enumerable.Empty<Prescription>();
            }
        }

        public async Task<Prescription?> GetPrescriptionByID(int prescriptionID)
        {
            try
            {
                var prescriptions = await _db.GetData<Prescription, dynamic>(
                    "Customer.sp_GetPrescriptionByID",
                    new { prescriptionID }
                );

                return prescriptions.FirstOrDefault();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching prescription by ID: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> UpdatePrescription(Prescription prescription)
        {
            try
            {
                await _db.SaveData<dynamic>(
                    "Customer.sp_UpdatePrescription",
                    new
                    {
                        prescription.PrescriptionID,
                        prescription.Status,
                        PrescriptionFile = prescription.FilePath  // <--- currently passing FilePath
                    }
                );

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating prescription: {ex.Message}");
                return false;
            }
        }
        public async Task<Prescription?> GetPrescriptionByUnprocessedID(int unprocessedID)
        {
            try
            {
                // Assuming you have a stored procedure to get by UnprocessedPrescriptionID
                var prescriptions = await _db.GetData<Prescription, dynamic>(
                    "Customer.sp_GetPrescriptionByUnprocessedID",
                    new { UnprocessedPrescriptionID = unprocessedID }
                );

                return prescriptions.FirstOrDefault();
            }
            catch
            {
                return null;
            }
        }


    }
}
