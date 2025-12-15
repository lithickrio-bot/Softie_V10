using System.Collections.Generic;

namespace Softie.Models
{
    public class DashboardViewModel
    {
        public int TotalPatients { get; set; }
        public int TotalSessions { get; set; }
        public double AveragePeakPressure { get; set; }
        public double AverageContactArea { get; set; }
        public IReadOnlyList<SensorSessionSummary> RecentSessions { get; set; } 
            = new List<SensorSessionSummary>();
    }
}