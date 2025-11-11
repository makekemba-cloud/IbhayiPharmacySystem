using IbhayiPharmacy.Data.Models.PharmacyManager;
using IbhayiPharmacy.Data.Repository;
using IbhayiPharmacy.Data.Services;
using IbhayiPharmacy.Data.Utilis;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using QuestPDF.Helpers;
using System.Reflection;


namespace IbhayiPharmacy.UI.Controllers
{
    public class PharmacistsController : Controller
    {
        private readonly IPharmacistsRepository _repo;
        private readonly IPharmacyDetailsRepository _pm;
        private readonly EmailService _emailService;

        public PharmacistsController(IPharmacistsRepository repo, IPharmacyDetailsRepository pm)
        {
            _repo = repo;
            _pm = pm;
            _emailService = new EmailService();
        }
        public async Task<IActionResult> Pharmacists(string searchTerm = null, int page = 1)
        {
            int pageSize = 5;
            IEnumerable<Pharmacist> pharmacists;
            int totalPharmacists = 0;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                pharmacists = await _repo.SearchAsync(searchTerm);
            }
            else
            {
                pharmacists = await _repo.GetAllPharmacistsAsync();
            }

            totalPharmacists = pharmacists.Count();
            //ViewBag.TotalPharmacists = await _repo.CountPharmacistsAsync();
            pharmacists = pharmacists.Skip((page - 1) * pageSize).Take(pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalPharmacists / (double)pageSize);
            ViewBag.SearchTerm = searchTerm;


            return View(pharmacists);
        }

        [HttpGet]
        public IActionResult AddPharmacist()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddPharmacist(Pharmacist pharmacist)
        {
            try
            {
                // 🔹 Model validation (includes South African ID validation)
                if (!ModelState.IsValid)
                {
                    return View(pharmacist);
                }

                // 🔹 Additional SA ID check (first 6 digits = valid date)
                string birthDatePart = pharmacist.IDNumber.Substring(0, 6);
                if (!DateTime.TryParseExact(birthDatePart, "yyMMdd",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out DateTime birthDate))
                {
                    TempData["unsuccessfulID"] = "The first 6 digits of the ID must be a valid date (YYMMDD).";
                    return View(pharmacist);
                }

                if (birthDate > DateTime.Today)
                {
                    TempData["unsuccessfulID"] = "ID Number contains an invalid birth date.";
                    return View(pharmacist);
                }

                // 🔹 Check for duplicates (case-insensitive)
                var existingHCRN = await _repo.GetByPracticeNumber(pharmacist.HCRN);
                var existingEmail = await _repo.GetByEmail(pharmacist.Email);
                var existingCellphone = await _repo.GetByContactNumber(pharmacist.CellphoneNumber);
                var existingID = await _repo.GetByIDNumber(pharmacist.IDNumber);

                bool hasError = false;

                if (existingHCRN != null)
                {
                    TempData["unsuccessfulHCRN"] = "A pharmacist with this HCRN already exists!";
                    hasError = true;
                }
                if (existingEmail != null)
                {
                    TempData["unsuccessfulEmail"] = "A pharmacist with this email already exists!";
                    hasError = true;
                }
                if (existingCellphone != null)
                {
                    TempData["unsuccessfulPhone"] = "A pharmacist with this cellphone number already exists!";
                    hasError = true;
                }
                if (existingID != null)
                {
                    TempData["unsuccessfulID"] = "A pharmacist with this ID Number already exists!";
                    hasError = true;
                }

                if (hasError)
                {
                    return View(pharmacist);
                }

                // 🔹 Generate password & send email
                string password = PasswordGenerator.Generate(pharmacist.Surname);
                bool added = await _repo.AddPharmacistAsync(pharmacist, password);

                if (added)
                {
                    _emailService.SendEmail(
                        pharmacist.Email,
                        "Group-10 Welcome Pharmacist",
                        $"Hi {pharmacist.Name},\n\nYour account has been created.\nYour password is: {password}"
                    );

                    TempData["SuccessMessage"] = "Pharmacist added successfully!";
                    return RedirectToAction("AddPharmacist");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to add pharmacist.";
                }
            }
            catch (SqlException ex)
            {
                TempData["ErrorMessage"] = "A database error occurred.";
                return View(pharmacist);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred.";
                return View(pharmacist);
            }

            return View(pharmacist);
        }

        [HttpGet]
        public async Task<IActionResult> EditPharmacist(int id)
        {
            var pharmacist = await _repo.GetPharmacistByIdAsync(id);
            if (pharmacist == null) return NotFound();
            return View(pharmacist);
        }

        [HttpPost]
        public async Task<IActionResult> EditPharmacist(Pharmacist model)
        {           

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var updated = await _repo.UpdatePharmacistAsync(model);
                if (updated)
                {
                    TempData["msg"] = "Successfully updated";
                }
                else
                {
                    TempData["msg"] = "Could not be updated";
                }                
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Something went wrong";
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> DeletePharmacist(int id)
        {
            // 1. Retrieve the pharmacist by ID
            var pharmacist = await _repo.GetPharmacistByIdAsync(id);

            // 2. Handle case where not found
            if (pharmacist == null)
            {
                TempData["msg"] = "Pharmacist not found.";
                return RedirectToAction("Pharmacists");
            }
            // 🏥 Check if this pharmacist is currently the Responsible Pharmacist
            var pharmacy = await _pm.GetPharmacyByIdAsync(1);
            if (pharmacy != null && pharmacy.PharmacistID == id)
            {
                TempData["responsiblePharmacist"] = "You cannot delete the Responsible Pharmacist. Please assign another first.";
                return RedirectToAction("Pharmacists");
            }


            // 3. Pass the pharmacist to the delete confirmation view
            return View(pharmacist);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePharmacistConfirmed(int id)
        {
            try
            {
                bool deleted = await _repo.DeletePharmacistAsync(id);

                if (deleted)
                    TempData["msg"] = "Pharmacist successfully deleted.";
                else
                    TempData["msg"] = "Failed to delete pharmacist.";
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }

            return RedirectToAction("Pharmacists");
        }
        [HttpGet]
        public async Task<IActionResult> InActivePharmacists(string searchTerm = null, int page = 1)
        {
            int pageSize = 5; // You can adjust page size
            IEnumerable<Pharmacist> pharmacists;
            int totalPharmacists = 0;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                // Search inactive pharmacists by name, surname, practice number, or email
                pharmacists = await _repo.SearchInactivePharmacistsAsync(searchTerm.Trim());
            }
            else
            {
                // Get all inactive pharmacists
                pharmacists = await _repo.GetInactivePharmacistsAsync();
            }

            totalPharmacists = pharmacists.Count();

            // Paging
            pharmacists = pharmacists.Skip((page - 1) * pageSize).Take(pageSize);

            // Pass info to View
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalPharmacists / (double)pageSize);
            ViewBag.SearchTerm = searchTerm;

            return View(pharmacists);
        }


        // POST: RestorePharmacist
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestorePharmacist(int pharmacistID)
        {
            try
            {
                var success = await _repo.RestorePharmacistAsync(pharmacistID);
                TempData["msg1"] = success
                    ? "Pharmacist restored successfully."
                    : "Failed to restore pharmacist.";

                return RedirectToAction(nameof(InActivePharmacists));
            }
            catch (Exception ex)
            {
                TempData["msg"] = $"Error restoring pharmacist: {ex.Message}";
                return RedirectToAction(nameof(InActivePharmacists));
            }
        }
    }
}

