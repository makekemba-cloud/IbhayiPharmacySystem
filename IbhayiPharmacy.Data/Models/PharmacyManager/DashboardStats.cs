using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class DashboardStats
    {
        public int PendingOrders { get; set; }
        public int ActiveSuppliers { get; set; }
        public int TotalMedications { get; set; }
        public int LowStockAlerts { get; set; }
    }
}
