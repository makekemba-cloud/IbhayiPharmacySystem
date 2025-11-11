using IbhayiPharmacy.Data.Models.Customer.ViewModels;
using IbhayiPharmacy.Data.Models.Pharmacist;
using IbhayiPharmacy.Data.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NuGet.Protocol.Core.Types;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace IbhayiPharmacy.Controllers
{
    public class DispenseController : Controller
    {
        private readonly IDispensePrescriptionRepository _dispenseRepo;
        private readonly ILogger<DispenseController> _logger;
        private readonly IPrescriptionRepository _prescriptionRepo;

        public DispenseController(IDispensePrescriptionRepository dispenseRepo, ILogger<DispenseController> logger, IPrescriptionRepository prescriptionRepo)
        {
            _dispenseRepo = dispenseRepo;
            _logger = logger;
            _prescriptionRepo = prescriptionRepo;
        }

        //// --------------------------
        //// GET: Dispense Prescription Page (Traditional server-side)
        //// --------------------------
        //[HttpGet]
        //public async Task<IActionResult> Dispense(int? selectedPrescriptionId = null)
        //{
        //    try
        //    {
        //        var model = new DispensePrescriptionModel();

        //        // Load pending prescriptions
        //        var prescriptions = await _dispenseRepo.GetPendingPrescriptionsAsync();
        //        model.PendingPrescriptions = prescriptions?.ToList() ?? new List<PendingPrescriptionModel>();

        //        // Load doctors for dropdown
        //        var doctors = await _dispenseRepo.GetDoctorsAsync();
        //        model.Doctors = doctors?.ToList() ?? new List<DoctorsModel>();

        //        // Load medications for dropdown
        //        var medications = await _dispenseRepo.GetAvailableMedicationsAsync();
        //        model.Medications = medications?.ToList() ?? new List<MedicationDispensingModel>();

        //        // If a prescription is selected, load its details
        //        if (selectedPrescriptionId.HasValue && selectedPrescriptionId > 0)
        //        {
        //            var details = await _dispenseRepo.GetPrescriptionDetailsAsync(selectedPrescriptionId.Value);
        //            if (details != null)
        //            {
        //                model.PrescriptionDetails = details.PrescriptionDetails;
        //                model.PrescriptionLines = details.PrescriptionLines;

        //                // Convert allergies to list for display
        //                if (!string.IsNullOrEmpty(details.PrescriptionDetails.Allergies))
        //                {
        //                    model.Allergies = details.PrescriptionDetails.Allergies
        //                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
        //                        .Select(a => new AllergyDetailModel { Allergy = a.Trim() })
        //                        .ToList();
        //                }
        //            }
        //            else
        //            {
        //                TempData["ErrorMessage"] = "Prescription not found";
        //            }
        //        }

        //        return View(model);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error loading dispense page");
        //        TempData["ErrorMessage"] = "An error occurred while loading the page";
        //        return View(new DispensePrescriptionModel());
        //    }
        //} 

        [HttpGet]
        public async Task<IActionResult> Dispense(int? selectedPrescriptionId = null)
        {
            try
            {
                var model = new DispensePrescriptionModel();

                // Load pending prescriptions using your new repository method
                var prescriptions = await _prescriptionRepo.GetAllPrescriptions();
                model.PendingPrescriptions = prescriptions?.ToList() ?? new List<PrescriptionViewModel>();

                // Load doctors for dropdown
                var doctors = await _dispenseRepo.GetDoctorsAsync();
                model.Doctors = doctors?.ToList() ?? new List<DoctorsModel>();

                // Load medications for dropdown
                var medications = await _dispenseRepo.GetAvailableMedicationsAsync();
                model.Medications = medications?.ToList() ?? new List<MedicationDispensingModel>();

                // If a prescription is selected, load its details
                if (selectedPrescriptionId.HasValue && selectedPrescriptionId > 0)
                {
                    var details = await _dispenseRepo.GetPrescriptionDetailsAsync(selectedPrescriptionId.Value);
                    if (details != null)
                    {
                        model.PrescriptionDetails = details.PrescriptionDetails;
                        model.PrescriptionLines = details.PrescriptionLines;

                        // Convert allergies to list for display
                        if (!string.IsNullOrEmpty(details.PrescriptionDetails.Allergies))
                        {
                            model.Allergies = details.PrescriptionDetails.Allergies
                                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(a => new AllergyDetailModel { Allergy = a.Trim() })
                                .ToList();
                        }
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Prescription not found";
                    }
                }

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dispense page");
                TempData["ErrorMessage"] = "An error occurred while loading the page";
                return View(new DispensePrescriptionModel());
            }
        }
        // --------------------------
        // POST: Dispense prescription (Traditional form post)
        [HttpPost]
        public async Task<IActionResult> DispensePrescription([FromForm] DispenseRequestModel request)
        {
            try
            {
                _logger.LogInformation("Starting prescription dispensing for PrescriptionID: {PrescriptionID}", request.PrescriptionID);

                if (!ModelState.IsValid)
                {
                    var errors = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    _logger.LogWarning("Model validation failed: {Errors}", errors);
                    TempData["ErrorMessage"] = $"Invalid data: {errors}";
                    return RedirectToAction("Dispense", new { selectedPrescriptionId = request.PrescriptionID });
                }

                // Validate medications
                if (request.Medications == null || !request.Medications.Any())
                {
                    _logger.LogWarning("No medications provided for prescription {PrescriptionID}", request.PrescriptionID);
                    TempData["ErrorMessage"] = "At least one medication is required.";
                    return RedirectToAction("Dispense", new { selectedPrescriptionId = request.PrescriptionID });
                }

                int pharmacistId = GetCurrentPharmacistId();
                if (pharmacistId <= 0)
                {
                    _logger.LogWarning("Unable to determine pharmacist ID for user");
                    TempData["ErrorMessage"] = "Unable to determine pharmacist ID.";
                    return RedirectToAction("Dispense", new { selectedPrescriptionId = request.PrescriptionID });
                }

                // ----------------------
                // CALCULATE TOTALS ON SERVER (Simplified - Use prices from request)
                // ----------------------
                decimal subtotal = request.Medications.Sum(m => m.Quantity * m.UnitPrice);
                decimal vat = Math.Round(subtotal * 0.15m, 2);
                decimal totalDue = Math.Round(subtotal + vat, 2);

                _logger.LogInformation("Calculated totals - Subtotal: {Subtotal}, VAT: {VAT}, TotalDue: {TotalDue}", subtotal, vat, totalDue);

                _logger.LogInformation("Generating medications XML for {Count} medications", request.Medications.Count);
                string medicationsXml = GenerateMedicationXml(request.Medications);
                _logger.LogDebug("Generated XML: {Xml}", medicationsXml);

                _logger.LogInformation("Calling repository to dispense prescription");
                var orderId = await _dispenseRepo.DispensePrescriptionAsync(
                    prescriptionID: request.PrescriptionID,
                    customerID: request.CustomerID,
                    isExistingDoctor: request.IsExistingDoctor,
                    doctorID: request.DoctorID,
                    doctorName: request.DoctorName,
                    doctorSurname: request.DoctorSurname,
                    practiceNumber: request.PracticeNumber,
                    contactNumber: request.DoctorContact,
                    email: request.DoctorEmail,
                    pharmacistID: pharmacistId,
                    medicationsXml: medicationsXml,
                    vat: vat,  // Use server-calculated value
                    totalDue: totalDue  // Use server-calculated value
                );

                if (orderId > 0)
                {
                    _logger.LogInformation("Prescription dispensed successfully. Order ID: {OrderID}", orderId);
                    TempData["SuccessMessage"] = $"Prescription dispensed successfully! ";
                    return RedirectToAction("Dispense");
                }
                else
                {
                    _logger.LogWarning("Failed to dispense prescription. Order ID returned was 0 or negative.");
                    TempData["ErrorMessage"] = "Failed to dispense prescription. Please try again.";
                    return RedirectToAction("Dispense", new { selectedPrescriptionId = request.PrescriptionID });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error dispensing prescription {PrescriptionID}", request?.PrescriptionID);
                TempData["ErrorMessage"] = $"An error occurred while dispensing the prescription: {ex.Message}";
                return RedirectToAction("Dispense", new { selectedPrescriptionId = request?.PrescriptionID });
            }
        }
        // --------------------------
        // Helper Methods
        // --------------------------
        private int GetCurrentPharmacistId()
        {
            // Get pharmacist ID from claims
            var pharmacistIdClaim = User.FindFirst("PharmacistID")?.Value;
            if (!string.IsNullOrEmpty(pharmacistIdClaim) && int.TryParse(pharmacistIdClaim, out int pharmacistId))
            {
                return pharmacistId;
            }

            _logger.LogWarning("Could not determine current pharmacist ID from claims.");
            return 1; // Fallback for development
        }
        // In your controller, update the GenerateMedicationXml method:
        private string GenerateMedicationXml(List<DispenseMedicationItemModel> medications)
        {
            try
            {
                var xml = new XElement("Medications",
                    medications.Select(m => new XElement("Medication",
                        new XElement("MedicationID", m.MedicationID),
                        new XElement("Quantity", m.Quantity),
                        new XElement("Instructions", m.Instructions ?? "Take as directed"),
                        new XElement("Repeat", m.Repeat),
                        new XElement("UnitPrice", m.UnitPrice)
                    )));

                return xml.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating medications XML");
                throw;
            }
        }
    }
}