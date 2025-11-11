using IbhayiPharmacy.Data.Models.PharmacyManager;
using IbhayiPharmacy.Data.Repository;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.XlsIO.Interfaces;

namespace IbhayiPharmacy.UI.Controllers
{
    public class DosageFormController : Controller
    {
        private readonly IDosageFormRepository _dosageRepo;

        public DosageFormController(IDosageFormRepository dosageRepo)
        {
            _dosageRepo = dosageRepo;
        }

        public IActionResult AddDosageForm()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddDosageForm(DosageForm dosageForm)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(dosageForm);
                }

                // 🔹 Check for duplicate by Name (case-insensitive)
                var existingDosageForm = await _dosageRepo.GetByNameAsync(dosageForm.Name);
                if (existingDosageForm != null)
                {
                    TempData["unsuccessful"] = "This dosage form already exists!";
                    return View(dosageForm);
                }

                bool addDosageResult = await _dosageRepo.AddDosageAsync(dosageForm);
                if (addDosageResult)
                {
                    TempData["msg"] = "Successfully added";
                }
                else
                {
                    TempData["msg"] = "Not added";
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Something went wrong";
            }
            return View(dosageForm);
        }

        [HttpGet]
        public async Task<IActionResult> EditDosageForm(int id)
        {
            var dosageForm = await _dosageRepo.GetDosageByIdAsync(id);
            if (dosageForm == null)
            {
                return NotFound();
            }
            return View(dosageForm);
        }

        // POST: Save changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDosageForm(DosageForm model)
        {
            if (!ModelState.IsValid)
                return View(model);


            // 🔹 Check for duplicate by Name (case-insensitive)
            var existingDosageForm = await _dosageRepo.GetByNameAsync(model.Name);
            if (existingDosageForm != null)
            {
                TempData["unsuccessful"] = "This dosage form already exists!";
                return View(model);
            }

            bool updated = await _dosageRepo.UpdateDosageAsync(model);
            if (updated)
            {
                TempData["msg"] = "Dosage Form updated successfully!";
            }
            else
            {
                TempData["msg"] = "Failed to update Dosage Form.";
            }

            return RedirectToAction("EditDosageForm"); 
        }

    
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var dosageForm = await _dosageRepo.GetDosageByIdAsync(id);
            if (dosageForm == null)
                return NotFound();

            return View("Delete", dosageForm);
        }
                
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int dosageFormID)
        {
            try
            {
                bool deleted = await _dosageRepo.DeleteDosageAsync(dosageFormID);
              
            }
            catch
            {
                TempData["msg"] = "An error occurred during deletion.";
            }

            return RedirectToAction("DosageForm"); // back to list
        }
        public async Task<IActionResult> DosageForm(string searchTerm = null, int page = 1)
        {
            int pageSize = 5;
            IEnumerable<DosageForm> dosageForms;
            int totalCount;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                dosageForms = await _dosageRepo.SearchAsync(searchTerm);
                totalCount = dosageForms.Count();
            }
            else
            {
                dosageForms = await _dosageRepo.GetAllDosagesAsync();
                totalCount = await _dosageRepo.CountDosageAsync();
            }

            ViewBag.TotalDosageForms = await _dosageRepo.CountDosageAsync();
            // Apply pagination
            dosageForms = dosageForms
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Pass pagination details to the view
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.SearchTerm = searchTerm;

            return View(dosageForms);
        }

        [HttpGet]
        public async Task<IActionResult> InActiveDosageForms(string searchTerm, int page = 1)
        {
            int pageSize = 5;
            IEnumerable<DosageForm> inactiveDosageForms;
            int totalCount;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                inactiveDosageForms = await _dosageRepo.SearchInactiveDosageFormsAsync(searchTerm);
                totalCount = inactiveDosageForms.Count();
            }
            else
            {
                inactiveDosageForms = await _dosageRepo.GetInactiveDosageFormsAsync();
                totalCount = await _dosageRepo.CountInactiveDosageFormsAsync();
            }

            // Pagination logic
            inactiveDosageForms = inactiveDosageForms
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            
            // Pagination info
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.SearchTerm = searchTerm;
            ViewBag.TotalInactive = await _dosageRepo.CountInactiveDosageFormsAsync();

            return View(inactiveDosageForms);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int dosageFormID)
        {
            if (dosageFormID <= 0)
            {
                TempData["msg"] = "Invalid Dosage Form ID.";
                return RedirectToAction("InActiveDosageForms");
            }

            try
            {
                await _dosageRepo.RestoreDosageFormAsync(dosageFormID);
                TempData["msg"] = "Dosage form restored successfully!";
            }
            catch
            {
                TempData["msg"] = "Error occurred while restoring the dosage form.";
            }

            return RedirectToAction("InActiveDosageForms");
        }
    }
}
