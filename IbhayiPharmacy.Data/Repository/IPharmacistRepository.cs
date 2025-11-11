using IbhayiPharmacy.Data.Models.Pharmacist;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
    public interface IPharmacistRepository
    {
        Task<PharmacistProfileModel> GetProfileAsync(int pharmacistId);
        Task UpdateProfileAsync(PharmacistProfileModel profile);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);

        Task<IEnumerable<PrescriptionManagementModel>> GetPrescriptionsAsync(
           string status = null,
           string customerName = null,
           DateTime? fromDate = null,
           DateTime? toDate = null);

        Task<PrescriptionManagementModel> GetPrescriptionDetailsAsync(int prescriptionID);
        Task<IEnumerable<PrescriptionManagementModel>> GetDoctorListAsync();
        Task UpdatePrescriptionAsync(int prescriptionID, string newStatus, int doctorID, string? fileName);

        // Report methods
        Task<IEnumerable<PharmacistReportModel>> GetPharmacistReportAsync(ReportRequestModel request);
        Task<ReportSummaryModel> GetReportSummaryAsync(ReportRequestModel request);

        Task<DashboardStatsModel> GetDashboardStatsAsync(DashboardStatsRequest request);
        Task<IEnumerable<ActivePrescriptionModel>> GetActivePrescriptionsAsync(ActivePrescriptionsRequest request);
        Task<DashboardStatsModel> GetDashboardStatsAsync(int pharmacistId, DateTime? today = null);
        Task<IEnumerable<ActivePrescriptionModel>> GetActivePrescriptionsAsync(int? pharmacistId = null);

    }
}