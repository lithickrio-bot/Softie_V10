using System.Collections.Generic;

namespace Softie.Models
{
    public class HomeOverviewViewModel
    {
        public int TotalPatients { get; set; }
        public int TotalSessions { get; set; }

        public int HighRiskCount { get; set; }
        public int MediumRiskCount { get; set; }
        public int LowRiskCount { get; set; }

        public IReadOnlyList<string> TimelineLabels { get; set; } = new List<string>();
        public IReadOnlyList<double> TimelineAveragePeak { get; set; } = new List<double>();
        public IReadOnlyList<double> TimelineAverageContact { get; set; } = new List<double>();
    }
}