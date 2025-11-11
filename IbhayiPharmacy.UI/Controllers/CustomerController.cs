using BCrypt.Net;
using IbhayiPharmacy.Data.Models.Customer;
using IbhayiPharmacy.Data.Models.Customer.ViewModels;
using IbhayiPharmacy.Data.Models.PharmacyManager;
using IbhayiPharmacy.Data.Repository;
using IbhayiPharmacy.Models;
using IbhayiPharmacy.UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace IbhayiPharmacy.UI.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IPrescriptionRepository _prescriptionRepository;
        private readonly IUnprocessedPrescriptionRepository _unprocessedPrescriptionRepository;


        public CustomerController(ICustomerRepository customerRepository, IPrescriptionRepository prescriptionRepository, IbhayiPharmacy.Data.Repository.IOrderRepository orderRepository, IUnprocessedPrescriptionRepository unprocessedPrescriptionRepository)
        {
            _customerRepository = customerRepository;
            _prescriptionRepository = prescriptionRepository;
            _orderRepository = orderRepository;
            _unprocessedPrescriptionRepository = unprocessedPrescriptionRepository;
        }

        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Index()
        {
            var (customerID, error) = await GetCustomerID();

            if (error != null) return error;

            var dashboard = await _customerRepository.GetDashboardInformation(customerID);
            return View(dashboard);
        }

        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Profile()
        {
            var (customerID, error) = await GetCustomerID();

            if (error != null) return RedirectToAction("Index");

            TempData["Ingredients"] = await _customerRepository.GetActiveIngredients();

            var customer = await _customerRepository.GetCustomerByID(customerID);
            customer.Allergies = await _customerRepository.GetAllergyByCustomerId(customerID);
            customer.Ingredients = await _customerRepository.GetActiveIngredients();

            return View(customer);
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> EditProfile(CustomerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please check the form for errors.";
                return RedirectToAction("Profile");
            }

            try
            {
                // Get the logged-in customer's ID
                var (customerID, error) = await GetCustomerID();
                if (error != null) return error;

                // Map ViewModel to Domain Model
                var customer = new Customer
                {
                    CustomerID = customerID,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    IDNumber = model.IDNumber,
                    Email = model.Email,
                    Cellphone = model.Cellphone,
                    UserID = model.UserID
                };

                // Call repository to update
                var updated = await _customerRepository.UpdateCustomer(customer);

                if (updated != null)
                    TempData["Success"] = "Profile updated successfully.";
                else
                    TempData["Error"] = "An error occurred while updating your profile. Please try again.";

                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                // Optional: log ex.Message for debugging
                TempData["Error"] = "An unexpected error occurred. Please try again.";
                return RedirectToAction("Profile");
            }
        }


        [HttpPost("Upload")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> UploadPrescription(IFormFile uploadPrescription, bool requestToDispense)
        {
            var (customerID, error) = await GetCustomerID();
            if (error != null)
                return error;

            if (uploadPrescription == null || uploadPrescription.Length == 0)
            {
                TempData["Error"] = "Please upload a valid file.";
                return RedirectToAction("LoadPrescription");
            }

            // ----------------------
            // SAVE FILE TO wwwroot/uploads/prescriptions
            // ----------------------
            string? fileNameOnly = null;
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "prescriptions");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            fileNameOnly = $"{Guid.NewGuid()}_{Path.GetFileName(uploadPrescription.FileName)}";
            var fullPath = Path.Combine(uploadsFolder, fileNameOnly);

            using (var fileStream = new FileStream(fullPath, FileMode.Create))
            {
                await uploadPrescription.CopyToAsync(fileStream);
            }

            // ----------------------
            // CREATE PRESCRIPTION MODEL
            // ----------------------
            var prescription = new Prescription()
            {
                CustomerID = customerID,
                FilePath = fileNameOnly,          // only save the filename
                Dispense = requestToDispense,
                Status = "Pending",
                PharmacistID = null,
                DoctorID = null
            };

            var isUploaded = await _unprocessedPrescriptionRepository.AddPrescription(prescription);

            if (isUploaded)
                TempData["Success"] = "Prescription added successfully";
            else
                TempData["Error"] = "An error occurred. Try again.";

            return RedirectToAction("LoadPrescription");
        }


        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> LoadPrescription()
        {
            var (customerID, error) = await GetCustomerID();

            if (error != null) return error;

            var unprocessed = await _unprocessedPrescriptionRepository.GetAllByCustomerID(customerID);
            var prescription = await _prescriptionRepository.GetAllPrescriptionsByCustomerID(customerID);

            TempData["UploadedPrescription"] = prescription.Count();
            TempData["UnprocessedPrescription"] = unprocessed.Count();

            return View((prescription, unprocessed));
        }


        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> EditPrescription(int UnprocessedPrescriptionID, IFormFile? uploadPrescription, bool requestToDispense)
        {
            try
            {
                // 1️⃣ Get existing unprocessed prescription
                var prescription = await _unprocessedPrescriptionRepository.GetPrescriptionByID(UnprocessedPrescriptionID);
                if (prescription == null)
                {
                    TempData["Error"] = "Prescription not found.";
                    return RedirectToAction("LoadPrescription");
                }

                string? fileNameOnly = null;

                // 2️⃣ Handle file upload
                if (uploadPrescription != null && uploadPrescription.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "prescriptions");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    fileNameOnly = $"{Guid.NewGuid()}_{Path.GetFileName(uploadPrescription.FileName)}";
                    var fullPath = Path.Combine(uploadsFolder, fileNameOnly);

                    using (var fileStream = new FileStream(fullPath, FileMode.Create))
                    {
                        await uploadPrescription.CopyToAsync(fileStream);
                    }

                    // Update file path in unprocessed prescription
                    prescription.FilePath = fileNameOnly;
                }

                // 3️⃣ Update dispense flag and status
                prescription.Dispense = requestToDispense;
                prescription.Status = "Pending";

                // 4️⃣ Save changes to unprocessed table
                var updatedUnprocessed = await _unprocessedPrescriptionRepository.UpdatePrescription(prescription);

                // 5️⃣ Handle prescription table if Dispense is checked
                if (requestToDispense)
                {
                    // Create a Prescription object
                    var prescriptionToSave = new Prescription
                    {
                        CustomerID = prescription.CustomerID,
                        DoctorID = null,
                        PharmacistID = null,
                        Status = "Ordered",
                        FilePath = prescription.FilePath,
                        Dispense = true,
                        Date = DateTime.Now
                    };

                    // Check if this prescription already exists in tblPrescription
                    var existingPrescription = await _unprocessedPrescriptionRepository.GetPrescriptionByUnprocessedID(UnprocessedPrescriptionID);

                    if (existingPrescription != null)
                    {
                        // Update existing prescription
                        existingPrescription.FilePath = prescription.FilePath ?? existingPrescription.FilePath;
                        existingPrescription.Status = "Ordered";
                        await _unprocessedPrescriptionRepository.UpdatePrescription(existingPrescription);
                    }
                    else
                    {
                        // Insert new prescription
                        await _unprocessedPrescriptionRepository.AddPrescription(prescriptionToSave);
                    }
                }

                TempData["Success"] = "Prescription updated successfully.";
                return RedirectToAction("LoadPrescription");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Prescription not updated. Error: {ex.Message}";
                return RedirectToAction("LoadPrescription");
            }
        }

        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> PrescriptionDetails(int prescriptionID)
        {
            var prescription = await _prescriptionRepository.GetPrescriptionByID(prescriptionID);
            prescription.PrescriptionLines = await _prescriptionRepository.GetPrescriptionLinesByPrescriptionID(prescriptionID);

            return View(prescription);
        }

        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> OrderMedication()
        {
            var customerID = await GetCustomerID();

            //Get Orders By CustomerID

            return View();
        }

        [Authorize(Roles = "Customer")]
        private async Task<(int, IActionResult)> GetCustomerID()
        {
            // ensure user is authenticated
            if (!(User?.Identity?.IsAuthenticated ?? false))
                return (0, Challenge());

            int customerID = 0;

            // Try to get numeric customer id from the NameIdentifier claim (common setup)
            var idClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(idClaim) && int.TryParse(idClaim, out var parsedId))
            {
                customerID = parsedId;
            }
            else
            {
                // Fallback: try email claim or User.Identity.Name and resolve to customer id via repository
                var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
                            ?? User.Identity?.Name;

                if (!string.IsNullOrEmpty(email))
                {
                    customerID = await _customerRepository.GetCustomerIdByEmail(email);
                }
            }

            if (customerID <= 0)
            {
                // No valid customer id -> disallow access (or you can redirect to a profile/registration page)
                return (0, Forbid());
            }

            return (customerID, null!);
        }

        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> OrderList()
        {
            var (customerId, actionResult) = await GetCustomerID();
            if (actionResult != null) return actionResult;

            var orders = await _orderRepository.GetOrdersByCustomerId(customerId);

            foreach (var order in orders)
            {
                order.OrderItems = await _orderRepository.GetOrderLineByOrderID(order.OrderID);
            }
            return View(orders);
        }

        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> OrderDetails(int orderId)
        {
            var (customerId, error) = await GetCustomerID();
            if (error != null) return error;
            var order = await _orderRepository.GetOrderById(orderId);

            order.OrderItems = await _orderRepository.GetOrderLineByOrderID(orderId);

            if (order == null || order.CustomerID != customerId)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpGet]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> AddOrder(int prescriptionID)
        {
            var prescription = await _prescriptionRepository.GetPrescriptionByID(prescriptionID);
            prescription.PrescriptionLines = await _prescriptionRepository.GetPrescriptionLinesByPrescriptionID(prescriptionID);

            var (customerId, error) = await GetCustomerID();
            if (error != null) return error;

            var order = new Order()
            {
                CustomerID = customerId,
                PharmacistID = prescription.PharmacistId,
                OrderDate = DateTime.Now
            };

            var orderID = await _orderRepository.AddOrder(order);

            if (orderID == 0)
            {
                TempData["Error"] = "We couldn't create your order. Please try again.";
                return RedirectToAction("LoadPrescription");
            }

            double totalDue = 0;

            var _orderLines = new List<OrderLine>();

            foreach (var item in prescription.PrescriptionLines)
            {
                if (item.RepeatLeft != 0)
                {
                    var _order = new OrderLine()
                    {
                        OrderID = orderID,
                        PrescriptionLineID = item.PrescriptionLineID,
                        MedicationID = item.MedicationID,
                        UnitPrice = item.MedicationPrice,
                    };
                    totalDue += _order.UnitPrice;

                    _orderLines.Add(_order);
                }
            }

            var result = await _orderRepository.AddOrderLines(_orderLines);
            TempData["Success"] = "Order added successfully";



            return RedirectToAction("OrderList");
        }

        public async Task<IActionResult> DeleteUnprocessedPrescription(int prescriptionID)
        {
            try
            {
                var result = await _unprocessedPrescriptionRepository.DeletePrescription(prescriptionID);
                if (result)
                {
                    TempData["Success"] = "Prescription deleted";
                    return RedirectToAction("LoadPrescription");
                }
                else
                {
                    TempData["Error"] = "Prescription not deleted. Try again";
                    return RedirectToAction("LoadPrescription");
                }
            }
            catch
            {
                TempData["Error"] = "Prescription not deleted. Try again";
                return RedirectToAction("LoadPrescription");
            }
        }
    }
}