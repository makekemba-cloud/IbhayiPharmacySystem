using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models.PharmacyManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
    public class PharmacyDetailsRepository : IPharmacyDetailsRepository
    {
        private readonly ISqlDataAccess _db;

        public PharmacyDetailsRepository(ISqlDataAccess db)
        {
            _db = db;
        }
        public async Task<bool> AddPharmacyAsync(PharmacyDetails pharmacy)
        {
            try
            {
                await _db.SaveData("sp_AddPharmacyDetails", new
                {
                    pharmacy.Name,
                    pharmacy.HCRN,
                    pharmacy.PhysicalAddress,
                    pharmacy.ContactNumber,
                    pharmacy.Email,
                    pharmacy.WebsiteURL,
                    pharmacy.PharmacistID
                });
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
      
        public async Task<bool> UpdatePharmacyDetails(PharmacyDetails details)
        {
            try
            {
                await _db.SaveData("sp_UpdatePharmacyDetails", new
                {
                    details.PharmacyID,
                    details.Name,
                    details.HCRN,
                    details.ContactNumber,
                    details.Email,
                    details.WebsiteURL,
                    details.PhysicalAddress,
                    details.PharmacistID
                });
                return true;

            }
            catch (Exception)
            {
                return false;
            }
            
        }

        public async Task<bool> DeletePharmacyAsync(int id)
        {
            try
            {
                await _db.SaveData("sp_DeletePharmacyDetails", new { PharmacyID = id });
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<IEnumerable<PharmacyDetails>> GetAllPharmacyAsync()
        {
            return await _db.GetData<PharmacyDetails, dynamic>(
                "sp_GetAllPharmacyDetails", new { });
        }

        public async Task<PharmacyDetails?> GetPharmacyByIdAsync(int id)
        {
            var result = await _db.GetData<PharmacyDetails, dynamic>(
                "sp_GetPharmacyDetailsById", new { PharmacyID = id });
            return result.FirstOrDefault();
        }

    }
}
