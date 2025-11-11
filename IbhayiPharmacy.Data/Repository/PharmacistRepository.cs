using Dapper;
using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models.Pharmacist;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
    public class PharmacistRepository : IPharmacistRepository
    {
        private readonly ISqlDataAccess _db;
        private readonly ILogger<PharmacistRepository> _logger;

        public PharmacistRepository(ISqlDataAccess db, ILogger<PharmacistRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<PharmacistProfileModel> GetProfileAsync(int pharmacistId)
        {
            _logger.LogInformation("GetProfileAsync called for PharmacistID: {PharmacistID}", pharmacistId);

            var parameters = new { PharmacistID = pharmacistId };
            var result = await _db.GetData<PharmacistProfileModel, dynamic>(
                "Pharmacist.sp_GetPharmacistProfile",
                parameters
            );

            return result.FirstOrDefault();
        }

        public async Task UpdateProfileAsync(PharmacistProfileModel profile)
        {
            _logger.LogInformation("UpdateProfileAsync called for PharmacistID: {PharmacistID}", profile.PharmacistID);

            var parameters = new
            {
                PharmacistID = profile.PharmacistID,
                Email = string.IsNullOrWhiteSpace(profile.Email) ? null : profile.Email,
                CellphoneNumber = string.IsNullOrWhiteSpace(profile.CellphoneNumber) ? null : profile.CellphoneNumber
            };

            _logger.LogInformation("Calling stored procedure with parameters: {@Parameters}", parameters);
            await _db.SaveData("Pharmacist.sp_UpdatePharmacistProfile", parameters);
            _logger.LogInformation("UpdateProfileAsync completed");
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            _logger.LogInformation("ChangePasswordAsync called for UserID: {UserID}", userId);

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserID", userId);
                parameters.Add("@CurrentPassword", currentPassword);
                parameters.Add("@NewPassword", newPassword);
                parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

                _logger.LogInformation("Executing stored procedure Pharmacist.sp_ChangePassword...");
                await _db.SaveData("Pharmacist.sp_ChangePassword", parameters);

                var success = parameters.Get<bool>("@Success");
                var message = parameters.Get<string>("@Message");

                _logger.LogInformation("Password change result - Success: {Success}, Message: {Message}", success, message);

                if (!success)
                {
                    throw new Exception(message);
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Password change failed for UserID: {UserID}", userId);
                throw new Exception($"Password change failed: {ex.Message}");
            }
        }
        public async Task<IEnumerable<PrescriptionManagementModel>> GetPrescriptionsAsync(
          string status = null,
          string customerName = null,
          DateTime? fromDate = null,
          DateTime? toDate = null)
        {
            var parameters = new
            {
                Status = status,
                CustomerName = customerName,
                FromDate = fromDate,
                ToDate = toDate
            };

            return await _db.GetData<PrescriptionManagementModel, dynamic>("Pharmacist.sp_GetPrescriptions", parameters);
        }

        public async Task<IEnumerable<PrescriptionManagementModel>> GetDoctorListAsync()
        {
            return await _db.GetData<PrescriptionManagementModel, dynamic>("Pharmacist.sp_GetDoctorList", new { });
        }

        // In your repository
        public async Task<PrescriptionManagementModel> GetPrescriptionDetailsAsync(int prescriptionID)
        {
            try
            {
                // Use the synchronous multiple data method if available, or create one
                var result = await _db.GetMultipleData<PrescriptionManagementModel, PrescriptionLineModel, dynamic>(
                    "Pharmacist.sp_GetPrescriptionDetails",
                    new { PrescriptionID = prescriptionID }
                );

                var header = result.Item1.FirstOrDefault();
                if (header == null) return null;

                // You'll need to adjust this based on your actual result set structure
                header.Medications = result.Item2.ToList();

                // For additional result sets, you might need a different approach
                // Let's create a method that can handle multiple result sets properly

                return header;
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Error in GetPrescriptionDetailsAsync: {ex.Message}");
                throw;
            }
        }

        public async Task UpdatePrescriptionAsync(int prescriptionID, string newStatus, int doctorID, string fileName = null)
        {
            var parameters = new
            {
                PrescriptionID = prescriptionID,
                NewStatus = newStatus,
                DoctorID = doctorID,
                PrescriptionFile = fileName
            };

            await _db.SaveData("Pharmacist.sp_UpdatePrescription", parameters);
        }

        // Report methods
        public async Task<IEnumerable<PharmacistReportModel>> GetPharmacistReportAsync(ReportRequestModel request)
        {
            try
            {
                var parameters = new
                {
                    PharmacistID = request.PharmacistID,
                    FromDate = request.FromDate,
                    ToDate = request.ToDate,
                    GroupBy = request.GroupBy
                };

                Console.WriteLine($"Calling SP with params: PharmacistID={request.PharmacistID}, FromDate={request.FromDate}, ToDate={request.ToDate}, GroupBy={request.GroupBy}");

                var result = await _db.GetData<PharmacistReportModel, dynamic>(
                    "Pharmacist.sp_GetPharmacistReport",
                    parameters
                );

                Console.WriteLine($"Retrieved {result?.Count() ?? 0} records from SP");
                return result ?? new List<PharmacistReportModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetPharmacistReportAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ReportSummaryModel> GetReportSummaryAsync(ReportRequestModel request)
        {
            try
            {
                var parameters = new
                {
                    PharmacistID = request.PharmacistID,
                    FromDate = request.FromDate,
                    ToDate = request.ToDate
                };

                Console.WriteLine($"Calling summary SP with params: PharmacistID={request.PharmacistID}, FromDate={request.FromDate}, ToDate={request.ToDate}");

                var result = await _db.GetData<ReportSummaryModel, dynamic>(
                    "Pharmacist.sp_GetReportSummary",
                    parameters
                );

                var summary = result.FirstOrDefault() ?? new ReportSummaryModel();
                Console.WriteLine($"Summary data - Prescriptions: {summary.TotalPrescriptions}, Patients: {summary.TotalPatients}, Revenue: {summary.TotalRevenue}");

                return summary;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetReportSummaryAsync: {ex.Message}");
                return new ReportSummaryModel();
            }
        }
        public async Task<DashboardStatsModel> GetDashboardStatsAsync(DashboardStatsRequest request)
        {
            try
            {
                var parameters = new
                {
                    PharmacistId = request.PharmacistId,
                    Today = request.Today ?? DateTime.Today
                };

                _logger.LogInformation("Fetching dashboard stats for PharmacistId: {PharmacistId}", request.PharmacistId);

                var result = await _db.GetData<DashboardStatsModel, dynamic>(
                    "Pharmacist.sp_GetPharmacistDashboardStats",
                    parameters
                );

                var stats = result?.FirstOrDefault() ?? new DashboardStatsModel();

                _logger.LogInformation("Retrieved stats - Today's: {Todays}, WalkIn: {WalkIn}, Ordered: {Ordered}, Ready: {Ready}",
                    stats.TodaysPrescriptions, stats.TodaysWalkIn, stats.OrderedPrescriptions, stats.ReadyPrescriptions);

                return stats;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching dashboard stats for PharmacistId: {PharmacistId}", request.PharmacistId);
                // Return default stats instead of throwing to prevent dashboard from breaking
                return new DashboardStatsModel();
            }
        }
        public async Task<IEnumerable<ActivePrescriptionModel>> GetActivePrescriptionsAsync(ActivePrescriptionsRequest request)
        {
            try
            {
                var parameters = new
                {
                    PharmacistId = request.PharmacistId
                };

                _logger.LogInformation("Fetching active prescriptions for PharmacistId: {PharmacistId}", request.PharmacistId);

                return await _db.GetData<ActivePrescriptionModel, dynamic>(
                    "[Pharmacist].[sp_GetActivePrescriptions]",
                    parameters
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching active prescriptions for PharmacistId: {PharmacistId}", request.PharmacistId);
                throw;
            }
        }

        public async Task<DashboardStatsModel> GetDashboardStatsAsync(int pharmacistId, DateTime? today = null)
        {
            return await GetDashboardStatsAsync(new DashboardStatsRequest
            {
                PharmacistId = pharmacistId,
                Today = today
            });
        }

        public async Task<IEnumerable<ActivePrescriptionModel>> GetActivePrescriptionsAsync(int? pharmacistId = null)
        {
            return await GetActivePrescriptionsAsync(new ActivePrescriptionsRequest
            {
                PharmacistId = pharmacistId
            });
        }

    }
}