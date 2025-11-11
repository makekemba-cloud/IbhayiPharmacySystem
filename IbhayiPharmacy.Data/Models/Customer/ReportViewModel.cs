

namespace IbhayiPharmacy.Data.Models.Customer
{
    public class CustomerReportDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string IDNumber { get; set; }
        public IEnumerable<AllergySummaryDto> Allergies { get; set; }
        public IEnumerable<OrderStatusDto> OrderSummary { get; set; } 
        public IEnumerable<PrescriptionTrendDto> PrescriptionTrends { get; set; }
    }

    public class OrderStatusDto
    {
        public string Status { get; set; }
        public int Count { get; set; }
    }

    public class PrescriptionTrendDto
    {
        public string Month { get; set; }
        public int PrescriptionCount { get; set; }
    }

    public class AllergySummaryDto
    {
        public string Allergy { get; set; }
        public int Count { get; set; }
    }

}
