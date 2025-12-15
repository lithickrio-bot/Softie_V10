using System.ComponentModel.DataAnnotations;

namespace Softie.Models
{
    public class Patient
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string DisplayName { get; set; } = string.Empty;
        public string? HospitalNumber { get; set; }
        public string? Ward { get; set; }
        public string? BedNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime? AdmissionDateTime { get; set; }
        public DateTime? NextReviewDateTime { get; set; }
        public string? Notes { get; set; }
    }
}