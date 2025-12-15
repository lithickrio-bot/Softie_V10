using System.Collections.Generic;

namespace Softie.Models
{
    public class PatientSessionsViewModel
    {
        // Aggregate metrics for this patient
        public int TotalSessions { get; set; }
        public double AveragePeakPressure { get; set; }
        public double MaxPeakPressure { get; set; }
        public double AverageContactArea { get; set; }
        public double AverageSessionPressure { get; set; }
        public int TotalHighPressureFrames { get; set; }

        // Identity + session list
        public string PatientId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;

        public IReadOnlyList<SensorSessionSummary> Sessions { get; set; }
            = new List<SensorSessionSummary>();
    }
}