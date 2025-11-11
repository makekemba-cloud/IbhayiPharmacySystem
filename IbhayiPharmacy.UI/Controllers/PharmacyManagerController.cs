using IbhayiPharmacy.Data.Models;
using IbhayiPharmacy.Data.Models.Pharmacist;
using IbhayiPharmacy.Data.Models.PharmacyManager;
using IbhayiPharmacy.Data.Repository;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MimeKit;
using Rotativa.AspNetCore;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;



namespace IbhayiPharmacy.UI.Controllers
{
        public class PharmacyManagerController : Controller
        {
            private readonly IPharmacyDetailsRepository _pharmacyRepo;
            private readonly IPharmacistsRepository _pharmacistRepo;
            private readonly IStockLevelRepository _stockRepo;
            private readonly IPharmacyManagerRepository _pm;
            private readonly ISupplierRepository _sp;

        public PharmacyManagerController(IPharmacyDetailsRepository pharmacyRepo, IPharmacistsRepository pharmacistRepo, IStockLevelRepository stockRepo, IPharmacyManagerRepository pm, ISupplierRepository sp)
            {
                _pharmacyRepo = pharmacyRepo;
                _pharmacistRepo = pharmacistRepo;
                _stockRepo = stockRepo;
                _pm = pm;
                _sp = sp;
        }

        [HttpGet]
        public async Task<IActionResult> PharmacyDetails()
        {
            var pharmacy = await _pharmacyRepo.GetPharmacyByIdAsync(1002); // Example pharmacy ID = 1
            var pharmacist = await _pharmacistRepo.GetPharmacistByIdAsync(pharmacy.PharmacistID);
            if (pharmacist == null)
            {
                TempData["ErrorMessage"] = "Pharmacist not found.";
                return RedirectToAction("PharmacyDetails");
            }
            var vm = new PharmacyDetailsViewModel
            {
                Pharmacy = pharmacy,
                ResponsiblePharmacist = pharmacist
            };

            return View(vm);
        }
  
        public async Task<IActionResult> EditPharmacyDetails(int id) 
        {
            var details = await _pharmacyRepo.GetPharmacyByIdAsync(id); // single pharmacy

            var pharmacists = await _pharmacistRepo.GetPharmacists();
            var pharmacistList = pharmacists.Select(p => new
            {
                PharmacistID = p.PharmacistID,
                FullName = $"{p.Name} {p.Surname}"
            }).ToList();

            ViewBag.Pharmacists = new SelectList(pharmacistList, "PharmacistID", "FullName", details.PharmacistID);

            return View(details);
        }

        // POST: Save pharmacy details
        [HttpPost]
        public async Task<IActionResult> EditPharmacyDetails(PharmacyDetails model)
        {
            try
            {
                if (!ModelState.IsValid)
                {                   
                    return View(model);
                }
                var pharmacists = await _pharmacistRepo.GetPharmacists();
                var pharmacistList = pharmacists.Select(p => new
                {
                    PharmacistID = p.PharmacistID,
                    FullName = $"{p.Name} {p.Surname}"
                }).ToList();

                ViewBag.Pharmacists = new SelectList(pharmacistList, "PharmacistID", "FullName");

                var pharmacy = await _pharmacyRepo.UpdatePharmacyDetails(model);
                if(pharmacy)
                {
                    TempData["msg"] = "Pharmacy details updated successfully!";
                }
                else
                {
                    TempData["msg"] = "Pharmacy details could not be updated";
                }

                  
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Something went wrong";
            }
            return RedirectToAction("EditPharmacyDetails", new { id = model.PharmacyID });


        }

        [HttpPost]
        public async Task<IActionResult> StockLevel()
        {
            var model = await _stockRepo.GetAllMedicationsAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> CreateOrder()
        {
            try
            {
                var stockData = await _stockRepo.GetAllMedicationsAsync();

                ViewBag.SupplierList = await _sp.GetAllAsync();

                return View(stockData);
            }
            catch (Exception ex)
            {
                TempData["Unsuccessful"] = $"Error: {ex.Message}";
                return View(new ViewModelMedicationStock());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrder(MedicationOrder order)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Validation failed!";
                return RedirectToAction("StockLevel");
            }

            order.SelectedMedications = order.SelectedMedications?.Where(x => x.QuantityOrdered > 0).ToList();

            if (order.SelectedMedications == null || !order.SelectedMedications.Any())
            {
                TempData["Error"] = "No medications selected.";
                return RedirectToAction("StockLevel");
            }

            try
            {
                var result = await _pm.CreateOrders(order);

                // Get the supplier email for the modal
                var supplierId = order.SupplierID;
                var supplier = await _sp.GetByIdAsync(supplierId); // Assuming you have this method
                var supplierEmail = supplier?.Email ?? "No email available";

                // Store in TempData to pass to the view
                TempData["Success"] = "Order successfully created!";
                TempData["OrderNumber"] = result.FirstOrDefault()?.OrderNumber ?? "N/A";
                TempData["SupplierEmail"] = supplierEmail;

                return RedirectToAction("StockLevel");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction("StockLevel");
            }
        }

        [HttpGet]
        public async Task<IActionResult> StockLevel(string searchTerm, int? supplierFilter, int page = 1, int pageSize = 10)
        {
            var medications = await _stockRepo.GetAllMedicationsAsync();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                medications = medications.Where(m =>
                    m.MedicationName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    m.SupplierName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    m.DosageFormName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }
            if (supplierFilter.HasValue)
            {
                medications = medications.Where(m => m.SupplierID == supplierFilter.Value).ToList();
            }
            // Paging
            int totalItems = medications.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var pagedMedications = medications
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // ViewBag values for UI controls
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SupplierFilter = supplierFilter;

            var suppliers = await _sp.GetAllAsync(); // Make sure this method filters IsDeleted = 0 in repo
            ViewBag.Suppliers = suppliers;
            return View(pagedMedications);
        }
        public async Task<IActionResult> Orders(string searchTerm, int pageNumber = 1, int pageSize = 5)
        {
            var orders = await _pm.GetAllStockOrders();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                // If a search term is provided, use the search SP
                orders = await _pm.SearchStockOrdersAsync(searchTerm);
            }
            else
            {
                // Otherwise, get all orders
                orders = await _pm.GetAllStockOrders();
            }

            int totalRecords = orders.Count();
            int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var pagedOrders = orders
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Pass info to view
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;
            ViewBag.SearchTerm = searchTerm;

            return View(pagedOrders);
        }
        public async Task<IActionResult> OrderDetails(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var order = await _pm.GetStockOrderById(id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order); 
        }
        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int stockOrderId, string status)
        {
            try
            {
                await _pm.UpdateOrderStatusAsync(stockOrderId, status);
                TempData["msg"] = "Order status updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Error updating order status.";
            }

            // Redirect back to the same order details page
            return RedirectToAction("OrderDetails", new { id = stockOrderId });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult NewOrderDetailsEmail(OrderEmailViewModel model)
        {
            try
            {
                if (string.IsNullOrEmpty(model.SupplierEmail))
                {
                    TempData["Error"] = "Supplier email not provided.";
                    return RedirectToAction("StockLevel");
                }

                // Prepare the email
                var fromAddress = new MailAddress("katlegonokane375@gmail.com", "Ibhayi Pharmacy");
                var toAddress = new MailAddress(model.SupplierEmail, model.SupplierName);
                const string fromPassword = "ouva zhss maxv rboh"; // Or use secrets/secure store
                string subject = $"Group-10 New Order: {model.OrderNumber}";
                string body = $@"
            <p>Dear {model.SupplierName},</p>
            <p>Please find the details of our new order:</p>
            <p><strong>Order Number:</strong> {model.OrderNumber}</p>
            <p><strong>Medications:</strong> {model.Medication}</p>
            <p><strong>Quantities:</strong> {model.QtyOrder}</p>
            <p>Kindly confirm receipt and delivery schedule.</p>
            <p>Regards, <br/> Ibhayi Pharmacy</p>";

                var smtp = new System.Net.Mail.SmtpClient
                {
                    Host = "smtp.gmail.com", // your SMTP host
                    Port = 587, // or 465 for SSL
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Credentials = new NetworkCredential(fromAddress.Address, fromPassword),
                    Timeout = 20000
                };

                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    smtp.Send(message);
                }

                TempData["Success"] = "Order created successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to send email: {ex.Message}";
            }

            return RedirectToAction("StockLevel");
        }


        [HttpPost]
        public async Task<IActionResult> Reports(string groupBy)
        {
            var username = User.Identity.Name;

            if (string.IsNullOrEmpty(username))
            {
                TempData["Unsuccessful"] = "User not found. Please log in again.";
                return RedirectToAction("Login" ,"Home");
            }

            // Get the pharmacy manager details
            var manager = await _pm.GetStaffByUsernameAsync(username);
            string managerName = manager != null ? $"{manager.FirstName} {manager.LastName}" : "Unknown";

            var data = (await _pm.GetMedicationStockReportAsync(groupBy)).ToList();
            if (!data.Any()) return Content("No data available for this grouping.");

            using (PdfDocument doc = new PdfDocument())
            {
                PdfPage page = doc.Pages.Add();
                PdfGraphics g = page.Graphics;

                PdfFont titleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 18, PdfFontStyle.Bold);
                PdfFont headerFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
                PdfFont textFont = new PdfStandardFont(PdfFontFamily.Helvetica, 10);
                PdfBrush black = PdfBrushes.Black;

                float y = 20;
                int pageNumber = 1;
                // Helper function to draw footer with page number
                void DrawFooter()
                {
                    float footerY = page.GetClientSize().Height - 30;
                    g.DrawString($"Page {pageNumber}", textFont, PdfBrushes.Gray, new Syncfusion.Drawing.PointF(250, footerY));
                } 
                // Title
                g.DrawString("PHARMACY STOCK REPORT", titleFont, PdfBrushes.DarkBlue, new Syncfusion.Drawing.PointF(0, y));
                y += 25;

                // Display logged-in manager
                g.DrawString($"Pharmacy Manager: {managerName}", textFont, black, new Syncfusion.Drawing.PointF(0, y));
                y += 15;

                g.DrawString($"Generated on: {DateTime.Now:dd MMMM yyyy}", textFont, black, new Syncfusion.Drawing.PointF(0, y));
                y += 15;
                g.DrawString($"Grouped By: {groupBy}", textFont, black, new Syncfusion.Drawing.PointF(0, y));
                y += 20;

                string currentGroup = null;
                int groupTotal = 0, grandTotal = 0;

                foreach (var item in data)
                {
                    if (item.GroupName != currentGroup)
                    {
                        if (currentGroup != null)
                        {
                            g.DrawString($"Sub-total for {currentGroup}:     Total Qty On Hand = {groupTotal}",
                                textFont, PdfBrushes.DarkBlue, new Syncfusion.Drawing.PointF(0, y));
                            y += 20;
                        }

                        if (y > page.GetClientSize().Height - 100)
                        {
                            DrawFooter();
                            page = doc.Pages.Add();
                            g = page.Graphics;
                            y = 20;
                            pageNumber++;
                        }

                        currentGroup = item.GroupName;
                        groupTotal = 0;

                        g.DrawString("====================================================", textFont, black, new Syncfusion.Drawing.PointF(0, y));
                        y += 15;
                        g.DrawString($"{groupBy.ToUpper()}: {currentGroup}", headerFont, PdfBrushes.DarkRed, new Syncfusion.Drawing.PointF(0, y));
                        y += 15;
                        g.DrawString("----------------------------------------------------", textFont, black, new Syncfusion.Drawing.PointF(0, y));
                        y += 15;

                        g.DrawString("Medication Name", headerFont, black, new Syncfusion.Drawing.PointF(0, y));
                        g.DrawString("Re-Order Level", headerFont, black, new Syncfusion.Drawing.PointF(200, y));
                        g.DrawString("Quantity On Hand", headerFont, black, new Syncfusion.Drawing.PointF(320, y));
                        g.DrawString("Counted", headerFont, black, new Syncfusion.Drawing.PointF(450, y));
                        y += 10;
                        g.DrawString("----------------------------------------------------", textFont, black, new Syncfusion.Drawing.PointF(0, y));
                        y += 15;
                    }

                    g.DrawString(item.Medication, textFont, black, new Syncfusion.Drawing.PointF(0, y));
                    g.DrawString(item.ReOrderLevel.ToString(), textFont, black, new Syncfusion.Drawing.PointF(200, y));
                    g.DrawString(item.QuantityInHand.ToString(), textFont, black, new Syncfusion.Drawing.PointF(340, y));
                    g.DrawString("__", textFont, black, new Syncfusion.Drawing.PointF(450, y));
                    y += 15;

                    groupTotal += item.QuantityInHand;
                    grandTotal += item.QuantityInHand;
                }

                g.DrawString($"----------------------------------------------------", textFont, black, new Syncfusion.Drawing.PointF(0, y));
                y += 10;
                g.DrawString($"Sub-total for {currentGroup}:     Total Qty On Hand = {groupTotal}",
                    textFont, PdfBrushes.DarkBlue, new Syncfusion.Drawing.PointF(0, y));
                y += 20;

                g.DrawString("====================================================", textFont, black, new Syncfusion.Drawing.PointF(0, y));
                y += 10;
                g.DrawString($"GRAND TOTAL: {grandTotal}", headerFont, PdfBrushes.DarkBlue, new Syncfusion.Drawing.PointF(0, y));
                y += 10;
                g.DrawString("====================================================", textFont, black, new Syncfusion.Drawing.PointF(0, y));

                // Draw footer for the last page
                DrawFooter();

                using MemoryStream stream = new MemoryStream();
                doc.Save(stream);
                stream.Position = 0;
                return File(stream.ToArray(), "application/pdf", "PharmacyStockReport.pdf");
            }
        }

        public async Task<IActionResult> Profile()
        {
            // Get the logged-in user's ID from claims
            var userId = int.Parse(User.FindFirstValue("UserID"));
            var manager = await _pm.GetManagerByUserIdAsync(userId);

            if (manager == null)
            {
                TempData["ErrorMessage"] = "Manager profile not found.";
                return RedirectToAction("PharmacyManagerDashBoard");
            }

            return View(manager);
        }
        // PharmacyManagerController.cs
        [HttpGet]
        public async Task<IActionResult> EditManagerDetails()
        {
            var userIdClaim = User.FindFirstValue("UserID");
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized();

            var userId = int.Parse(userIdClaim);
            var manager = await _pm.GetManagerByUserIdAsync(userId);
            if (manager == null)
                return NotFound();

            return View(manager);
        }
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var userId = int.Parse(User.FindFirstValue("UserID"));
            var manager = await _pm.GetManagerByUserIdAsync(userId);
            return View(manager);  // This works because the view exists or is served correctly
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(Manager model, IFormFile? ProfileImageFile)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please correct the errors and try again.";
                return View("EditManagerDetails",model);
            }          

            try
            {
                if (ProfileImageFile != null && ProfileImageFile.Length > 0)
                {
                    var profilesFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/profiles");

                    // Create folder if it doesn't exist
                    if (!Directory.Exists(profilesFolder))
                    {
                        Directory.CreateDirectory(profilesFolder);
                    }

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ProfileImageFile.FileName);
                    var filePath = Path.Combine(profilesFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ProfileImageFile.CopyToAsync(stream);
                    }

                    model.ProfileImage = "/images/profiles/" + fileName;
                }


                await _pm.UpdateManagerProfileAsync(model); // save changes in DB
                TempData["SuccessMessage"] = "Profile updated successfully!";
                return RedirectToAction("Profile"); // redirect to profile view
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error updating profile: " + ex.Message;
                return View("EditManagerDetails",model);
            }
        }
        [HttpGet]
        public async Task<IActionResult> ChangePassword()
        {
            var model = new ChangePasswordViewModel();
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(newPassword) || newPassword != confirmPassword)
                {
                    TempData["ErrorMessage"] = "Passwords do not match or are empty.";
                    return View("ChangePassword");
                }

                int userId = int.Parse(User.FindFirst("UserID")?.Value ?? "0");
                bool isValid = await _pm.VerifyUserPasswordAsync(userId, currentPassword);
                if (!isValid)
                {
                    TempData["ErrorMessage"] = "Current password is incorrect.";
                    return View("ChangePassword");
                }

                // Send plain text password — SQL handles encryption
                await _pm.UpdateUserPasswordAsync(userId, newPassword);

                TempData["SuccessMessage"] = "Password updated successfully!";
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error updating password: " + ex.Message;
                return View("ChangePassword");
            }
        }
        public async Task<IActionResult> PharmacyManagerDashBoard()
        {
            var stats = await _pm.GetDashboardStats();
            return View(stats);
        }

        public IActionResult Reports()
            {
                return View();
            }
            public IActionResult Medication()
            {
                return View();
            }

            public IActionResult Doctors()
            {

                return View();
            }

            public IActionResult Pharmacists()
            {
                return View();
            }
            public IActionResult OrderStock()
            {
                return View();
            }
       

            public IActionResult LowStock()
            {
                return View();
            }

            public IActionResult AllMedication()
            {
                return View();
            }

            public IActionResult CurrentOrders()
            {
                return View();
            }
        }
    

}
