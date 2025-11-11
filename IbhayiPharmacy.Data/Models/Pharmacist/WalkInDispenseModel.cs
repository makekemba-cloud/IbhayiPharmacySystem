using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace IbhayiPharmacy.Data.Models.Pharmacist
{
    // Wrapper ViewModel for Walk-In dispensing
    public class WalkInDispenseModel
    {
        public PrescriptionInfoModel PrescriptionInfo { get; set; } = new PrescriptionInfoModel();
        public CustomerInfoModel CustomerInfo { get; set; } = new CustomerInfoModel();
        public MedicationDispenseModel MedicationDispense { get; set; } = new MedicationDispenseModel();

        // Critical fields for stored procedure
        public int PharmacistID { get; set; }  // maps to @PharmacistID
        public string Status { get; set; }     // maps to @Status

        // Outputs from SP
        public int PrescriptionID { get; set; }
        public int OrderID { get; set; }
        public int? NewCustomerID { get; set; }
        public string? NewCustomerPassword { get; set; }

        // This will be generated from MedicationDispense.Medications
        public string MedicationsXML { get; set; } = string.Empty; // maps to @MedicationsXML
    }

    // Prescription info / metadata
    public class PrescriptionInfoModel
    {
        public IFormFile? PrescriptionFile { get; set; } // uploaded file
        public string? PrescriptionFilePath { get; set; } // path saved on server for SP
        [DataType(DataType.Date)]
        public DateTime? PrescriptionDate { get; set; }

        public int? DoctorID { get; set; } // existing doctor ID
        public string? DoctorName { get; set; } // new doctor info
        public string? DoctorSurname { get; set; }
        public string? PracticeNumber { get; set; }
        public string? DoctorContact { get; set; }
        public string? DoctorEmail { get; set; }

        public bool IsExistingDoctor { get; set; } = true;

        public List<DoctorModel> Doctors { get; set; } = new List<DoctorModel>();
    }

    // Customer info (with conditional validation)
    public class CustomerInfoModel : IValidatableObject
    {
        public bool IsExistingCustomer { get; set; } = true;
        public int? CustomerID { get; set; }
        public List<CustomerModel> ExistingCustomers { get; set; } = new List<CustomerModel>();

        // Fields for NEW customer only
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? IDNumber { get; set; }
        public string? Cellphone { get; set; }
        public string? Allergies { get; set; } // comma-separated

        // Options for sending credentials (if new customer)
        public bool SendPasswordEmail { get; set; } = true;
        public bool SendPasswordSMS { get; set; } = false;

        // Conditional validation for new customer
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!IsExistingCustomer)
            {
                if (string.IsNullOrWhiteSpace(FirstName))
                    yield return new ValidationResult("First name is required for new customers.", new[] { nameof(FirstName) });

                if (string.IsNullOrWhiteSpace(LastName))
                    yield return new ValidationResult("Last name is required for new customers.", new[] { nameof(LastName) });

                if (string.IsNullOrWhiteSpace(IDNumber))
                    yield return new ValidationResult("ID Number is required for new customers.", new[] { nameof(IDNumber) });

                if (string.IsNullOrWhiteSpace(Cellphone))
                    yield return new ValidationResult("Cellphone number is required for new customers.", new[] { nameof(Cellphone) });
            }
        }
    }

    // Medication info
    public class MedicationDispenseModel
    {
        public List<MedicationItemModel> Medications { get; set; } = new();
        public List<MedicationModel> AvailableMedications { get; set; } = new();

        public decimal Subtotal { get; set; }
        public decimal VAT { get; set; }
        public decimal Total { get; set; }
    }

    // Medication item for dispensing
    public class MedicationItemModel
    {
        public int MedicationID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; } = 1;

        public string? Instructions { get; set; }
        public int Repeat { get; set; } = 0;        // maps to SP Repeat
        public int RepeatLeft { get; set; } = 0;    // maps to SP RepeatLeft

        public int Repeats
        {
            get => Repeat;
            set => Repeat = value;
        }
        public decimal UnitPrice { get; set; }
        public int Schedule { get; set; }           // for OTC validation
    }

    // Medication info for available meds
    public class MedicationModel
    {
        public int MedicationID { get; set; }
        public string Name { get; set; }
        public decimal CurrentPrice { get; set; }
        public int Schedule { get; set; } // Schedule 0–6
    }

    // Doctor info
    public class DoctorModel
    {
        public int DoctorID { get; set; }
        public string FullName { get; set; }
    }

    // Customer info
    public class CustomerModel
    {
        public int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";
    }
    public class CustomerRepeatHistory
    {
        public int MedicationID { get; set; }
        public string Name { get; set; }
        public int Repeat { get; set; }
        public int RepeatLeft { get; set; }
        public int PrescriptionLineID { get; set; }
    }
    // Result returned after dispensing
    public class WalkInResult
    {
        public int CustomerID { get; set; }
        public int PrescriptionID { get; set; }
        public int OrderID { get; set; }
        public int? NewCustomerID { get; set; } // Null if existing customer
        public string? NewCustomerPassword { get; set; } // Null if existing customer
    }
}
