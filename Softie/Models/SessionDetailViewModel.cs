using System;

namespace Softie.Models
{
    public class SessionDetailViewModel
    {
        public string PatientId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public SensorSessionSummary Session { get; set; } = new SensorSessionSummary();
    }
}