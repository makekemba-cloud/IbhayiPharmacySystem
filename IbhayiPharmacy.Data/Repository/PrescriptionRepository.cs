using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models.Customer.ViewModels;
using IbhayiPharmacy.Data.Models.Customer;
using Microsoft.AspNetCore.Http;

namespace IbhayiPharmacy.Data.Repository
{
    public class PrescriptionRepository : IPrescriptionRepository
    {
        private readonly ISqlDataAccess _db;
        public PrescriptionRepository(ISqlDataAccess db)
        {
            _db = db;
        }

        public async Task<bool> DeletePrescription(int prescriptionID)
        {
            try
            {
                await _db.SaveData("Customer.sp_DeletePrescription", new { prescriptionID });
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<PrescriptionViewModel>> GetAllPrescriptionsByCustomerID(int customerID)
        {
            try
            {
                var prescriptions = await _db.GetData<PrescriptionViewModel, dynamic>(
                    "Customer.sp_GetPrescriptionsByCustomerId",
                    new { customerID }
                );
                return prescriptions;
            }
            catch
            {
                return Enumerable.Empty<PrescriptionViewModel>();
            }
        }

        public async Task<PrescriptionViewModel> GetPrescriptionByID(int prescriptionID)
        {
            try
            {
                var prescription = await _db.GetData<PrescriptionViewModel, dynamic>(
                    "Customer.sp_GetPrescriptionById",
                    new { prescriptionID }
                );
                return prescription.FirstOrDefault();
            }
            catch
            {
                return new PrescriptionViewModel();
            }
        }

        public async Task<IEnumerable<PrescriptionViewModel>> GetPrescriptionsByDateRange(int customerID, DateTime startDate, DateTime endDate)
        {
            try
            {
                var prescriptions = await _db.GetData<PrescriptionViewModel, dynamic>(
                    "Customer.sp_GetPrescriptionsByDateRange",
                    new
                    {
                        CustomerID = customerID,
                        StartDate = startDate,
                        EndDate = endDate
                    }
                );
                return prescriptions;
            }
            catch
            {
                return Enumerable.Empty<PrescriptionViewModel>();
            }
        }
        public async Task<IEnumerable<PrescriptionViewModel>> GetAllPrescriptions()
        {
            try
            {
                var prescriptions = await _db.GetData<PrescriptionViewModel, dynamic>(
                    "Customer.sp_GetPendingPrescriptions",
                    new { }  // no parameters
                );

                return prescriptions;
            }
            catch
            {
                return Enumerable.Empty<PrescriptionViewModel>();
            }
        }
        public async Task<IEnumerable<PrescriptionLineViewModel>> GetPrescriptionLinesByPrescriptionID(int prescriptionID)
        {
            try
            {
                var items = await _db.GetData<PrescriptionLineViewModel, dynamic>("Customer.GetPrescriptionLineByPrescriptionID", new { prescriptionID });
                return items.Any() ? items : Enumerable.Empty<PrescriptionLineViewModel>();
            }
            catch
            {
                return null!;
            }
        }

    }
}