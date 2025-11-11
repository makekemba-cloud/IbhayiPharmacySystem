using Dapper;
using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models.Pharmacist;
using IbhayiPharmacy.Data.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Twilio.TwiML.Voice;

namespace IbhayiPharmacy.Data.Repository
{
    public class WalkInDispenseRepository : IWalkInDispenseRepository
    {
        private readonly ISqlDataAccess _db;
        private readonly ILogger<WalkInDispenseRepository> _logger;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;

        public WalkInDispenseRepository(
            ISqlDataAccess db,
            ILogger<WalkInDispenseRepository> logger,
            IEmailService emailService,
            ISmsService smsService)
        {
            _db = db;
            _logger = logger;
            _emailService = emailService;
            _smsService = smsService;
        }

        public async Task<DispensingResultModel> ProcessWalkInDispenseAsync(WalkInDispenseModel model)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            if (model.MedicationDispense.Medications == null || !model.MedicationDispense.Medications.Any())
                throw new ArgumentException("At least one medication is required.");

            if (model.PharmacistID <= 0)
                throw new ArgumentException("Pharmacist ID is required.");

            if (string.IsNullOrEmpty(model.Status))
                throw new ArgumentException("Status is required.");

            // ----------------------
            // Detect Walk-In type
            // ----------------------
            bool isWalkInWithDoctor = model.PrescriptionInfo.DoctorID.HasValue
                                      || model.PrescriptionInfo.PrescriptionFile != null;

            // ----------------------
            // OTC Schedule validation
            // ----------------------
            if (!isWalkInWithDoctor) // OTC walk-in
            {
                var invalidMeds = model.MedicationDispense.Medications
                    .Where(m => m.Schedule > 2)
                    .ToList();

                if (invalidMeds.Any())
                {
                    string medsList = string.Join(", ", invalidMeds.Select(m => m.MedicationID));
                    throw new ArgumentException($"OTC walk-ins can only dispense Schedule 0–2 medication. Invalid IDs: {medsList}");
                }
            }
            else
            {
                // Only validate doctor details if this is actually a prescription walk-in
                bool hasDoctorInfo = model.PrescriptionInfo.DoctorID.HasValue ||
                                    (!string.IsNullOrWhiteSpace(model.PrescriptionInfo.DoctorName) &&
                                     !string.IsNullOrWhiteSpace(model.PrescriptionInfo.DoctorSurname));

                bool hasPrescriptionFile = model.PrescriptionInfo.PrescriptionFile != null &&
                                          model.PrescriptionInfo.PrescriptionFile.Length > 0;

                // Check if any medication is Schedule 3 or higher
                bool hasHighScheduleMeds = false;
                if (model.MedicationDispense.Medications != null && model.MedicationDispense.Medications.Any())
                {
                    // You'll need to get medication schedules here - you may need to load them from database
                    // For now, let's assume we need to check if this is a prescription scenario
                    hasHighScheduleMeds = hasDoctorInfo || hasPrescriptionFile;
                }

                // Only require doctor details for prescription scenarios (high schedule meds or explicit doctor/prescription)
                if (hasHighScheduleMeds || hasDoctorInfo || hasPrescriptionFile)
                {
                    if (!model.PrescriptionInfo.DoctorID.HasValue)
                    {
                        if (string.IsNullOrWhiteSpace(model.PrescriptionInfo.DoctorName) ||
                            string.IsNullOrWhiteSpace(model.PrescriptionInfo.DoctorSurname) ||
                            string.IsNullOrWhiteSpace(model.PrescriptionInfo.PracticeNumber))
                        {
                            throw new ArgumentException("Doctor details are required for prescription medications.");
                        }
                    }
                }
                // For OTC medications, no doctor details required
            }

            try
            {
                var parameters = new DynamicParameters();

                // ----------------------
                // CUSTOMER INFO
                // ----------------------
                parameters.Add("@IsExistingCustomer", model.CustomerInfo.IsExistingCustomer);

                if (model.CustomerInfo.IsExistingCustomer)
                {
                    if (!model.CustomerInfo.CustomerID.HasValue)
                        throw new ArgumentException("CustomerID must be specified for existing customer.");

                    parameters.Add("@CustomerID", model.CustomerInfo.CustomerID.Value);
                    parameters.Add("@FirstName", (string?)null);
                    parameters.Add("@LastName", (string?)null);
                    parameters.Add("@Email", (string?)null);
                    parameters.Add("@IDNumber", (string?)null);
                    parameters.Add("@Cellphone", (string?)null);
                    parameters.Add("@Allergies", (string?)null);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(model.CustomerInfo.FirstName) ||
                        string.IsNullOrWhiteSpace(model.CustomerInfo.LastName) ||
                        string.IsNullOrWhiteSpace(model.CustomerInfo.IDNumber) ||
                        string.IsNullOrWhiteSpace(model.CustomerInfo.Cellphone))
                    {
                        throw new ArgumentException("All new customer details are required.");
                    }

                    parameters.Add("@CustomerID", (int?)null);
                    parameters.Add("@FirstName", model.CustomerInfo.FirstName);
                    parameters.Add("@LastName", model.CustomerInfo.LastName);
                    parameters.Add("@Email", model.CustomerInfo.Email ?? string.Empty);
                    parameters.Add("@IDNumber", model.CustomerInfo.IDNumber);
                    parameters.Add("@Cellphone", model.CustomerInfo.Cellphone);
                    parameters.Add("@Allergies", model.CustomerInfo.Allergies ?? string.Empty);
                }
                // ----------------------
                // PRESCRIPTION INFO
                // ----------------------
                parameters.Add("@PrescriptionFile", model.PrescriptionInfo.PrescriptionFilePath ?? string.Empty);
                parameters.Add("@PrescriptionDate", model.PrescriptionInfo.PrescriptionDate ?? DateTime.Now);

                // Determine if this is OTC or prescription
                bool hasDoctorInfo = model.PrescriptionInfo.DoctorID.HasValue ||
                                    (!string.IsNullOrWhiteSpace(model.PrescriptionInfo.DoctorName) &&
                                     !string.IsNullOrWhiteSpace(model.PrescriptionInfo.DoctorSurname));

                bool hasPrescriptionFile = !string.IsNullOrEmpty(model.PrescriptionInfo.PrescriptionFilePath);

                // If no doctor info and no prescription file, treat as OTC
                if (!hasDoctorInfo && !hasPrescriptionFile)
                {
                    // OTC flow - pass NULL values properly
                    parameters.Add("@DoctorID", null); // Just pass null, not DBNull.Value
                    parameters.Add("@DoctorName", null);
                    parameters.Add("@DoctorSurname", null);
                    parameters.Add("@PracticeNumber", null);
                    parameters.Add("@DoctorContact", null);
                    parameters.Add("@DoctorEmail", null);
                }
                else
                {
                    // Prescription flow - pass the actual values
                    parameters.Add("@DoctorID", model.PrescriptionInfo.DoctorID); // This will be null if not set
                    parameters.Add("@DoctorName", model.PrescriptionInfo.DoctorName ?? string.Empty);
                    parameters.Add("@DoctorSurname", model.PrescriptionInfo.DoctorSurname ?? string.Empty);
                    parameters.Add("@PracticeNumber", model.PrescriptionInfo.PracticeNumber ?? string.Empty);
                    parameters.Add("@DoctorContact", model.PrescriptionInfo.DoctorContact ?? string.Empty);
                    parameters.Add("@DoctorEmail", model.PrescriptionInfo.DoctorEmail ?? string.Empty);
                }
                // ----------------------
                // CRITICAL FIELDS
                // ----------------------
                parameters.Add("@PharmacistID", model.PharmacistID);
                parameters.Add("@Status", model.Status);

                // ----------------------
                // MEDICATIONS XML
                // ----------------------
                parameters.Add("@MedicationsXML", GenerateMedicationXml(model.MedicationDispense.Medications));

                // ----------------------
                // FINANCIALS
                // ----------------------
                parameters.Add("@Subtotal", model.MedicationDispense.Subtotal);
                parameters.Add("@VAT", model.MedicationDispense.VAT);
                parameters.Add("@TotalDue", model.MedicationDispense.Total);

                // ----------------------
                // OUTPUT PARAMETERS
                // ----------------------
                parameters.Add("@PrescriptionID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("@NewCustomerID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("@OrderID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("@NewCustomerPassword", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

                // ----------------------
                // EXECUTE SP
                // ----------------------
                await _db.SaveData("Pharmacist.sp_WalkInDispensing", parameters);

                var result = new DispensingResultModel
                {
                    Success = true,
                    PrescriptionID = parameters.Get<int>("@PrescriptionID"),
                    NewCustomerID = parameters.Get<int?>("@NewCustomerID"),
                    OrderID = parameters.Get<int>("@OrderID"),
                    NewCustomerPassword = parameters.Get<string>("@NewCustomerPassword"),
                    Message = "Dispensing processed successfully"
                };

                // ----------------------
                // NOTIFICATIONS FOR NEW CUSTOMER
                // ----------------------
                if (result.NewCustomerID.HasValue && !string.IsNullOrEmpty(result.NewCustomerPassword))
                {
                    if (model.CustomerInfo.SendPasswordEmail && !string.IsNullOrEmpty(model.CustomerInfo.Email))
                    {
                        _emailService.SendEmail(
                            model.CustomerInfo.Email,
                            "GRP-04-10: Welcome to Ibhayi Pharmacy – Account Details",
                            $"Hello {model.CustomerInfo.FirstName},\n\n" +
                            "Welcome to Ibhayi Pharmacy! Your account has been successfully created. To get started, please find your account details below:\n\n" +
                            $"- **Username:** {model.CustomerInfo.Email ?? model.CustomerInfo.IDNumber}\n" +
                            $"- **Temporary Password:** {result.NewCustomerPassword}\n\n" +
                            "To secure your account, please follow these steps:\n" +
                            "1. Log in to your account at: https://soit-iis.mandela.ac.za/grp-04-10/\n" +
                            "2. Change your temporary password to a new, secure password of your choice.\n\n" +
                            "If you have any questions or need assistance, feel free to contact us at info@ibhayi-pharmacy.co.za or call us at (072) 947-3009.\n\n" +
                            "Thank you for choosing Ibhayi Pharmacy!\n\n" +
                            "Best regards,\n" +
                            "The Ibhayi Pharmacy Team"
                        );

                    }

                    if (model.CustomerInfo.SendPasswordSMS && !string.IsNullOrEmpty(model.CustomerInfo.Cellphone))
                    {
                        await _smsService.SendSms(
                            model.CustomerInfo.Cellphone,
                            $"Ibhayi Pharmacy: Your account password is {result.NewCustomerPassword}"
                        );
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing walk-in dispense");
                return new DispensingResultModel
                {
                    Success = false,
                    Message = $"Error processing dispensing: {ex.Message}"
                };
            }
        }

        private string GenerateMedicationXml(List<MedicationItemModel> medications)
        {
            var meds = new XElement("Medications",
                medications.Select(m =>
                    new XElement("Medication",
                        new XElement("MedicationID", m.MedicationID),
                        new XElement("Instruction", m.Instructions ?? string.Empty),
                        new XElement("Quantity", m.Quantity),
                        new XElement("Repeat", m.Repeat),
                        new XElement("RepeatLeft", m.Repeat) // auto-calculate
                    )
                )
            );

            return meds.ToString();
        }
        public async Task<IEnumerable<CustomerRepeatHistory>> GetCustomerRepeatHistoryAsync(int customerId)
        {
            try
            {
                var repeatHistory = await _db.GetData<CustomerRepeatHistory, dynamic>(
                    "Pharmacist.sp_GetCustomerRepeatHistory",
                    new { CustomerID = customerId });
                return repeatHistory;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer repeat history for customer {CustomerId}", customerId);
                return new List<CustomerRepeatHistory>();
            }
        }
        public async Task<List<DoctorModel>> GetDoctorsAsync()
        {
            try
            {
                var doctors = await _db.GetData<DoctorModel, dynamic>(
                    "Pharmacist.sp_GetDoctors", new { });
                return doctors.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting doctors");
                return new List<DoctorModel>();
            }
        }

        public async Task<List<CustomerModel>> GetExistingCustomersAsync()
        {
            try
            {
                var customers = await _db.GetData<CustomerModel, dynamic>(
                    "Pharmacist.sp_GetExistingCustomers", new { });
                return customers.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting existing customers");
                return new List<CustomerModel>();
            }
        }

        public async Task<List<MedicationModel>> GetAvailableMedicationsAsync()
        {
            try
            {
                var meds = await _db.GetData<MedicationModel, dynamic>(
                    "Pharmacist.sp_GetAvailableMedications", new { });
                return meds.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available medications");
                return new List<MedicationModel>();
            }
        }

        public async Task<int?> GetPharmacistIdByUserId(int userId)
        {
            var result = await _db.GetData<int, dynamic>(
                "Pharmacist.sp_GetPharmacistIdByUserId",
                new { UserID = userId });

            return result.FirstOrDefault();
        }

        public async Task<byte[]> ConvertFileToBytesAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return new byte[0];

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            return ms.ToArray();
        }
    }

    // 🔹 Result model
    public class DispensingResultModel
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int? PrescriptionID { get; set; }
        public int? NewCustomerID { get; set; }
        public int? OrderID { get; set; }
        public string? NewCustomerPassword { get; set; }
        public DateTime ProcessedDate { get; set; } = DateTime.Now;
    }
}
