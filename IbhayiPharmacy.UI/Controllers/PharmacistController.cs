using IbhayiPharmacy.Data.Models.Pharmacist;
using IbhayiPharmacy.Data.Repository;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using QuestPDF.Fluent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;


namespace IbhayiPharmacy.Controllers
{
    public class PharmacistController : Controller
    {
        private readonly IWalkInDispenseRepository _repository;
        private readonly IPharmacistRepository _repository1;
        private readonly ILogger<PharmacistController> _logger;


        public PharmacistController(
            IWalkInDispenseRepository repository, IPharmacistRepository repository1,
            ILogger<PharmacistController> logger)
        {
            _repository = repository;
            _repository1 = repository1;
            _logger = logger;
        }

        //public IActionResult Index() => View();
        //public IActionResult Dispense() => View();
        public async Task<IActionResult> Index()
        {
            try
            {
                var pharmacistId = GetCurrentPharmacistId();
                _logger.LogInformation("Loading dashboard for pharmacist ID: {PharmacistId}", pharmacistId);

                // Method 1: Using request objects
                var statsRequest = new DashboardStatsRequest { PharmacistId = pharmacistId };
                var dashboardStats = await _repository1.GetDashboardStatsAsync(statsRequest);

                _logger.LogInformation("Dashboard stats - Today's: {Todays}, WalkIn: {WalkIn}, Ordered: {Ordered}, Ready: {Ready}",
                    dashboardStats?.TodaysPrescriptions, dashboardStats?.TodaysWalkIn,
                    dashboardStats?.OrderedPrescriptions, dashboardStats?.ReadyPrescriptions);

                var prescriptionsRequest = new ActivePrescriptionsRequest { PharmacistId = pharmacistId };
                var activePrescriptions = await _repository1.GetActivePrescriptionsAsync(prescriptionsRequest);

                _logger.LogInformation("Active prescriptions count: {Count}", activePrescriptions?.Count());

                var viewModel = new PharmacistDashboardViewModel
                {
                    DashboardStats = dashboardStats ?? new DashboardStatsModel(),
                    ActivePrescriptions = activePrescriptions ?? new List<ActivePrescriptionModel>(),
                    UserFullName = User.FindFirst("FullName")?.Value ?? "Pharmacist",
                    UserRole = User.FindFirst(ClaimTypes.Role)?.Value ?? "Pharmacist"
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading pharmacist dashboard");
                // Return a safe view model even if there's an error
                return View(new PharmacistDashboardViewModel
                {
                    DashboardStats = new DashboardStatsModel(),
                    ActivePrescriptions = new List<ActivePrescriptionModel>(),
                    UserFullName = User.FindFirst("FullName")?.Value ?? "Pharmacist",
                    UserRole = User.FindFirst(ClaimTypes.Role)?.Value ?? "Pharmacist"
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var pharmacistId = GetCurrentPharmacistId();
                _logger.LogInformation("API: Getting dashboard stats for pharmacist ID: {PharmacistId}", pharmacistId);

                var stats = await _repository1.GetDashboardStatsAsync(pharmacistId);

                _logger.LogInformation("API: Returning stats - Today's: {Todays}, WalkIn: {WalkIn}",
                    stats?.TodaysPrescriptions, stats?.TodaysWalkIn);

                return Ok(stats ?? new DashboardStatsModel());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API: Error getting dashboard stats");
                return Ok(new DashboardStatsModel()); // Return empty stats instead of error
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetActivePrescriptions()
        {
            try
            {
                var pharmacistId = GetCurrentPharmacistId();
                var prescriptions = await _repository1.GetActivePrescriptionsAsync(pharmacistId);
                return Ok(prescriptions ?? new List<ActivePrescriptionModel>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API: Error getting active prescriptions");
                return Ok(new List<ActivePrescriptionModel>());
            }
        }


        [Authorize(Roles = "Pharmacist")]
        [HttpGet]
        public async Task<IActionResult> WalkIns()
        {
            try
            {
                // Get all async data upfront
                var doctors = await _repository.GetDoctorsAsync();
                var customers = await _repository.GetExistingCustomersAsync();
                var meds = await _repository.GetAvailableMedicationsAsync();

                var model = new WalkInDispenseModel
                {
                    PrescriptionInfo = new PrescriptionInfoModel
                    {
                        Doctors = doctors.ToList()
                    },
                    CustomerInfo = new CustomerInfoModel
                    {
                        IsExistingCustomer = true,
                        ExistingCustomers = customers.ToList()
                    },
                    MedicationDispense = new MedicationDispenseModel
                    {
                        Medications = new List<MedicationItemModel> { new MedicationItemModel() },
                        AvailableMedications = meds.Select(m => new MedicationModel
                        {
                            MedicationID = m.MedicationID,
                            Name = m.Name,
                            CurrentPrice = m.CurrentPrice,
                            Schedule = m.Schedule   // ✅ Add this so schedule auto-populates
                        }).ToList()
                    },
                    PharmacistID = GetCurrentPharmacistId(),
                    //Status = "Pending"
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading WalkIns view");
                TempData["Error"] = "An error occurred while loading the page. Please try again.";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetCustomerRepeatHistory(int customerId)
        {
            try
            {
                var repeatHistory = await _repository.GetCustomerRepeatHistoryAsync(customerId);
                return Json(repeatHistory);
            }
            catch (System.Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WalkIns(WalkInDispenseModel model)
        {
        try
        {
            // Reload lists for redisplay if validation fails
            model.PrescriptionInfo.Doctors = (await _repository.GetDoctorsAsync()).ToList();
            model.CustomerInfo.ExistingCustomers = (await _repository.GetExistingCustomersAsync()).ToList();
            model.MedicationDispense.AvailableMedications = (await _repository.GetAvailableMedicationsAsync())
                .Select(m => new MedicationModel
                {
                    MedicationID = m.MedicationID,
                    Name = m.Name,
                    CurrentPrice = m.CurrentPrice,
                    Schedule = m.Schedule // Make sure schedule is loaded
                }).ToList();
            ModelState.Remove("Status");
            // Set critical fields
            model.PharmacistID = GetCurrentPharmacistId();
            model.Status ??= "Walk-in";

            // ----------------------
            // CUSTOMER VALIDATION
            // ----------------------
            if (model.CustomerInfo.IsExistingCustomer)
            {
                if (!model.CustomerInfo.CustomerID.HasValue || model.CustomerInfo.CustomerID.Value <= 0)
                    ModelState.AddModelError("CustomerInfo.CustomerID", "Patient selection is required for existing customers.");
            }
            else
            {
                if (string.IsNullOrWhiteSpace(model.CustomerInfo.FirstName))
                    ModelState.AddModelError("CustomerInfo.FirstName", "First name is required.");
                if (string.IsNullOrWhiteSpace(model.CustomerInfo.LastName))
                    ModelState.AddModelError("CustomerInfo.LastName", "Last name is required.");
                if (string.IsNullOrWhiteSpace(model.CustomerInfo.IDNumber))
                    ModelState.AddModelError("CustomerInfo.IDNumber", "ID Number is required.");
                if (string.IsNullOrWhiteSpace(model.CustomerInfo.Cellphone))
                    ModelState.AddModelError("CustomerInfo.Cellphone", "Cellphone is required.");
            }

            // ----------------------
            // CHECK MEDICATION SCHEDULES
            // ----------------------
            bool hasHighScheduleMeds = false;
            if (model.MedicationDispense.Medications != null && model.MedicationDispense.Medications.Any())
            {
                foreach (var med in model.MedicationDispense.Medications)
                {
                    var medicationInfo = model.MedicationDispense.AvailableMedications
                        .FirstOrDefault(m => m.MedicationID == med.MedicationID);

                    if (medicationInfo?.Schedule > 2)
                    {
                        hasHighScheduleMeds = true;
                        break;
                    }
                }
            }

            // ----------------------
            // PRESCRIPTION / DOCTOR VALIDATION
            // ----------------------
            bool hasPrescriptionOrDoctor = model.PrescriptionInfo.DoctorID.HasValue ||
                                            (!string.IsNullOrWhiteSpace(model.PrescriptionInfo.DoctorName) &&
                                            !string.IsNullOrWhiteSpace(model.PrescriptionInfo.DoctorSurname)) ||
                                            (model.PrescriptionInfo.PrescriptionFile != null && model.PrescriptionInfo.PrescriptionFile.Length > 0);

            // Only validate prescription/doctor for Schedule 3+ medications
            if (hasHighScheduleMeds)
            {
                if (!hasPrescriptionOrDoctor)
                {
                    ModelState.AddModelError("", "Schedule 3 or higher medications require a prescription and doctor details.");
                }
                else
                {
                    // Validate prescription file for high schedule meds
                    if (model.PrescriptionInfo.PrescriptionFile == null || model.PrescriptionInfo.PrescriptionFile.Length == 0)
                        ModelState.AddModelError("PrescriptionInfo.PrescriptionFile", "Prescription file is required for Schedule 3+ medications.");

                    // Validate doctor info for high schedule meds
                    if (!model.PrescriptionInfo.DoctorID.HasValue)
                    {
                        if (string.IsNullOrWhiteSpace(model.PrescriptionInfo.DoctorName))
                            ModelState.AddModelError("PrescriptionInfo.DoctorName", "Doctor first name is required.");
                        if (string.IsNullOrWhiteSpace(model.PrescriptionInfo.DoctorSurname))
                            ModelState.AddModelError("PrescriptionInfo.DoctorSurname", "Doctor surname is required.");
                        if (string.IsNullOrWhiteSpace(model.PrescriptionInfo.PracticeNumber))
                            ModelState.AddModelError("PrescriptionInfo.PracticeNumber", "Practice number is required.");
                    }
                }
            }
            // Debug: Check if schedule data is loaded
            Console.WriteLine("=== SCHEDULE DATA DEBUG ===");
            if (model.MedicationDispense.AvailableMedications != null && model.MedicationDispense.AvailableMedications.Any())
            {
                foreach (var med in model.MedicationDispense.AvailableMedications.Take(5)) // Check first 5
                {
                    Console.WriteLine($"Available Med: {med.MedicationID}, {med.Name}, Schedule: {med.Schedule}");
                }
            }
            else
            {
                Console.WriteLine("No available medications found");
            }

            // Also check selected medications
            if (model.MedicationDispense.Medications != null && model.MedicationDispense.Medications.Any())
            {
                foreach (var med in model.MedicationDispense.Medications)
                {
                    var medInfo = model.MedicationDispense.AvailableMedications?
                        .FirstOrDefault(m => m.MedicationID == med.MedicationID);
                    Console.WriteLine($"Selected Med: {med.MedicationID}, Schedule from Available: {medInfo?.Schedule}");
                }
            }
            // ----------------------
            // CHECK MEDICATION SCHEDULES (with debug)
            // ----------------------
            hasHighScheduleMeds = false;
            if (model.MedicationDispense.Medications != null && model.MedicationDispense.Medications.Any())
            {
                Console.WriteLine("=== SCHEDULE VALIDATION DEBUG ===");
                foreach (var med in model.MedicationDispense.Medications)
                {
                    var medicationInfo = model.MedicationDispense.AvailableMedications
                        .FirstOrDefault(m => m.MedicationID == med.MedicationID);

                    Console.WriteLine($"Checking med {med.MedicationID}: Schedule = {medicationInfo?.Schedule}");

                    if (medicationInfo?.Schedule > 2)
                    {
                        hasHighScheduleMeds = true;
                        Console.WriteLine($"HIGH SCHEDULE DETECTED: {med.MedicationID} has schedule {medicationInfo.Schedule}");
                        break;
                    }
                }
                Console.WriteLine($"Final hasHighScheduleMeds: {hasHighScheduleMeds}");
            }

            // ----------------------
            // PRESCRIPTION / DOCTOR VALIDATION
            // ----------------------
            bool hasDoctorInfo = model.PrescriptionInfo.DoctorID.HasValue ||
                                (!string.IsNullOrWhiteSpace(model.PrescriptionInfo.DoctorName) &&
                                    !string.IsNullOrWhiteSpace(model.PrescriptionInfo.DoctorSurname));

            Console.WriteLine($"hasDoctorInfo: {hasDoctorInfo}");

            // Only validate prescription/doctor for Schedule 3+ medications
            if (hasHighScheduleMeds)
            {
                Console.WriteLine("HIGH SCHEDULE: Validating prescription/doctor");
                // For high schedule meds, require doctor info
                if (!hasDoctorInfo)
                {
                    ModelState.AddModelError("", "Schedule 3 or higher medications require doctor details.");
                }
                else
                {
                    // Validate doctor details if new doctor
                    if (!model.PrescriptionInfo.DoctorID.HasValue)
                    {
                        if (string.IsNullOrWhiteSpace(model.PrescriptionInfo.DoctorName))
                            ModelState.AddModelError("PrescriptionInfo.DoctorName", "Doctor first name is required.");
                        if (string.IsNullOrWhiteSpace(model.PrescriptionInfo.DoctorSurname))
                            ModelState.AddModelError("PrescriptionInfo.DoctorSurname", "Doctor surname is required.");
                        if (string.IsNullOrWhiteSpace(model.PrescriptionInfo.PracticeNumber))
                            ModelState.AddModelError("PrescriptionInfo.PracticeNumber", "Practice number is required.");
                    }
                }

                // For high schedule meds, require prescription file
                if (model.PrescriptionInfo.PrescriptionFile == null || model.PrescriptionInfo.PrescriptionFile.Length == 0)
                    ModelState.AddModelError("PrescriptionInfo.PrescriptionFile", "Prescription file is required for Schedule 3+ medications.");
            }
            // For OTC medications (Schedule 0-2), no prescription/doctor validation required
            else
            {
                Console.WriteLine("OTC DETECTED: Clearing prescription/doctor validation");
                // Clear any prescription file validation errors for OTC medications
                if (ModelState.ContainsKey("PrescriptionInfo.PrescriptionFile"))
                {
                    ModelState["PrescriptionInfo.PrescriptionFile"].Errors.Clear();
                    Console.WriteLine("Cleared PrescriptionFile validation errors");
                }

                // Also clear any doctor-related validation errors for OTC medications
                 var otcDoctorErrors = new[] {
                    "PrescriptionInfo.DoctorName",
                    "PrescriptionInfo.DoctorSurname",
                    "PrescriptionInfo.PracticeNumber"
};

                foreach (var errorKey in otcDoctorErrors)
                {
                    if (ModelState.ContainsKey(errorKey))
                    {
                        ModelState[errorKey].Errors.Clear();
                        Console.WriteLine($"Cleared {errorKey} validation errors");
                    }
                }
            }
                ModelState.Remove("MedicationDispense.Subtotal");
                ModelState.Remove("MedicationDispense.VAT");
                ModelState.Remove("MedicationDispense.Total");

                // Also remove per-medication fields that are numeric
                for (int i = 0; i < model.MedicationDispense.Medications.Count; i++)
                {
                    ModelState.Remove($"MedicationDispense.Medications[{i}].UnitPrice");
                }

                if (model.PharmacistID <= 0)
                ModelState.AddModelError("", "Pharmacist authentication required.");
            if (string.IsNullOrEmpty(model.Status))
                ModelState.AddModelError("", "Status is required.");

            if (!ModelState.IsValid)
            {
                // Comprehensive debug: Show ALL validation errors
                var errors = new List<string>();

                Console.WriteLine("=== MODELSTATE VALIDATION ERRORS ===");
                foreach (var key in ModelState.Keys)
                {
                    var state = ModelState[key];
                    if (state.Errors.Count > 0)
                    {
                        foreach (var error in state.Errors)
                        {
                            var errorMessage = $"{key}: {error.ErrorMessage}";
                            errors.Add(errorMessage);
                            Console.WriteLine($"VALIDATION ERROR: {errorMessage}");
                        }
                    }
                }

                // Also check which fields have values
                Console.WriteLine("=== FORM FIELD VALUES ===");
                Console.WriteLine($"DoctorID: {model.PrescriptionInfo.DoctorID}");
                Console.WriteLine($"DoctorName: {model.PrescriptionInfo.DoctorName}");
                Console.WriteLine($"DoctorSurname: {model.PrescriptionInfo.DoctorSurname}");
                Console.WriteLine($"PracticeNumber: {model.PrescriptionInfo.PracticeNumber}");
                Console.WriteLine($"PrescriptionFile: {model.PrescriptionInfo.PrescriptionFile?.FileName ?? "NULL"}");
                Console.WriteLine($"CustomerIsExisting: {model.CustomerInfo.IsExistingCustomer}");
                Console.WriteLine($"CustomerID: {model.CustomerInfo.CustomerID}");

                if (errors.Count > 0)
                {
                    TempData["Error"] = $"Please correct the form errors: {string.Join("; ", errors)}";
                }
                else
                {
                    TempData["Error"] = "Please correct the form errors (no specific errors captured).";
                }

                return View(model);
            }

            // ----------------------
            // SAVE PRESCRIPTION FILE (only if provided)
            // ----------------------
            string? fileNameOnly = null;
            if (model.PrescriptionInfo.PrescriptionFile != null && model.PrescriptionInfo.PrescriptionFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "prescriptions");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                fileNameOnly = $"{Guid.NewGuid()}_{Path.GetFileName(model.PrescriptionInfo.PrescriptionFile.FileName)}";
                var fullPath = Path.Combine(uploadsFolder, fileNameOnly);

                using var fileStream = new FileStream(fullPath, FileMode.Create);
                await model.PrescriptionInfo.PrescriptionFile.CopyToAsync(fileStream);
            }

            model.PrescriptionInfo.PrescriptionFilePath = fileNameOnly;

            // ----------------------
            // CALCULATE TOTALS
            // ----------------------
            var priceLookup = model.MedicationDispense.AvailableMedications
                .ToDictionary(m => m.MedicationID, m => m.CurrentPrice);

            decimal subtotal = 0m;
            foreach (var item in model.MedicationDispense.Medications)
            {
                if (item == null) continue;
                decimal unitPrice = priceLookup.TryGetValue(item.MedicationID, out var p) ? p : item.UnitPrice;
                subtotal += item.Quantity * unitPrice;
                item.UnitPrice = unitPrice;
            }

                ModelState.Remove("MedicationDispense.Subtotal");
                ModelState.Remove("MedicationDispense.VAT");
                ModelState.Remove("MedicationDispense.Total");

                // Also remove per-medication fields that are numeric
                for (int i = 0; i < model.MedicationDispense.Medications.Count; i++)
                {
                    ModelState.Remove($"MedicationDispense.Medications[{i}].UnitPrice");
                }

                model.MedicationDispense.Subtotal = subtotal;
                model.MedicationDispense.VAT = subtotal * 0.15m; // or your actual VAT rate
                model.MedicationDispense.Total = model.MedicationDispense.Subtotal + model.MedicationDispense.VAT;

                // ----------------------
                // PROCESS DISPENSE
                // ----------------------
                var result = await _repository.ProcessWalkInDispenseAsync(model);

            if (result.Success)
            {
                if (result.NewCustomerID.HasValue && !string.IsNullOrEmpty(result.NewCustomerPassword))
                {
                    TempData["Success"] = $"Dispense recorded. Password: {result.NewCustomerPassword}";
                }
                else
                {
                    TempData["Success"] = $"Dispense recorded. ";
                }

                return RedirectToAction("WalkIns");
            }
            else
            {
                TempData["Error"] = result.Message;
                return View(model);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing walk-in dispense");
            TempData["Error"] = "An error occurred while processing your request. Please try again.";
            return View(model);
        }
        }
        private string GenerateMedicationXml(List<MedicationItemModel> medications)
        {
            if (medications == null || !medications.Any())
                return "<Medications />";

            var medsXml = new XElement("Medications",
                medications.Select(m =>
                    new XElement("Medication",
                        new XElement("MedicationID", m.MedicationID),
                        new XElement("Instruction", m.Instructions ?? string.Empty),
                        new XElement("Quantity", m.Quantity),
                        new XElement("Repeat", m.Repeat),          // Added Repeat
                        new XElement("RepeatLeft", m.RepeatLeft)   // Added RepeatLeft
                    )
                )
            );

            return medsXml.ToString();
        }


        private int GetCurrentPharmacistId()
        {
            var pharmacistIdClaim = User.FindFirst("PharmacistID")?.Value;
            if (!string.IsNullOrEmpty(pharmacistIdClaim) && int.TryParse(pharmacistIdClaim, out int pharmacistId))
            {
                return pharmacistId;
            }

            _logger.LogWarning("Could not determine current pharmacist ID from claims.");
            return 0; // Or throw exception if you prefer
        }
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            try
            {
                var pharmacistId = int.Parse(User.FindFirst("PharmacistID")?.Value ?? "0");
                _logger.LogInformation("Loading profile for PharmacistID: {PharmacistID}", pharmacistId);

                var profile = await _repository1.GetProfileAsync(pharmacistId);
                if (profile == null)
                {
                    return View(new ProfilePageViewModel
                    {
                        PharmacistProfile = new PharmacistProfileModel(),
                        ChangePassword = new ChangePasswordModel()
                    });
                }

                var viewModel = new ProfilePageViewModel
                {
                    PharmacistProfile = profile,
                    ChangePassword = new ChangePasswordModel()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading profile");
                return View(new ProfilePageViewModel
                {
                    PharmacistProfile = new PharmacistProfileModel(),
                    ChangePassword = new ChangePasswordModel()
                });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile([FromBody] PharmacistProfileModel pharmacistProfile)
        {
            try
            {
                var pharmacistId = int.Parse(User.FindFirst("PharmacistID")?.Value ?? "0");
                pharmacistProfile.PharmacistID = pharmacistId;

                _logger.LogInformation("UpdateProfile (AJAX) called for PharmacistID: {PharmacistID}", pharmacistId);
                _logger.LogInformation("Update data - Email: {Email}, Phone: {Phone}",
                    pharmacistProfile.Email, pharmacistProfile.CellphoneNumber);

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    _logger.LogWarning("ModelState invalid: {Errors}", string.Join(", ", errors));

                    return Json(new
                    {
                        success = false,
                        message = "Please fix validation errors",
                        errors = errors
                    });
                }

                _logger.LogInformation("Calling UpdateProfileAsync...");
                await _repository1.UpdateProfileAsync(pharmacistProfile);
                _logger.LogInformation("UpdateProfileAsync completed successfully");

                // Get updated profile data
                var updatedProfile = await _repository1.GetProfileAsync(pharmacistId);

                return Json(new
                {
                    success = true,
                    message = "Profile updated successfully!",
                    data = new
                    {
                        email = updatedProfile.Email,
                        phone = updatedProfile.CellphoneNumber,
                        name = updatedProfile.Name,
                        surname = updatedProfile.Surname,
                        hcrn = updatedProfile.HCRN,
                        idNumber = updatedProfile.IDNumber
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile via AJAX");
                return Json(new
                {
                    success = false,
                    message = "Error updating profile: " + ex.Message
                });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordModel changePassword)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");

                _logger.LogInformation("ChangePassword (AJAX) called for UserID: {UserID}", userId);

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    _logger.LogWarning("ModelState invalid: {Errors}", string.Join(", ", errors));

                    return Json(new
                    {
                        success = false,
                        message = "Please fix validation errors",
                        errors = errors
                    });
                }

                _logger.LogInformation("Calling ChangePasswordAsync...");
                var success = await _repository1.ChangePasswordAsync(userId, changePassword.CurrentPassword, changePassword.NewPassword);

                if (success)
                {
                    return Json(new
                    {
                        success = true,
                        message = "Password changed successfully!"
                    });
                }

                return Json(new
                {
                    success = false,
                    message = "Unknown error occurred while changing password."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password via AJAX");

                string errorMessage = ex.Message;
                if (ex.Message.Contains("Current password is incorrect"))
                {
                    errorMessage = "Current password is incorrect.";
                }

                return Json(new
                {
                    success = false,
                    message = errorMessage
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetProfileData()
        {
            try
            {
                var pharmacistId = int.Parse(User.FindFirst("PharmacistID")?.Value ?? "0");
                var profile = await _repository1.GetProfileAsync(pharmacistId);

                if (profile == null)
                {
                    return Json(new { success = false, message = "Profile not found" });
                }

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        name = profile.Name,
                        surname = profile.Surname,
                        email = profile.Email,
                        phone = profile.CellphoneNumber,
                        hcrn = profile.HCRN,
                        idNumber = profile.IDNumber
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting profile data");
                return Json(new { success = false, message = "Error loading profile data" });
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> Profile(PharmacistProfileModel model)
        //{
        //    if (!ModelState.IsValid)
        //        return View(model);

        //    // Update only editable fields
        //    await _repository1.UpdateProfileAsync(model);

        //    // Optional: refresh FullName claim if needed
        //    await RefreshFullNameClaim(model);

        //    TempData["Success"] = "Profile updated successfully!";
        //    return RedirectToAction("Profile");
        //}

        // Main Prescription page
        public async Task<IActionResult> Prescription()
        {
            var prescriptions = await _repository1.GetPrescriptionsAsync();
            return View(prescriptions);
        }

        // AJAX: Get prescription details
        [HttpGet]
        public async Task<IActionResult> GetPrescriptionDetails(int id)
        {
            var pres = await _repository1.GetPrescriptionDetailsAsync(id);
            if (pres == null) return NotFound();

            return Json(pres);
        }

        // AJAX: Get doctor list
        [HttpGet]
        public async Task<IActionResult> GetDoctorList()
        {
            try
            {
                Console.WriteLine("GetDoctorList called");
                var doctors = await _repository1.GetDoctorListAsync();
                Console.WriteLine($"Retrieved {doctors?.Count() ?? 0} doctors");

                if (doctors == null || !doctors.Any())
                {
                    Console.WriteLine("No doctors found or null returned");
                    return Json(new List<DoctorModel>());
                }

                // Log first doctor to verify data
                if (doctors.Any())
                {
                    var firstDoctor = doctors.First();
                    Console.WriteLine($"First doctor - ID: {firstDoctor.DoctorID}, Name: {firstDoctor.DoctorName}");
                }

                return Json(doctors);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetDoctorList: {ex}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // AJAX: Update prescription (status, doctor, optional file)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePrescription(
             int prescriptionID,
             string newStatus,
             int doctorID,
             IFormFile? prescriptionFile = null)
        {
            try
            {
                string? fileNameOnly = null;

                if (prescriptionFile != null && prescriptionFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "prescriptions");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    fileNameOnly = $"{Guid.NewGuid()}_{Path.GetFileName(prescriptionFile.FileName)}";
                    var fullPath = Path.Combine(uploadsFolder, fileNameOnly);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await prescriptionFile.CopyToAsync(stream);
                    }
                }

                await _repository1.UpdatePrescriptionAsync(prescriptionID, newStatus, doctorID, fileNameOnly);

                return Json(new { success = true, message = "Prescription updated successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> UpdatePrescription(IFormCollection form)
        //{
        //    int prescriptionID = int.Parse(form["prescriptionID"]);
        //    string newStatus = form["newStatus"];
        //    int doctorID = int.Parse(form["doctorID"]);

        //    IFormFile uploadedFile = form.Files["prescriptionFile"];

        //    // Save the file (optional)
        //    string filePath = null;
        //    if (uploadedFile != null && uploadedFile.Length > 0)
        //    {
        //        var fileName = Path.GetFileName(uploadedFile.FileName);
        //        var savePath = Path.Combine(_env.WebRootPath, "uploads", fileName);
        //        using (var stream = new FileStream(savePath, FileMode.Create))
        //        {
        //            await uploadedFile.CopyToAsync(stream);
        //        }
        //        filePath = "/uploads/" + fileName; // relative path for front-end
        //    }

        //    await _repository1.UpdatePrescriptionAsync(prescriptionID, newStatus, doctorID, filePath);

        //    return Ok();
        //}


        // Refresh FullName claim in cookie so header updates immediately
        private async Task RefreshFullNameClaim(PharmacistProfileModel profile)
        {
            var claimsIdentity = User.Identity as ClaimsIdentity;
            if (claimsIdentity != null)
            {
                var fullNameClaim = claimsIdentity.FindFirst("FullName");
                if (fullNameClaim != null)
                {
                    claimsIdentity.RemoveClaim(fullNameClaim);
                    claimsIdentity.AddClaim(new Claim("FullName", profile.Name + " " + profile.Surname));
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));
                }
            }
        }

        public IActionResult Report() => View();
        [HttpGet]
        public async Task<IActionResult> GetReportData(
       DateTime? fromDate = null,
       DateTime? toDate = null,
       string groupBy = "Customer",
       string sortBy = "name",
       int? scheduleFilter = null,
       bool includeInstructions = true)
        {
            try
            {
                // Get current pharmacist ID from claims
                var pharmacistId = int.Parse(User.FindFirst("PharmacistID")?.Value ?? User.FindFirst("UserID")?.Value ?? "0");

                var request = new ReportRequestModel
                {
                    PharmacistID = pharmacistId,
                    FromDate = fromDate,
                    ToDate = toDate,
                    GroupBy = groupBy,
                    SortBy = sortBy,
                    ScheduleFilter = scheduleFilter,
                    IncludeInstructions = includeInstructions
                };

                var reportData = await _repository1.GetPharmacistReportAsync(request);
                var summary = await _repository1.GetReportSummaryAsync(request);

                // Group the data and return
                var groupedResult = new GroupedReportResult
                {
                    Summary = summary,
                    Details = reportData.ToList(),
                    GrandTotal = reportData.Sum(x => x.TotalDue)
                };

                return Json(groupedResult);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        public class PrescriptionReportModel
        {
            public DateTime PrescriptionDate { get; set; }
            public string CustomerName { get; set; }
            public string MedicationName { get; set; }
            public int Schedule { get; set; }
            public int? Quantity { get; set; }
            public decimal TotalDue { get; set; }
            public string CustomerIDNumber { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> GeneratePDFReport(
      DateTime? fromDate = null,
      DateTime? toDate = null,
      string groupBy = "Customer",
      string sortBy = "name",
      int? scheduleFilter = null,
      bool includeInstructions = true)
        {
            try
            {

                var pharmacistId = int.Parse(User.FindFirst("PharmacistID")?.Value
                                           ?? User.FindFirst("UserID")?.Value ?? "0");

                var request = new ReportRequestModel
                {
                    PharmacistID = pharmacistId,
                    FromDate = fromDate,
                    ToDate = toDate,
                    GroupBy = groupBy,
                    SortBy = sortBy,
                    ScheduleFilter = scheduleFilter,
                    IncludeInstructions = includeInstructions
                };

                // Fetch report data
                var reportData = (await _repository1.GetPharmacistReportAsync(request)).ToList();

                var summary = await _repository1.GetReportSummaryAsync(request);
                var pharmacistName = User.FindFirst("FullName")?.Value ?? "Unknown Pharmacist";
                var groups = GroupData(reportData, groupBy);

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(1, Unit.Centimetre);

                        // Header
                        page.Header()
                            .PaddingBottom(10)
                            .Row(row =>
                            {
                                row.RelativeItem().Column(col =>
                                {
                                    col.Item().Text("Ibhayi Pharmacy - Pharmacist Report").Bold().FontSize(16);
                                    col.Item().Text($"Pharmacist: {pharmacistName}").FontSize(12);
                                    col.Item().Text($"Date Range: {request.FromDate:yyyy-MM-dd} to {request.ToDate:yyyy-MM-dd}").FontSize(10);
                                    col.Item().Text($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}").FontSize(10);
                                });

                                row.ConstantItem(120).AlignRight().Column(col =>
                                {
                                    col.Item().Text("Summary").Bold().FontSize(12);
                                    col.Item().Text($"Prescriptions: {summary?.TotalPrescriptions ?? 0}").FontSize(9);
                                    col.Item().Text($"Patients: {summary?.TotalPatients ?? 0}").FontSize(9);
                                    col.Item().Text($"Revenue: R {(summary?.TotalRevenue ?? 0):F2}").FontSize(9);
                                });
                            });

                        // Content
                        page.Content()
                            .PaddingVertical(5)
                            .Column(column =>
                            {
                                if (!groups.Any())
                                {
                                    column.Item()
                                          .PaddingTop(50)
                                          .AlignCenter()
                                          .Text("No data found for the selected criteria")
                                          .FontColor(Colors.Grey.Medium);
                                }
                                else
                                {
                                    foreach (var group in groups)
                                    {
                                        column.Item()
                                              .PaddingTop(10)
                                              .Background(Colors.Grey.Lighten3)
                                              .Padding(5)
                                              .Text(group.Key).SemiBold().FontSize(12);

                                        column.Item().Table(table =>
                                        {
                                            table.ColumnsDefinition(columns =>
                                            {
                                                columns.ConstantColumn(80);
                                                if (groupBy != "Customer") columns.RelativeColumn();
                                                if (groupBy != "Medication") columns.RelativeColumn();
                                                if (groupBy != "Schedule") columns.ConstantColumn(60);
                                                columns.ConstantColumn(40);
                                                columns.ConstantColumn(70);
                                            });

                                            table.Header(header =>
                                            {
                                                header.Cell().Element(CellText("Date"));
                                                if (groupBy != "Customer") header.Cell().Element(CellText("Patient"));
                                                if (groupBy != "Medication") header.Cell().Element(CellText("Medication"));
                                                if (groupBy != "Schedule") header.Cell().Element(CellText("Schedule"));
                                                header.Cell().Element(CellText("Qty"));
                                                header.Cell().Element(CellText("Total"));
                                            });

                                            decimal groupTotal = 0;
                                            foreach (var item in group.Items)
                                            {
                                                table.Cell().Element(CellText(GetFormattedDate(item.PrescriptionDate)));
                                                if (groupBy != "Customer") table.Cell().Element(CellText(item.CustomerName ?? ""));
                                                if (groupBy != "Medication") table.Cell().Element(CellText(item.MedicationName ?? ""));
                                                if (groupBy != "Schedule") table.Cell().Element(CellText($"S{item.Schedule}"));
                                                table.Cell().Element(CellText(item.Quantity.ToString())); // <-- fixed
                                                table.Cell().Element(CellText($"R {item.TotalDue:F2}"));

                                                groupTotal += item.TotalDue;
                                            }


                                            int colspan = groupBy switch
                                            {
                                                "Customer" => 3,
                                                "Medication" => 3,
                                                "Schedule" => 2,
                                                _ => 4
                                            };

                                            table.Footer(footer =>
                                            {
                                                footer.Cell().ColumnSpan((uint)colspan)
                                                      .Element(CellText("Sub-total:", true));
                                                footer.Cell().Element(CellText($"R {groupTotal:F2}", true));
                                            });
                                        });

                                        column.Item().PaddingBottom(10);
                                    }

                                    // Grand total
                                    column.Item()
                                          .PaddingTop(10)
                                          .Background(Colors.Blue.Lighten5)
                                          .Padding(5)
                                          .Row(row =>
                                          {
                                              row.RelativeItem().Element(CellText("Grand Total:", true));
                                              row.ConstantItem(100).Element(CellText($"R {reportData.Sum(x => x.TotalDue):F2}", true));
                                          });
                                }
                            });

                        page.Footer()
                            .AlignCenter()
                            .Text(x =>
                            {
                                x.Span("Page ").FontSize(8);
                                x.CurrentPageNumber().FontSize(8);
                                x.Span(" of ").FontSize(8);
                                x.TotalPages().FontSize(8);
                            });

                    });
                });

                var pdfBytes = document.GeneratePdf();
                return File(pdfBytes, "application/pdf", $"PharmacistReport_{DateTime.Now:yyyyMMddHHmmss}.pdf");
            }
            catch (Exception ex)
            {
                return Content($"PDF Generation Failed: {ex.Message}\n{ex.StackTrace}", "text/plain");
            }
        }
        private static Action<IContainer> CellText(string text, bool bold = false)
        {
            return container =>
            {
                var txt = container.Text(text).FontSize(8);
                if (bold) txt.Bold();
            };
        }

        private List<ReportGroup<PharmacistReportModel>> GroupData(List<PharmacistReportModel> reportData, string groupBy)
        {
            return groupBy switch
            {
                "Customer" => reportData.GroupBy(x => $"{x.CustomerName}")
                                        .Select(g => new ReportGroup<PharmacistReportModel> { Key = $"Patient: {g.Key}", Items = g.ToList() })
                                        .ToList(),

                "Medication" => reportData.GroupBy(x => x.MedicationName ?? "Unknown")
                                          .Select(g => new ReportGroup<PharmacistReportModel> { Key = $"Medication: {g.Key}", Items = g.ToList() })
                                          .ToList(),

                "Schedule" => reportData.GroupBy(x => $"Schedule {x.Schedule}")
                                        .Select(g => new ReportGroup<PharmacistReportModel> { Key = g.Key, Items = g.ToList() })
                                        .ToList(),

                _ => reportData.GroupBy(x => $"{x.CustomerName} (ID: {x.CustomerIDNumber})")
                               .Select(g => new ReportGroup<PharmacistReportModel> { Key = $"Patient: {g.Key}", Items = g.ToList() })
                               .ToList()
            };
        }

        private string GetFormattedDate(DateTime? date)
        {
            return date?.ToString("yyyy-MM-dd") ?? "N/A";
        }

        // Other action methods remain unchanged
        //public IActionResult Prescription() => View();
        public IActionResult Medication() => View();
        public IActionResult Doctor() => View();
        public IActionResult Patient() => View();
        //public IActionResult Report() => View();
        //public IActionResult Profile() => View();

        private void LogModelStateErrors()
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            _logger.LogWarning("ModelState invalid: {Errors}", string.Join("; ", errors));
        }
    }
    // ViewModel for the dashboard
    // ViewModel for the dashboard
    public class PharmacistDashboardViewModel
    {
        public DashboardStatsModel DashboardStats { get; set; } = new DashboardStatsModel();
        public IEnumerable<ActivePrescriptionModel> ActivePrescriptions { get; set; } = new List<ActivePrescriptionModel>();
        public string UserFullName { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
    }
}