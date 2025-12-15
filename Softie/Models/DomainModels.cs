using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Softie.Models
{
    // Requirement 2: Time-Ordered Sensor Data Model
    public class SensorSession
    {
        [Key]
        public string Id { get; set; } = string.Empty; // Usually the FileName or a GUID

        [Required]
        public string PatientId { get; set; } = string.Empty;
        
        [ForeignKey("PatientId")]
        public Patient? Patient { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string FileName { get; set; } = string.Empty;
        
        // Cached metrics
        public double PeakPressure { get; set; }
        public double AveragePressure { get; set; }
        public double ContactAreaPercent { get; set; }
        
        // Requirement 4: Clinical Alert Representation
        public bool HasAlert { get; set; }
        public string AlertSeverity { get; set; } = "None"; // Info, Warning, Critical
        public bool IsReviewed { get; set; }
        
        public List<FeedbackThread> FeedbackThreads { get; set; } = new List<FeedbackThread>();
    }

    // Requirement 6: User Feedback & Clinician Threads
    public class FeedbackThread
    {
        [Key]
        public int Id { get; set; }

        public string SessionId { get; set; } = string.Empty;
        [ForeignKey("SessionId")]
        public SensorSession? Session { get; set; }

        public string Status { get; set; } = "Open"; // Open, Resolved
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<FeedbackMessage> Messages { get; set; } = new List<FeedbackMessage>();
    }

    public class FeedbackMessage
    {
        [Key]
        public int Id { get; set; }

        public int ThreadId { get; set; }
        [ForeignKey("ThreadId")]
        public FeedbackThread? Thread { get; set; }

        public string UserId { get; set; } = string.Empty; // Identity User Id
        public string UserName { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty; // "Clinician" or "Patient"

        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}