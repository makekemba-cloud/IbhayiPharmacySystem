using IbhayiPharmacy.Data.Models.Pharmacist;
using IbhayiPharmacy.Data.Models.PharmacyManager;
using IbhayiPharmacy.Data.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuestPDF.Helpers;


namespace IbhayiPharmacy.UI.Controllers
{
    public class MedicationController : Controller
    {
        private readonly IMedicationRepository _medicationRepo;
        private readonly ISupplierRepository _supplierRepo;
        private readonly IDosageFormRepository _dosageFormRepo;
        private readonly IActiveIngredientRepository _activeIngredientRepo;

        public MedicationController(IMedicationRepository medicationRepo,ISupplierRepository supplierRepo, IDosageFormRepository dosageFormRepo, IActiveIngredientRepository activeIngredientRepo)
        {
            _medicationRepo = medicationRepo;
            _supplierRepo = supplierRepo;
            _dosageFormRepo = dosageFormRepo;
            _activeIngredientRepo = activeIngredientRepo;
        }

        [HttpGet]
        public async Task<IActionResult> AddMedication()
        {
            var model = new MedicationViewModel();
            await PopulateDropdownsAsync();
            model.Ingredients.Add(new MedicationIngredientVM());
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddMedication(MedicationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(model);
            }
            var existingMedicationName = await _medicationRepo.GetByMedicationName(model.Name);
            // Check for duplicate ingredients
            var duplicateIngredients = model.Ingredients
                                            .GroupBy(i => i.ActiveIngredientID)
                                            .Where(g => g.Count() > 1)
                                            .Select(g => g.Key)
                                            .ToList();

            if (duplicateIngredients.Any())
            {
                TempData["ErrorMessage"] = "You cannot add the same ingredient more than once.";
                await PopulateDropdownsAsync();
                return View(model);
            }
            if(existingMedicationName != null)
            {
                TempData["ExistingMedication"] = "Medication with this name exist!";
                await PopulateDropdownsAsync();
                return View(model);
            }

            int medicationId = await _medicationRepo.AddMedicationAsync(model);
            await _medicationRepo.AddMedicationIngredientsAsync(medicationId, model.Ingredients);

            TempData["msg"] = "Medication successfully added.";
            return RedirectToAction("AddMedication");
        }

        private async Task PopulateDropdownsAsync()
        {
            ViewBag.DosageForms = new SelectList(await _medicationRepo.GetDosageFormsAsync(), "DosageFormID", "Name");
            ViewBag.Suppliers = new SelectList(await _medicationRepo.GetSuppliersAsync(), "SupplierID", "Name");
            ViewBag.ActiveIngredients = new SelectList(await _medicationRepo.GetActiveIngredientsAsync(), "ActiveIngredientID", "Name");
        }



        [HttpGet]
        public async Task<IActionResult> Medication(string searchTerm, int page = 1)
        {
            int pageSize = 5;
            IEnumerable<MedicationDisplayVM> medications;

            if (!string.IsNullOrEmpty(searchTerm))
            {
                medications = await _medicationRepo.SearchMedications(searchTerm);
            }
            else
            {
                medications = await _medicationRepo.GetAllMedicationsAsync();
            }
            // Total count for paging
            int totalMedications = medications.Count();

            // Get only the medications for the current page
            medications = medications
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Pass paging info to ViewBag
            ViewBag.TotalMedications = totalMedications;
            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.SearchTerm = searchTerm;

            return View(medications);
        }
        [HttpGet]
        public async Task<IActionResult> EditMedication(int id)
        {
            var medication = await _medicationRepo.GetMedicationByIdAsync(id);
            if (medication == null) return NotFound();

            // Load dropdowns
            await PopulateDropdownsAsync();

            // Load ingredients for this medication
            var ingredients = await _medicationRepo.GetIngredientsByMedicationIdAsync(id);
            medication.Ingredients = ingredients
                .Select(i => new MedicationIngredientVM
                {
                    MedicationIngredientID = i.MedicationIngredientID,
                    ActiveIngredientID = i.ActiveIngredientID,
                    Strength = i.Strength
                }).ToList();

            return View(medication); // Edit.cshtml
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMedication(MedicationViewModel model)
        {
            model.Ingredients ??= new List<MedicationIngredientVM>();

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(model);
            }

            var duplicateIngredients = model.Ingredients
                                            .Where(i => i.ActiveIngredientID != 0)
                                            .GroupBy(i => i.ActiveIngredientID)
                                            .Where(g => g.Count() > 1)
                                            .Select(g => g.Key)
                                            .ToList();

            if (duplicateIngredients.Any())
            {
                TempData["ErrorMessage"] = "You cannot add the same ingredient more than once.";
                await PopulateDropdownsAsync();
                return View(model);
            }

           

            // ✅ Update medication and ingredients in one transaction
            await _medicationRepo.UpdateMedicationIngredientsAsync(model.MedicationID, model.Ingredients);
            await _medicationRepo.UpdateMedicationAsync(model);

            TempData["msg"] = "Medication and ingredients updated successfully!";
            await PopulateDropdownsAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteMedication(int id)
        {
            var medication = await _medicationRepo.GetMedicationByIdAsync(id);
            if (medication == null) return NotFound();

            // Get only ingredients for this medication
            var ingredients = await _medicationRepo.GetIngredientsByMedicationIdAsync(id);

            // Map ingredient names
            foreach (var ingredient in ingredients)
            {
                var activeIngredient = await _activeIngredientRepo.GetByIdAsync(ingredient.ActiveIngredientID);
                ingredient.ActiveIngredientName = activeIngredient?.Name;
            }

            medication.Ingredients = ingredients;

            return View(medication);
        }




        // POST: executes the soft delete
        [HttpPost, ActionName("DeleteMedication")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMedicationConfirmed(int id)
        {
            await _medicationRepo.SoftDeleteMedicationAsync(id);
            TempData["msg"] = "Medication deleted successfully";
            return RedirectToAction("Medication");
        }

        public async Task<IActionResult> InActiveMedications(string searchTerm, int page = 1)
        {
            int pageSize = 5;
            IEnumerable<MedicationDisplayVM> medications;

            // Trim search term to avoid whitespace issues
            searchTerm = string.IsNullOrWhiteSpace(searchTerm) ? null : searchTerm.Trim();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                medications = await _medicationRepo.SearchInactiveMedicationsAsync(searchTerm);
            }        
            else
            {
                medications = await _medicationRepo.GetInactiveMedicationsAsync();
            }

            // Total count for paging
            int totalMedications = medications.Count();

            int totalPages = (int)Math.Ceiling((double)totalMedications / pageSize);
            // Get only the medications for the current page
            medications = medications
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Pass paging info to ViewBag
            ViewBag.TotalMedications = totalMedications;
            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchTerm = searchTerm;

            return View(medications);
        }

        // POST: /Medication/RestoreMedication
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreMedication(int medicationID)
        {
            if (medicationID <= 0)
            {
                TempData["msg"] = "Invalid medication selected.";
                return RedirectToAction("InActiveMedications");
            }

            try
            {
                bool success = await _medicationRepo.RestoreMedicationAsync(medicationID);
                TempData["msg"] = success ? "Medication restored successfully." : "Failed to restore medication.";
            }
            catch (Exception ex)
            {
                TempData["msg"] = $"Error: {ex.Message}";
            }

            return RedirectToAction("InActiveMedications");
        }




    }
}
