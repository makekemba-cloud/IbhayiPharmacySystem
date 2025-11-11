using IbhayiPharmacy.Data.Models.Customer.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace IbhayiPharmacy.Data.Models.Pharmacist
{
    // ======================================================
    // Root ViewModel for the pharmacist's Dispense page
    // ======================================================
    public class DispensePrescriptionModel
    {
        public List<PrescriptionViewModel> PendingPrescriptions { get; set; } = new();

        public PendingPrescriptionDetailsModel PrescriptionDetails { get; set; } = new();
        public List<PrescriptionLineItemModel> PrescriptionLines { get; set; } = new();
        public List<AllergyDetailModel> Allergies { get; set; } = new();
        public List<DoctorsModel> Doctors { get; set; } = new();
        public List<MedicationDispensingModel> Medications { get; set; } = new();
        public DispenseResultModel DispenseResult { get; set; } = new();

    }

    // ======================================================
    // Pending prescription list (summary view)
    // ======================================================
    public class PendingPrescriptionModel
    {
        public int PrescriptionID { get; set; }
        public DateTime UploadedDate { get; set; }
        public string PrescriptionFile { get; set; }
        public string Status { get; set; }
        public int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string IDNumber { get; set; }
        public string Cellphone { get; set; }
        public string Email { get; set; }
        public int? DoctorID { get; set; }
        public string DoctorName { get; set; }
        public string DoctorSurname { get; set; }

        // Computed properties for frontend
        public string PatientName => $"{FirstName} {LastName}";
        public string PatientID => IDNumber;
        public int MedicationCount { get; set; } = 0;
    }
    // ======================================================
    // Medication model for dropdown
    // ======================================================
    public class MedicationDispensingModel
    {
        public int MedicationID { get; set; }
        public string Name { get; set; }
        public int Schedule { get; set; }
        public string DosageForm { get; set; }
        public decimal CurrentPrice { get; set; }
    }

    // ======================================================
    // Prescription header details for pharmacist review
    // ======================================================
    public class PendingPrescriptionDetailsModel
    {
        public int PrescriptionID { get; set; }
        public DateTime PrescriptionDate { get; set; }
        public string PrescriptionFile { get; set; }
        public string Status { get; set; }

        // Patient
        public int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string IDNumber { get; set; }
        public string Email { get; set; }
        public string Cellphone { get; set; }

        // Doctor info (if already assigned)
        public int? DoctorID { get; set; }
        public string DoctorName { get; set; }
        public string DoctorSurname { get; set; }
        public string PracticeNumber { get; set; }
        public string DoctorContact { get; set; }
        public string DoctorEmail { get; set; }

        // Allergies (comma-separated string)
        public string Allergies { get; set; }

        // Computed properties
        public string PatientName => $"{FirstName} {LastName}";
    }

    // ======================================================
    // Prescription line items (detailed view)
    // ======================================================
    public class PrescriptionLineItemModel
    {
        public int PrescriptionLineID { get; set; }
        public int MedicationID { get; set; }
        public string MedicationName { get; set; }
        public int Schedule { get; set; }
        public string DosageForm { get; set; }
        public int Quantity { get; set; }
        public string Instruction { get; set; }
        public int Repeat { get; set; }
        public int RepeatLeft { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal LineTotal => Quantity * CurrentPrice;

        public string ScheduleDisplay => $"Schedule {Schedule}";
    }

    // ======================================================
    // Repository-specific models (for stored procedure results only)
    // ======================================================
    public class PrescriptionHeaderSPModel
    {
        public int PrescriptionID { get; set; }
        public DateTime PrescriptionDate { get; set; }
        public string PrescriptionFile { get; set; }
        public string Status { get; set; }
        public int? DoctorID { get; set; }
        public string DoctorName { get; set; }
        public string DoctorSurname { get; set; }
        public string PracticeNumber { get; set; }
        public string DoctorContact { get; set; }
        public string DoctorEmail { get; set; }
        public int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string IDNumber { get; set; }
        public string Cellphone { get; set; }
        public string CustomerEmail { get; set; }
    }

    public class PrescriptionLineSPModel
    {
        public int PrescriptionLineID { get; set; }
        public int MedicationID { get; set; }
        public string MedicationName { get; set; }
        public string Instruction { get; set; }
        public int Quantity { get; set; }
        public int Repeat { get; set; }
        public int RepeatLeft { get; set; }
    }

    // ======================================================
    // Combined model for repository use
    // ======================================================
    public class PrescriptionManagementSPModel
    {
        public PendingPrescriptionDetailsModel PrescriptionDetails { get; set; } = new PendingPrescriptionDetailsModel();
        public List<PrescriptionLineItemModel> PrescriptionLines { get; set; } = new List<PrescriptionLineItemModel>();
    }

    // ======================================================
    // Patient allergy info
    // ======================================================
    public class AllergyDetailModel
    {
        public string Allergy { get; set; }
    }
    // ======================================================
    // Allergy model for stored procedure results
    // ======================================================
    public class AllergySPModel
    {
        public string ActiveIngredientName { get; set; }
    }
    // ======================================================
    // Dispense result (after successful SP call)
    // ======================================================
    public class DispenseResultModel
    {
        public int OrderID { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    // ======================================================
    // Doctor dropdown or new doctor info
    // ======================================================
    public class DoctorsModel
    {
        public int DoctorID { get; set; }
        public string FullName { get; set; }
    }

    // ======================================================
    // Request model for DispensePrescription POST
    // ======================================================
    public class DispenseRequestModel
    {
        [Required]
        public int PrescriptionID { get; set; }

        [Required]
        public int CustomerID { get; set; }

        // Existing doctor flag
        public bool IsExistingDoctor { get; set; }

        // If existing doctor is selected
        public int? DoctorID { get; set; }

        // If adding a new doctor
        public string? DoctorName { get; set; }
        public string? DoctorSurname { get; set; }
        public string? PracticeNumber { get; set; }
        public string? DoctorContact { get; set; }
        public string? DoctorEmail { get; set; }

        // Medication list (used for XML)
        public List<DispenseMedicationItemModel> Medications { get; set; } = new();

        // Totals
        //public decimal Subtotal { get; set; }
        public decimal VAT { get; set; }
        public decimal TotalDue { get; set; }
    }

    public class MedicationPriceDto
    {
        public int MedicationID { get; set; }
        public decimal CurrentPrice { get; set; }
    }
    // ======================================================
    // Shared medication item model (used for XML serialization)
    // ======================================================
    public class DispenseMedicationItemModel
    {
        public int MedicationID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        public string? Instructions { get; set; }

        public int Repeat { get; set; }
        public int RepeatLeft { get; set; }
        public decimal UnitPrice { get; set; }
    }
}