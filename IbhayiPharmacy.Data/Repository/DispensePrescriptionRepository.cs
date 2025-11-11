using Dapper;
using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models.Pharmacist;
using IbhayiPharmacy.Data.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace IbhayiPharmacy.Data.Repository
{
    public class DispensePrescriptionRepository : IDispensePrescriptionRepository
    {
        private readonly ISqlDataAccess _db;
        private readonly IEmailService _emailService;

        public DispensePrescriptionRepository(ISqlDataAccess db, IEmailService emailService)
        {
            _db = db;
            _emailService = emailService;
           
        }

        // 1️⃣ Get pending uploaded prescriptions for pharmacist review
        public async Task<IEnumerable<PendingPrescriptionModel>> GetPendingPrescriptionsAsync()
        {
            var prescriptions = await _db.GetData<PendingPrescriptionModel, dynamic>(
                "[Customer].[sp_GetPendingPrescriptions]",
                new { });

            // Get medication counts for each prescription
            foreach (var prescription in prescriptions)
            {
                prescription.MedicationCount = await GetMedicationCountAsync(prescription.PrescriptionID);
            }

            return prescriptions;
        }

        // Helper method to get medication count for a prescription
        private async Task<int> GetMedicationCountAsync(int prescriptionID)
        {
            var result = await _db.GetData<dynamic, dynamic>(
                "Pharmacist.sp_GetMedicationCount",
                new { PrescriptionID = prescriptionID });
            return result.FirstOrDefault()?.Count ?? 0;
        }

        public async Task<PrescriptionManagementSPModel> GetPrescriptionDetailsAsync(int prescriptionID)
        {
            try
            {
                // Use a different approach - call the stored procedure three times for each result set
                var header = (await _db.GetData<PrescriptionHeaderSPModel, dynamic>(
                    "Pharmacist.sp_GetPendingPrescriptionDetails",
                    new { PrescriptionID = prescriptionID })).FirstOrDefault();

                if (header == null) return null;

                // Get prescription lines
                var lines = await _db.GetData<PrescriptionLineSPModel, dynamic>(
                    "Pharmacist.sp_GetPendingPrescriptionDetails",
                    new { PrescriptionID = prescriptionID });

                // Get allergies
                var allergiesData = await _db.GetData<AllergySPModel, dynamic>(
                    "Pharmacist.sp_GetPendingPrescriptionDetails",
                    new { PrescriptionID = prescriptionID });

                var allergiesString = allergiesData.Any()
                    ? string.Join(", ", allergiesData.Select(a => a.ActiveIngredientName))
                    : string.Empty;

                // Convert lines to PrescriptionLineItemModel with extra details
                var prescriptionLines = new List<PrescriptionLineItemModel>();
                foreach (var line in lines)
                {
                    var lineItem = await ConvertToPrescriptionLineItemAsync(line);
                    prescriptionLines.Add(lineItem);
                }

                return new PrescriptionManagementSPModel
                {
                    PrescriptionDetails = new PendingPrescriptionDetailsModel
                    {
                        PrescriptionID = header.PrescriptionID,
                        PrescriptionDate = header.PrescriptionDate,
                        PrescriptionFile = header.PrescriptionFile,
                        Status = header.Status,
                        DoctorID = header.DoctorID,
                        CustomerID = header.CustomerID,
                        FirstName = header.FirstName,
                        LastName = header.LastName,
                        IDNumber = header.IDNumber,
                        Email = header.CustomerEmail,
                        Cellphone = header.Cellphone,
                        Allergies = allergiesString
                    },
                    PrescriptionLines = prescriptionLines
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetPrescriptionDetailsAsync: {ex.Message}");
                throw;
            }
        }
        private async Task<PrescriptionLineItemModel> ConvertToPrescriptionLineItemAsync(PrescriptionLineSPModel line)
        {
            var lineItem = new PrescriptionLineItemModel
            {
                PrescriptionLineID = line.PrescriptionLineID,
                MedicationID = line.MedicationID,
                MedicationName = line.MedicationName,
                Instruction = line.Instruction,
                Quantity = line.Quantity,
                Repeat = line.Repeat,
                RepeatLeft = line.RepeatLeft
            };

            // Get additional medication details
            try
            {
                var medication = await _db.GetData<dynamic, dynamic>(
                    @"SELECT Schedule, UnitPrice as CurrentPrice, DosageForm 
                      FROM dbo.tblMedication 
                      WHERE MedicationID = @MedicationID",
                    new { MedicationID = line.MedicationID });

                var medData = medication.FirstOrDefault();
                if (medData != null)
                {
                    lineItem.Schedule = medData.Schedule ?? 0;
                    lineItem.CurrentPrice = medData.CurrentPrice ?? 0;
                    lineItem.DosageForm = medData.DosageForm ?? "Unknown";
                }
                else
                {
                    // Set default values if medication not found
                    lineItem.Schedule = 0;
                    lineItem.CurrentPrice = 0;
                    lineItem.DosageForm = "Unknown";
                }
            }
            catch (Exception ex)
            {
                // If there's an error getting medication details, set defaults
                Console.WriteLine($"Error getting medication details: {ex.Message}");
                lineItem.Schedule = 0;
                lineItem.CurrentPrice = 0;
                lineItem.DosageForm = "Unknown";
            }

            return lineItem;
        }

        // 3️⃣ Get all doctors (for dropdown) - FIXED: Use stored procedure
        public async Task<IEnumerable<DoctorsModel>> GetDoctorsAsync()
        {
            var doctors = await _db.GetData<DoctorsModel, dynamic>(
                "Pharmacist.sp_GetDoctors",
                new { });

            return doctors;
        }
        // Get all available medications for dropdown
        public async Task<IEnumerable<MedicationDispensingModel>> GetAvailableMedicationsAsync()
        {
            var medications = await _db.GetData<MedicationDispensingModel, dynamic>(
                "Pharmacist.sp_GetMedications",
                new { });

            return medications;
        }
        // Repository: DispenseRepository.cs
        // Repository: DispenseRepository.cs
        public async Task<int> DispensePrescriptionAsync(
            int prescriptionID,
            int customerID,
            bool isExistingDoctor,
            int? doctorID,
            string doctorName,
            string doctorSurname,
            string practiceNumber,
            string contactNumber,
            string email,
            int pharmacistID,
            string medicationsXml,
            decimal vat,
            decimal totalDue)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@PrescriptionID", prescriptionID);
            parameters.Add("@CustomerID", customerID);
            parameters.Add("@IsExistingDoctor", isExistingDoctor);
            parameters.Add("@DoctorID", doctorID);
            parameters.Add("@DoctorName", doctorName);
            parameters.Add("@DoctorSurname", doctorSurname);
            parameters.Add("@PracticeNumber", practiceNumber);
            parameters.Add("@ContactNumber", contactNumber);
            parameters.Add("@Email", email);
            parameters.Add("@PharmacistID", pharmacistID);
            parameters.Add("@MedicationsXML", medicationsXml);
            parameters.Add("@VAT", vat);
            parameters.Add("@TotalDue", totalDue);

            // OUTPUT parameters
            parameters.Add("@OrderID", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@CustomerEmail", dbType: DbType.String, size: 100, direction: ParameterDirection.Output);
            parameters.Add("@CustomerFirstName", dbType: DbType.String, size: 50, direction: ParameterDirection.Output);
            parameters.Add("@CustomerCellphone", dbType: DbType.String, size: 10, direction: ParameterDirection.Output);

            // Execute stored procedure
            await _db.SaveData("Pharmacist.sp_DispensePrescription", parameters);

            // Retrieve OUTPUT values
            var orderID = parameters.Get<int>("@OrderID");
            var customerEmail = parameters.Get<string>("@CustomerEmail");
            var customerFirstName = parameters.Get<string>("@CustomerFirstName");
            var customerCellphone = parameters.Get<string>("@CustomerCellphone");

            // Send email notification if email exists
            if (!string.IsNullOrEmpty(customerEmail))
            {
                _emailService.SendEmail(
                    customerEmail,
                    "GRP-o4-10: Your Prescription is Ready for Collection – Ibhayi Pharmacy",
                    $"Hello {customerFirstName},\n\n" +
                    "We are pleased to inform you that your prescription has been processed and is now ready for collection at Ibhayi Pharmacy.\n\n" +
                    $"You can view the details of your prescription here: https://soit-iis.mandela.ac.za/grp-04-10/\n\n" +
                    "Please collect your prescription during our working hours:\n" +
                    "- Monday to Friday: 08:00 – 17:00\n" +
                    "- Saturday: 08:00 – 13:00\n\n" +
                    "If you have any questions or need assistance, feel free to contact us at info@ibhayi-pharmacy.co.za or call us at (072) 947-3009.\n\n" +
                    "Thank you for choosing Ibhayi Pharmacy!\n\n" +
                    "Best regards,\n" +
                    "The Ibhayi Pharmacy Team"
                );


            }


            return orderID;
        }



    }
}