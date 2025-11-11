using IbhayiPharmacy.Data.Models.Customer.ViewModels;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
    public interface IPrescriptionRepository
    {
        Task<IEnumerable<PrescriptionViewModel>> GetAllPrescriptionsByCustomerID(int customerID);
        Task<PrescriptionViewModel> GetPrescriptionByID(int prescriptionID);
        Task<bool> DeletePrescription(int prescriptionID);
        Task<IEnumerable<PrescriptionViewModel>> GetPrescriptionsByDateRange(int customerID, DateTime startDate, DateTime endDate);
        Task<IEnumerable<PrescriptionLineViewModel>> GetPrescriptionLinesByPrescriptionID(int prescriptionID);
        Task<IEnumerable<PrescriptionViewModel>> GetAllPrescriptions();
    }
}
