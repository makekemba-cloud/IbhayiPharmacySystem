using IbhayiPharmacy.Data.Models;
using IbhayiPharmacy.Data.Models.Customer.ViewModels;
using IbhayiPharmacy.Data.Models.PharmacyManager;
using IbhayiPharmacy.Data.Repository;
using IbhayiPharmacy.Data.Services;
using IbhayiPharmacy.UI.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net.Mail;
using System.Security.Claims;

namespace IbhayiPharmacy.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUserRepository _userRepo;
        private readonly IWalkInDispenseRepository _pharmacistRepo;
        private readonly IPharmacyManagerRepository _pm;
        private readonly IPharmacistRepository _pharmacistRep;
        private readonly ICustomerRepository _customerRepo;

        public HomeController(
            ILogger<HomeController> logger,
            IUserRepository userRepo,
            IPharmacistRepository pharmacistRep,
            IWalkInDispenseRepository pharmacistRepo,
            IPharmacyManagerRepository pm,
            ICustomerRepository customerRepository)
        {
            _logger = logger;
            _userRepo = userRepo;
            _pharmacistRep = pharmacistRep;
            _pharmacistRepo = pharmacistRepo;
            _pm = pm;
            _customerRepo = customerRepository;
        }

        public IActionResult Index() => View();

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        public IActionResult Login() => View();
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // Authenticate user
            var user = await _userRepo.Login(model.Username, model.Password);

            if (user == null || user.UserID <= 0)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt!");
                return View(model);
            }

            // Prepare base claims
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Role, user.Role),
        new Claim("UserID", user.UserID.ToString())
    };

            // Add PharmacistID claim if user is a Pharmacist
            if (user.Role == "Pharmacist")
            {
                var pharmacistId = await _pharmacistRepo.GetPharmacistIdByUserId(user.UserID);
                if (pharmacistId == null)
                {
                    ModelState.AddModelError("", "No pharmacist profile found for this user.");
                    return View(model);
                }

                claims.Add(new Claim("PharmacistID", pharmacistId.Value.ToString()));

                var profile = await _pharmacistRep.GetProfileAsync(pharmacistId.Value);
                claims.Add(new Claim("FullName", $"{profile.Name} {profile.Surname}"));
            }
            else if (user.Role == "Manager")
            {

                var manager = await _pm.GetManagerByUserIdAsync(user.UserID);
                if (manager == null)
                {
                    ModelState.AddModelError("", "No manager profile found for this user.");
                    return View(model);
                }

                claims.Add(new Claim("ManagerID", manager.ManagerID.ToString()));
                claims.Add(new Claim("FullName", $"{manager.Name} {manager.Surname}"));


            }

            // Create identity and principal
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            // Sign in
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                authProperties
            );

            // Redirect based on role
            return user.Role switch
            {
                "Manager" => RedirectToAction("PharmacyManagerDashBoard", "PharmacyManager"),
                "Pharmacist" => RedirectToAction("Index", "Pharmacist"),
                "Customer" => RedirectToAction("Index", "Customer"),
                _ => RedirectToAction("Index")
            };
        }
        [HttpGet]
        public async Task<IActionResult> Register()
        {
            var _customer = new CustomerViewModel()
            {
                Ingredients = await _customerRepo.GetActiveIngredients()
            };
            return View(_customer);
        }
        [HttpPost]
        public async Task<IActionResult> Register(CustomerViewModel customer)
        {
            try
            {
                var checkUser = await _customerRepo.GetCustomerIdByEmail(customer.Email);

                if (checkUser > 0)
                {
                    TempData["Error"] = "Email exists, Login Instead";
                    return RedirectToAction("index", "Home", "");
                }

                var user = await _customerRepo.AddCustomer(customer);

                if (user)
                {
                    TempData["Success"] = "User added successfully";
                    return RedirectToAction("Login", "Home", "");
                }
                else
                {
                    TempData["Error"] = "An error ocurred. Double check your information and try again.";
                    return RedirectToAction("index", "Home", "");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred while creating your account. {ex.Message}";
                return RedirectToAction("Index", "Home", "");
            }
        }


        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var userExists = await _pm.UserExistsAsync(model.Username);
            if (!userExists)
            {
               TempData["ExistingEmail"] = "The email address does exist";
                return View(model);
            }
            // 1️⃣ Generate OTP
            string otp = new Random().Next(100000, 999999).ToString();
            DateTime expiry = DateTime.Now.AddMinutes(10);

            // 2️⃣ Save OTP in DB
            await _userRepo.SaveOTPAsync(model.Username, otp, expiry);

            // 3️⃣ Email OTP to user
            await EmailHelper.SendEmailAsync(model.Username, "Group-10 Ibhayi Pharmacy OTP", $"Your OTP is: {otp}. It expires in 10 minutes.");

            // 4️⃣ Redirect to OTP page
            TempData["Username"] = model.Username; // store temporarily
            return RedirectToAction("VerifyOTP");
        }

        [HttpGet]
        public IActionResult VerifyOTP()
        {
            var username = TempData["Username"]?.ToString();
            return View(new VerifyOTPViewModel { Username = username });
        }

        [HttpPost]
        public async Task<IActionResult> VerifyOTP(VerifyOTPViewModel model)
        {
            var user = await _userRepo.VerifyOTPAsync(model.Username, model.OTPCode);
            if (user == null)
            {
                ViewBag.Error = "Invalid or expired OTP.";
                return View(model);
            }

            // OTP verified → Redirect to password reset page
            TempData["Username"] = model.Username;
            return RedirectToAction("ResetPassword");
        }

        [HttpGet]
        public IActionResult ResetPassword()
        {
            var username = TempData["Username"]?.ToString();
            return View(new ResetPasswordViewModel { Username = username });
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (model.NewPassword != model.ConfirmPassword)
            {
                TempData["msg"] = "Passwords do not match.";
                return View(model);
            }

            await _userRepo.UpdatePasswordAsync(model.Username, model.NewPassword);

            TempData["SuccessMessage"] = "Your password has been successfully reset.";
            return RedirectToAction("Login");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout(string returnUrl = null)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return Redirect(returnUrl ?? Url.Action("Index", "Home"));
        }
    }

}
