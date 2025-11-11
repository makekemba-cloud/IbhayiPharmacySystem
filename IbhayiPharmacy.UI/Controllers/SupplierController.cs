using IbhayiPharmacy.Data.Models.PharmacyManager;
using IbhayiPharmacy.Data.Repository;
using MailKit.Search;
using Microsoft.AspNetCore.Mvc;

namespace IbhayiPharmacy.UI.Controllers
{
    public class SupplierController : Controller
    {
        private readonly ISupplierRepository _supplierRepo;

        public SupplierController(ISupplierRepository supplierRepo)
        {
            _supplierRepo = supplierRepo;
        }

       
        public async Task<IActionResult> MedicationSupplierRecords(string searchTerm = null, int page = 1)
        {
            int pageSize = 5;
            IEnumerable<Supplier> suppliers;
            int totalSuppliers = 0;


            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                suppliers = await _supplierRepo.SearchAsync(searchTerm);
            }
            else
            {
                suppliers = await _supplierRepo.GetAllAsync();
            }
            totalSuppliers = suppliers.Count();
            ViewBag.TotalSuppliers = await _supplierRepo.CountSuppliersAsync();
            // Apply paging
            suppliers = suppliers.Skip((page - 1) * pageSize).Take(pageSize);

            // Pass pagination info to the view
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalSuppliers / (double)pageSize);
            ViewBag.SearchTerm = searchTerm;


            return View(suppliers);
        }
        public async Task<IActionResult> AddSupplier()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddSupplier(Supplier supplier)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(supplier);
                }
                // 🔹 Check for duplicate by name (case-insensitive)
                var existingSupplierName = await _supplierRepo.GetExistingNameAsync(supplier.Name);
                var existingSupplierEmail = await _supplierRepo.GetExistingEmailAsync(supplier.Email);
                bool hasError = false;

                if (existingSupplierName != null)
                {
                    TempData["unsuccessful"] = "This supplier name already exists!";
                    hasError = true;
                }
                // Check for duplicate by email (case-insensitive)
            
                if (existingSupplierEmail != null)
                {
                    TempData["unsuccessfulEmail"] = "This supplier email already exists!";
                    hasError = true;
                }

                if (hasError)
                {
                    return View(supplier);
                }

                var added = await _supplierRepo.AddAsync(supplier);
                if (added)
                {
                    TempData["msg"] = "Supplier added successfully";
                }
                else
                {
                    TempData["msg"] = "Failed to add supplier";
                }
                
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Something went wrong";
            }

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> EditSupplier(int id)
        {
            var supplier = await _supplierRepo.GetByIdAsync(id);
            return View(supplier);
        }

        [HttpPost]
        public async Task<IActionResult> EditSupplier(Supplier supplier)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(supplier);
                }
                var updated = await _supplierRepo.UpdateAsync(supplier);
                if (updated)
                {
                    TempData["msg"] = "Supplier updated successfully";
                }
                else
                {
                    TempData["msg"] = "Failed to update supplier";
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Something went wrong";
            }

            return RedirectToAction("EditSupplier");
        }
        public async Task<IActionResult> Delete(int id)
        {
            var supplier = await _supplierRepo.GetByIdAsync(id);
            if (supplier == null)
                return NotFound();

            return View("Delete", supplier);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int supplierID)
        {
            try
            {
                bool deleted = await _supplierRepo.DeleteAsync(supplierID);

            }
            catch
            {
                TempData["msg"] = "An error occurred during deletion.";
            }

            return RedirectToAction("MedicationSupplierRecords"); // back to list
        }
        public async Task<IActionResult> InActiveSuppliers(string? searchTerm, int page = 1)
        {
            const int pageSize = 5;

            IEnumerable<Supplier> inactiveSuppliers;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                inactiveSuppliers = await _supplierRepo.SearchInactiveSuppliersAsync(searchTerm.Trim());
            }
            else
            {
                inactiveSuppliers = await _supplierRepo.GetInactiveSuppliersAsync();
            }

            var totalCount = inactiveSuppliers.Count();
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)System.Math.Ceiling(totalCount / (double)pageSize);
            ViewBag.SearchTerm = searchTerm;

            var pagedSuppliers = inactiveSuppliers
                .Skip((page - 1) * pageSize)
                .Take(pageSize);                                          

            return View(pagedSuppliers);
        }

        // POST: RestoreSupplier
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreSupplier(int supplierID)
        {
            if (supplierID <= 0)
            {
                TempData["msg"] = "Invalid Supplier ID.";
                return RedirectToAction("InActiveSuppliers");
            }

            try
            {
                await _supplierRepo.RestoreSupplierAsync(supplierID);
                TempData["msg"] = "Supplier restored successfully!";
            }
            catch
            {
                TempData["msg"] = "Error occurred while restoring the supplier.";
            }

            return RedirectToAction("InActiveSuppliers");
        }
    }
}

