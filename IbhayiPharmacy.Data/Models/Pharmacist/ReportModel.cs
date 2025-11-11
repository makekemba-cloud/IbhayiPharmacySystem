using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.Pharmacist
{
    // Main report model for detailed data from sp_GetPharmacistReport
    public class PharmacistReportModel
    {
        public string GroupKey { get; set; }
        public string GroupName { get; set; }
        public int PrescriptionID { get; set; }
        public DateTime PrescriptionDate { get; set; }
        public string CustomerName { get; set; }
        public string CustomerIDNumber { get; set; }
        public string MedicationName { get; set; }
        public int Schedule { get; set; }
        public int Quantity { get; set; }
        public string Instruction { get; set; }
        public decimal TotalDue { get; set; }
        public string DoctorName { get; set; }
        public string PharmacistName { get; set; }
        public DateTime OrderDate { get; set; }
        public int ProcessingHours { get; set; }
    }
    public class ReportGroup<T>
    {
        public string Key { get; set; }
        public List<T> Items { get; set; }
    }
    // Report summary/KPI model from sp_GetReportSummary
    public class ReportSummaryModel
    {
        public int TotalPrescriptions { get; set; }
        public int TotalPatients { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AvgProcessingHours { get; set; }
        public int Schedule0 { get; set; }
        public int Schedule1 { get; set; }
        public int Schedule2 { get; set; }
        public int Schedule3 { get; set; }
        public int Schedule4 { get; set; }
        public int Schedule5 { get; set; }
        public int Schedule6 { get; set; }
    }

    // Report request parameters
    public class ReportRequestModel
    {
        public int PharmacistID { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string GroupBy { get; set; } = "Customer";
        public string SortBy { get; set; } = "name";
        public int? ScheduleFilter { get; set; }
        public bool IncludeInstructions { get; set; } = true;
    }

    // Grouped report result for API response
    public class GroupedReportResult
    {
        public ReportSummaryModel Summary { get; set; } = new ReportSummaryModel();
        public List<PharmacistReportModel> Details { get; set; } = new List<PharmacistReportModel>();
        public Dictionary<string, List<PharmacistReportModel>> GroupedData { get; set; } = new Dictionary<string, List<PharmacistReportModel>>();
        public Dictionary<string, decimal> GroupTotals { get; set; } = new Dictionary<string, decimal>();
        public decimal GrandTotal { get; set; }
    }

    // Daily trend data for charts
    public class DailyTrendModel
    {
        public DateTime Date { get; set; }
        public int PrescriptionCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    // Medication summary for top medications table
    public class MedicationSummaryModel
    {
        public string MedicationName { get; set; }
        public string Category { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal PercentageOfTotal { get; set; }
        public int Schedule { get; set; }
    }

    // Patient demographics data
    public class PatientDemographicsModel
    {
        public string AgeGroup { get; set; }
        public int MaleCount { get; set; }
        public int FemaleCount { get; set; }
        public int TotalCount { get; set; }
    }

    // Doctor activity report
    public class DoctorActivityModel
    {
        public string DoctorName { get; set; }
        public int PrescriptionCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public string MostPrescribedMedication { get; set; }
    }

    // Schedule classification helper
    public class ScheduleInfo
    {
        public int ScheduleNumber { get; set; }
        public string ScheduleName { get; set; }
        public string Description { get; set; }
        public string Color { get; set; }
    }

    // Report export options
    public class ExportOptionsModel
    {
        public string Format { get; set; } // PDF, Excel, CSV
        public bool IncludeCharts { get; set; }
        public bool IncludeSummary { get; set; }
        public bool IncludeDetails { get; set; }
        public string PaperSize { get; set; } // A4, Letter, etc.
        public string Orientation { get; set; } // Portrait, Landscape
    }

    // Report generation result
    public class ReportGenerationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string FilePath { get; set; }
        public byte[] FileContent { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }

    // Static helper class for schedule information
    public static class ScheduleHelper
    {
        public static List<ScheduleInfo> GetScheduleInfo()
        {
            return new List<ScheduleInfo>
            {
                new ScheduleInfo { ScheduleNumber = 0, ScheduleName = "Schedule 0", Description = "OTC - General sale", Color = "#28a745" },
                new ScheduleInfo { ScheduleNumber = 1, ScheduleName = "Schedule 1", Description = "OTC - Pharmacy sale", Color = "#17a2b8" },
                new ScheduleInfo { ScheduleNumber = 2, ScheduleName = "Schedule 2", Description = "Pharmacy medicine", Color = "#ffc107" },
                new ScheduleInfo { ScheduleNumber = 3, ScheduleName = "Schedule 3", Description = "Prescription only", Color = "#fd7e14" },
                new ScheduleInfo { ScheduleNumber = 4, ScheduleName = "Schedule 4", Description = "Prescription only - restricted", Color = "#dc3545" },
                new ScheduleInfo { ScheduleNumber = 5, ScheduleName = "Schedule 5", Description = "Dependent on regulations", Color = "#6f42c1" },
                new ScheduleInfo { ScheduleNumber = 6, ScheduleName = "Schedule 6", Description = "Highly regulated", Color = "#e83e8c" }
            };
        }

        public static string GetScheduleColor(int schedule)
        {
            return schedule switch
            {
                0 => "#28a745", // Green
                1 => "#17a2b8", // Blue
                2 => "#ffc107", // Yellow
                3 => "#fd7e14", // Orange
                4 => "#dc3545", // Red
                5 => "#6f42c1", // Purple
                6 => "#e83e8c", // Pink
                _ => "#6c757d"  // Gray for unknown
            };
        }

        public static string GetScheduleDescription(int schedule)
        {
            return schedule switch
            {
                0 => "OTC - General sale",
                1 => "OTC - Pharmacy sale",
                2 => "Pharmacy medicine",
                3 => "Prescription only",
                4 => "Prescription only - restricted",
                5 => "Dependent on regulations",
                6 => "Highly regulated",
                _ => "Unknown schedule"
            };
        }
    }
}