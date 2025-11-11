using System.Collections.Generic;
using IbhayiPharmacy.Data.Models.Customer;
using IbhayiPharmacy.Data.Models.Customer.ViewModels;

namespace IbhayiPharmacy.Data.Models.Customer.ViewModels
{
    public class DashboardViewModel
    {
        public int PrescriptionCount { get; set; }
        public int PendingOrdersCount { get; set; }
        public int OrderCount { get; set; }
        public int AllergyCount { get; set; }
        public IEnumerable<OrderStatusDto> OrderSummary { get; set; }
        public IEnumerable<PrescriptionTrendDto> PrescriptionTrends { get; set; }
    }
}