using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.Pharmacist
{
    public class DashboardStatsModel
    {
        public int TodaysPrescriptions { get; set; }
        public int TodaysWalkIn { get; set; }
        public int OrderedPrescriptions { get; set; }
        public int ReadyPrescriptions { get; set; }
    }

    public class DashboardStatsRequest
    {
        public int PharmacistId { get; set; }
        public DateTime? Today { get; set; }
    }
    public class ActivePrescriptionModel
    {
        public int PrescriptionID { get; set; }
        public string PrescriptionNumber { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public DateTime PrescriptionDate { get; set; }
        public string Medication { get; set; }
        public int RepeatsLeft { get; set; }
        public string Status { get; set; }

        // Formatted properties for display
        public string FormattedDate => PrescriptionDate.ToString("yyyy-MM-dd");
        public string FormattedDateTime => PrescriptionDate.ToString("yyyy-MM-dd HH:mm");
    }

    public class ActivePrescriptionsRequest
    {
        public int? PharmacistId { get; set; }
    }
}
