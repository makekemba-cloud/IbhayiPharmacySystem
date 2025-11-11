using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models.PharmacyManager;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly ISqlDataAccess _db;

        public DoctorRepository(ISqlDataAccess db)
        {
            _db = db;
        }

        public async Task<bool> AddDoctorAsync(Doctor doctor)
        {
            try
            {
                await _db.SaveData("sp_AddDoctor", new { doctor.Name, doctor.Surname, doctor.PracticeNumber, doctor.ContactNumber, doctor.Email });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<IEnumerable<Doctor>> GetAllDoctors()
        {
            string query = "sp_GetDoctors";
            return await _db.GetData<Doctor, dynamic>(query, new { });
        }

        public async Task<Doctor?> GetDoctorByIdAsync(int id)
        {
            var result = await _db.GetData<Doctor, dynamic>("sp_GetDoctorById", new { DoctorID = id });
            return result.FirstOrDefault();
        }

        public async Task<bool> UpdateDoctorAsync(Doctor doctor)
        {
            try
            {
                await _db.SaveData("sp_UpdateDoctor", new 
                { doctor.DoctorID,
                  doctor.Name,
                  doctor.Surname,
                  doctor.PracticeNumber,
                  doctor.ContactNumber,
                  doctor.Email
                });
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteDoctorAsync(int id)
        {
            try
            {
                await _db.SaveData("sp_DeleteDoctor", new { DoctorID = id });
                return true;
            }
            catch
            {
                return false;
            }
        }    
        public async Task<int> CountDoctorsAsync()
        {
            try
            {
                var result = await _db.GetData<int, dynamic>(
                    "sp_CountDoctors",
                    new { }
                );
                return result.FirstOrDefault();
            }
            catch
            {
                return 0;
            }
        }
        public async Task<IEnumerable<Doctor>> SearchAsync(string searchTerm)
        {
            return await _db.GetData<Doctor, dynamic>(
                "sp_SearchDoctors",
                new { SearchTerm = searchTerm });
        }
        public async Task<Doctor?> GetByPracticeNumberAsync(string practiceNumber)
        {
            IEnumerable<Doctor?> result = await _db.GetData<Doctor, dynamic>("sp_CheckExistingDoctorByPracticeNumber", new { PracticeNumber = practiceNumber });
            return result.FirstOrDefault();
        }

        
        public async Task<Doctor?> GetByEmailAsync(string email)
        {
            IEnumerable<Doctor?> result = await _db.GetData<Doctor, dynamic>("sp_CheckExistingDoctorByEmail", new { Email = email });
            return result.FirstOrDefault();
        }

        public async Task<Doctor?> GetByContactNumber(string contactNumber)
        {
            IEnumerable<Doctor?> result = await _db.GetData<Doctor, dynamic>("sp_CheckExistingDoctorByContact", new { ContactNumber = contactNumber });
            return result.FirstOrDefault();
        }
        public async Task<IEnumerable<Doctor>> GetInactiveDoctorsAsync()
        {
            return await _db.GetData<Doctor, dynamic>("sp_GetInactiveDoctors", new { });
        }

        // Search inactive doctors (trimming whitespace)
        public async Task<IEnumerable<Doctor>> SearchInactiveDoctorsAsync(string searchTerm)
        {
            return await _db.GetData<Doctor, dynamic>(
                "sp_SearchInactiveDoctors",
                new { SearchTerm = searchTerm?.Trim() }
            );
        }

        // Restore inactive doctor
        public async Task<bool> RestoreDoctorAsync(int doctorID)
        {
            try
            {
                await _db.SaveData(
                    "sp_RestoreDoctor",
                    new { DoctorID = doctorID }
                );
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }


    }
}
