using System;

namespace Softie.Models
{
    public class SensorSessionSummary
    {
        public string PatientId { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int TotalFrames { get; set; }
        public int PeakPressure { get; set; }
        public double AveragePressure { get; set; }
        public double ContactAreaPercent { get; set; }
        public int HighPressureFrames { get; set; }
    }
}