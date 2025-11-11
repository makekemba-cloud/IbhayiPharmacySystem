using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace IbhayiPharmacy.Data.Models.Customer.ViewModels
{
    public class PrescriptionViewModel
    {
        public int PrescriptionId { get; set; }
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public int DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public int PharmacistId { get; set; }
        public string? PharmacistName { get; set; }
        public DateTime UploadDate { get; set; }
        public string? FilePath { get; set; }
        public string? ViewPrescription => FilePath;

        public IFormFile? AddPrescription { get; set; }
        public string Status { get; set; }
        public bool DispenseImmediately { get; set; }
        public IEnumerable<PharmacistViewModel> Pharmacists { get; set; }
        public IEnumerable<DoctorViewModel> Doctors { get; set;}
        public IEnumerable<PrescriptionLineViewModel> PrescriptionLines { get; set; }
    }
}