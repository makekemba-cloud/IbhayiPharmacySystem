using IbhayiPharmacy.Data.Models.PharmacyManager;
using IbhayiPharmacy.Data.Repository;
using Microsoft.AspNetCore.Mvc;

namespace IbhayiPharmacy.UI.Controllers
{
    public class ActiveIngredientController : Controller
    {
        private readonly IActiveIngredientRepository _repo;

        public ActiveIngredientController(IActiveIngredientRepository repo)
        {
            _repo = repo;
        }
        
        public async Task<IActionResult> ActiveIngredients(ActiveIngredient ingredient)
        {
            var ingredients = await _repo.GetAllAsync();
            var count = await _repo.CountAsync(); // new method in repository

            ViewBag.TotalIngredients = count;
            return View(ingredients);
        }

        public IActionResult AddActiveIngredient()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddActiveIngredient(ActiveIngredient ingredient)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(ingredient);
                }

                // Check for duplicate by Name (case-insensitive)
                var existingIngredient = await _repo.GetByNameAsync(ingredient.Name);
                if (existingIngredient != null)
                {
                    TempData["unsuccessful"] = "This active ingredient already exists!";
                    return View(ingredient);
                }

                bool addIngredientResult = await _repo.AddAsync(ingredient);
                if (addIngredientResult)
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
            return View(ingredient);
          
        }

        public async Task<IActionResult> EditActiveIngredient(int id)
        {
            var ingredient = await _repo.GetByIdAsync(id);
            return View(ingredient);
        }

        [HttpPost]
        public async Task<IActionResult> EditActiveIngredient(ActiveIngredient ingredient)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return View(ingredient);
                }
                // 🔹 Check for duplicate by Name (case-insensitive)
                var existingIngredient = await _repo.GetByNameAsync(ingredient.Name);
                if (existingIngredient != null)
                {
                    TempData["unsuccessful"] = "This active ingredient already exists!";
                    return View(ingredient);
                } 

                var updateResult = await _repo.UpdateAsync(ingredient);
                if(updateResult)
                {
                    TempData["msg"] = "Updated Successfully";
                }
                else
                {
                    TempData["msg"] = "Could not be updated";
                }
            }
            catch(Exception ex)
            {
                TempData["msg"] = "Something went wrong";
            }
            return View(ingredient);
        }
        [HttpGet]
        public async Task<IActionResult> ActiveIngredients(string searchTerm ,int page = 1)
        {
            int pageSize = 5;
            IEnumerable<ActiveIngredient> ingredients;
            int totalCount;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                // Search using repo
                ingredients = await _repo.SearchAsync(searchTerm);
                totalCount = ingredients.Count();
            }
            else
            {
                // Get all active ingredients
                ingredients = await _repo.GetAllAsync();
                totalCount = await _repo.CountAsync();
            }

            // Count total (for summary card)
            ViewBag.TotalIngredients = await _repo.CountAsync();
            // Get only the items for the current page
            ingredients = ingredients
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Pass pagination info to the view
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.SearchTerm = searchTerm;

            return View(ingredients);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var ingredient = await _repo.GetByIdAsync(id);
            if (ingredient == null)
            {
                return NotFound();
            }
            return View(ingredient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int activeIngredientID)
        {
            try
            {
                bool deleted = await _repo.DeleteAsync(activeIngredientID);
                
            }
            catch (Exception)
            {
                TempData["msg"] = "An error occurred during deletion.";
            }

            return RedirectToAction("ActiveIngredients", "ActiveIngredient");
        }
        [HttpGet]
        public async Task<IActionResult> InactiveIngredients(string searchTerm, int page = 1)
        {
            int pageSize = 5;
            IEnumerable<ActiveIngredient> inactiveIngredients;
            int totalCount;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                inactiveIngredients = await _repo.SearchInactiveIngredientsAsync(searchTerm);
                totalCount = inactiveIngredients.Count();
            }
            else
            {
                inactiveIngredients = await _repo.GetInactiveActiveIngredientsAsync();
                totalCount = await _repo.CountInactiveIngredientsAsync();
            }

            // Pagination logic
            inactiveIngredients = inactiveIngredients
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Pagination info
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.SearchTerm = searchTerm;
            ViewBag.TotalInactive = await _repo.CountInactiveIngredientsAsync();

            return View(inactiveIngredients);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int activeIngredientID)
        {
            try
            {
                bool restored = await _repo.RestoreAsync(activeIngredientID);
                if (restored)
                {
                    TempData["msg"] = "Ingredient restored successfully!";
                }
                else
                {
                    TempData["msg"] = "Could not restore the ingredient.";
                }
            }
            catch (Exception)
            {
                TempData["msg"] = "An error occurred during restoration.";
            }

            return RedirectToAction("InActiveIngredients");
        }

    }
}
