using IbhayiPharmacy.Data.Models.PharmacyManager;
using IbhayiPharmacy.Data.Repository;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Helpers;
using System.Numerics;

namespace IbhayiPharmacy.UI.Controllers
{
    public class DoctorController : Controller
    {
        private readonly IDoctorRepository _docRepo;

        public DoctorController(IDoctorRepository docRepo)
        {
            _docRepo = docRepo;
        }

        public async Task<IActionResult> AddDoctor()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddDoctor(Doctor doctor)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(doctor);
                }

                // 🔹 Check for duplicate by HRCN (case-insensitive)
                var existingHRCN = await _docRepo.GetByPracticeNumberAsync(doctor.PracticeNumber);
                var existingEmail = await _docRepo.GetByEmailAsync(doctor.Email);
                bool hasError = false;
                if (existingHRCN != null)
                {
                    TempData["unsuccessfulPrac"] = "Doctor with this practice number already exists!";
                    hasError = true;
                }
                if (existingEmail != null)
                {
                    TempData["unsuccessfulEmail"] = "Doctor with this Email already exists!";
                    hasError = true;
                }
          

                if(hasError)
                {
                    return View(doctor);
                }

                var addDoctorResult = await _docRepo.AddDoctorAsync(doctor);
                if (addDoctorResult)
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

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> EditDoctor(int id)
        {
            var doctor = await _docRepo.GetDoctorByIdAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }
            return View(doctor);
        }

        // POST: Save changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDoctor(Doctor model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool updated = await _docRepo.UpdateDoctorAsync(model);
            if (updated)
            {
                TempData["msg"] = "Successfully Updated!";
            }
            else
            {
                TempData["msg"] = "Failed to update!";
            }

            return RedirectToAction("EditDoctor"); // return to list page
        }

        
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await _docRepo.GetDoctorByIdAsync(id);
            if (doctor == null)
                return NotFound();

            return View("Delete", doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int doctorID)
        {
            try
            {
                bool deleted = await _docRepo.DeleteDoctorAsync(doctorID);

            }
            catch
            {
                TempData["msg"] = "An error occurred during deletion.";
            }

            return RedirectToAction("Doctors"); // back to list
        }

        [HttpGet]
        public async Task<IActionResult> Doctors(string searchTerm = null, int page = 1)
        {
            int pageSize = 5;
            IEnumerable<Doctor> doctors;
            int totalDoctors = 0;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                doctors = await _docRepo.SearchAsync(searchTerm);
            }
            else
            {
                doctors = await _docRepo.GetAllDoctors();
            }
            totalDoctors = doctors.Count();
            ViewBag.TotalDoctors = await _docRepo.CountDoctorsAsync();
            doctors = doctors.Skip((page - 1) * pageSize).Take(pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalDoctors / (double)pageSize);
            ViewBag.SearchTerm = searchTerm;

            return View(doctors);
        }
        [HttpGet]
        public async Task<IActionResult> InActiveDoctors(string? searchTerm, int page = 1)
        {
            int PageSize = 5;
            IEnumerable<Doctor> doctors;
          

            if (!string.IsNullOrEmpty(searchTerm))
            {
                doctors = await _docRepo.SearchInactiveDoctorsAsync(searchTerm);
            }
            else
            {
                doctors = await _docRepo.GetInactiveDoctorsAsync();
            }

            // Paging
            int totalDoctors = doctors.Count();
            int totalPages = (int)Math.Ceiling(totalDoctors / (double)PageSize);

            var pagedDoctors = doctors
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            // Pass paging info via ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchTerm = searchTerm;

            return View(pagedDoctors);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreDoctor(int doctorID)
        {
            if (doctorID <= 0)
            {
                TempData["msg"] = "Invalid doctor selected.";
                return RedirectToAction("InActiveDoctors");
            }

            bool restored = await _docRepo.RestoreDoctorAsync(doctorID);

            if (restored)
                TempData["msg"] = "Doctor restored successfully.";
            else
                TempData["msg"] = "Failed to restore doctor.";

            return RedirectToAction("InActiveDoctors");
        }
    }
}

