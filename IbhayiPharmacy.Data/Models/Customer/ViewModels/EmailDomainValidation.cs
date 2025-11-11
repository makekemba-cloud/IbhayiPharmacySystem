using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.Customer.ViewModels
{
    public class EmailDomainValidation : ValidationAttribute
    {
        public string[] AllowedDomains { get; set; }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            var email = value.ToString();

            if (!email.Contains("@"))
                return new ValidationResult("Invalid email format.");
            var domain = email.Split('@').Last();

            if (AllowedDomains.Any(d => domain.Equals(d, StringComparison.OrdinalIgnoreCase)))
                return ValidationResult.Success;

            return new ValidationResult(ErrorMessage ?? $"Email domain {domain} is not allowed.");
        }
    }
}