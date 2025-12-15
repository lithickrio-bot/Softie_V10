using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Softie.Models
{
    public class CreatePatientViewModel
    {
        [Required]
        [Display(Name = "Hospital number / ID")]
        public string HospitalNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Full name")]
        public string DisplayName { get; set; } = string.Empty;

        [Display(Name = "Date of birth")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Admission date & time")]
        [DataType(DataType.DateTime)]
        public DateTime? AdmissionDateTime { get; set; }

        [Display(Name = "Next review date & time")]
        [DataType(DataType.DateTime)]
        public DateTime? NextReviewDateTime { get; set; }

        [Display(Name = "Ward")]
        public string? Ward { get; set; }

        [Display(Name = "Bed / chair number")]
        public string? BedNumber { get; set; }

        [Display(Name = "Clinical notes")]
        [DataType(DataType.MultilineText)]
        public string? Notes { get; set; }

        [Display(Name = "Upload Sensor CSV")]
        [DataType(DataType.Upload)]
        public IFormFile? SensorFile { get; set; }
    }
}