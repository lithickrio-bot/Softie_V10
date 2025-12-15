using System;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Softie.Models;
using Softie.Services;

namespace Softie.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly ISensorDataService _sensorService;

        public ReportsController(ISensorDataService sensorService)
        {
            _sensorService = sensorService;
        }

        [HttpGet]
        public IActionResult DownloadCsv()
        {
            // Filter for sessions that occurred today
            var today = DateTime.Today;
            var sessions = _sensorService.GetAllSessions()
                .Where(s => s.Date.Date == today)
                .OrderBy(s => s.PatientId)
                .ToList();

            // Fallback: If no sessions found for today (common in demo/prototype with static data),
            // export all available sessions so the CSV is not empty.
            if (!sessions.Any())
            {
                sessions = _sensorService.GetAllSessions()
                    .OrderByDescending(s => s.Date)
                    .ToList();
            }

            var csv = new StringBuilder();
            csv.AppendLine("Patient ID,Date,File Name,Total Frames,Peak Pressure,Avg Pressure,Contact Area %,High Risk Frames");

            foreach (var s in sessions)
            {
                csv.AppendLine($"{s.PatientId},{s.Date:yyyy-MM-dd},{s.FileName},{s.TotalFrames},{s.PeakPressure},{s.AveragePressure},{s.ContactAreaPercent:F1},{s.HighPressureFrames}");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", $"DailyReport_{today:yyyyMMdd}.csv");
        }

        public IActionResult DailyReport()
        {
            var today = DateTime.Today;
            var sessions = _sensorService.GetAllSessions()
                .Where(s => s.Date.Date == today)
                .OrderBy(s => s.PatientId)
                .ToList();

            return View(sessions);
        }

        public IActionResult AllSessions()
        {
            var sessions = _sensorService.GetAllSessions()
                .OrderByDescending(s => s.Date)
                .ToList();

            return View(sessions);
        }

        public IActionResult SessionReport(string id, string file)
        {
            var session = _sensorService.GetSession(id, file);
            if (session == null)
            {
                return NotFound();
            }

            var patient = _sensorService.GetPatient(id);
            var model = new SessionDetailViewModel
            {
                PatientId = id,
                DisplayName = patient?.DisplayName ?? id,
                Session = session
            };

            return View(model);
        }

        public IActionResult DownloadPatientReport(string patientId)
        {
            var sessions = _sensorService.GetSessionsForPatient(patientId);
            
            var csv = new StringBuilder();
            csv.AppendLine("Date,File Name,Total Frames,Peak Pressure,Avg Pressure,Contact Area %,High Risk Frames");

            foreach (var s in sessions)
            {
                csv.AppendLine($"{s.Date:yyyy-MM-dd HH:mm},{s.FileName},{s.TotalFrames},{s.PeakPressure},{s.AveragePressure},{s.ContactAreaPercent:F1},{s.HighPressureFrames}");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", $"PatientReport_{patientId}_{DateTime.Now:yyyyMMdd}.csv");
        }

        [HttpGet]
        public IActionResult GetAllSessionsData()
        {
            var sessions = _sensorService.GetAllSessions()
                .OrderByDescending(s => s.Date)
                .Select(s => new {
                    patientId = s.PatientId,
                    date = s.Date.ToString("yyyy-MM-dd"),
                    fileName = s.FileName,
                    totalFrames = s.TotalFrames,
                    peakPressure = s.PeakPressure,
                    contactAreaPercent = s.ContactAreaPercent.ToString("0.0"),
                    highPressureFrames = s.HighPressureFrames
                })
                .ToList();

            return Json(sessions);
        }
    }
}