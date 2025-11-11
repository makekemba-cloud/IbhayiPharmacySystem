using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace IbhayiPharmacy.Data.Models.Customer.ViewModels
{
    public class CustomerViewModel
    {
        public int CustomerID { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [RegularExpression(@"^[A-Za-z' -]+$", ErrorMessage = "First name can only contain letters")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [RegularExpression(@"^[A-Za-z' -]+$", ErrorMessage = "Last name can only contain letters")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "ID number is required")]
        [RegularExpression(@"^(?<dob>\d{2}(0[1-9]|1[0-2])(0[1-9]|[12]\d|3[01]))\d{7}$",
            ErrorMessage = "Invalid SA ID Number. It must contain YYMMDD + 7 digits.")]
        public string IDNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Cellphone number is required")]
        [RegularExpression(@"^0\d{9}$",
            ErrorMessage = "Cellphone number must be 10 digits and must start with 0.")]
        public string Cellphone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        //[EmailDomainValidation(AllowedDomains = new[] { "gmail.com", "mandela.ac.za" },
                 // ErrorMessage = "Email must be Gmail or a valid work email ending in @mandela.ac.za")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }

        public int UserID { get; set; }

        // Navigation
        public IEnumerable<ActiveIngredient> Ingredients { get; set; } = new List<ActiveIngredient>();
        public IEnumerable<CustomerAllergyViewModel> Allergies { get; set; } = new List<CustomerAllergyViewModel>();

        // For selected allergies from the form
        public List<int> SelectedIngredientIDs { get; set; } = new List<int>();
        public IEnumerable<int> ActiveIngredientsID { get; set; } = new List<int>();
    }
}
