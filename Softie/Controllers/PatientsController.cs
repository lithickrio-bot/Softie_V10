using System;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Softie.Data;
using Softie.Models;
using Softie.Services;

namespace Softie.Controllers
{
    [Authorize]
    public class PatientsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ISensorDataService _sensorService;
        private readonly IWebHostEnvironment _env;

        public PatientsController(ApplicationDbContext context, ISensorDataService sensorService, IWebHostEnvironment env)
        {
            _context = context;
            _sensorService = sensorService;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var patients = await _context.Patients.ToListAsync();

            // Merge with patients from sensor data service
            var sensorSessions = _sensorService.GetAllSessions();
            var sensorPatientIds = sensorSessions.Select(s => s.PatientId).Distinct();

            foreach (var id in sensorPatientIds)
            {
                if (!patients.Any(p => p.Id == id))
                {
                    var p = _sensorService.GetPatient(id);
                    if (p != null) patients.Add(p);
                }
            }

            return View(patients);
        }

        public IActionResult Create()
        {
            var model = new CreatePatientViewModel
            {
                AdmissionDateTime = DateTime.Now
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePatientViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var patient = new Patient
            {
                Id = model.HospitalNumber,
                HospitalNumber = model.HospitalNumber,
                DisplayName = model.DisplayName,
                DateOfBirth = model.DateOfBirth,
                AdmissionDateTime = model.AdmissionDateTime ?? DateTime.Now,
                NextReviewDateTime = model.NextReviewDateTime,
                Ward = model.Ward,
                BedNumber = model.BedNumber,
                Notes = model.Notes ?? string.Empty
            };

            _context.Add(patient);
            await _context.SaveChangesAsync();

            // Handle CSV Upload
            if (model.SensorFile != null && model.SensorFile.Length > 0)
            {
                // Ensure filename follows convention: {PatientId}_{Date}.csv
                var fileName = $"{model.HospitalNumber}_{DateTime.Now:yyyyMMdd}.csv";
                var uploads = Path.Combine(_env.ContentRootPath, "Data", "GTLB-Data");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new System.IO.FileStream(filePath, System.IO.FileMode.Create))
                {
                    await model.SensorFile.CopyToAsync(stream);
                }
                _sensorService.ProcessFile(filePath);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return RedirectToAction(nameof(Index));
            }

            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == id);
            if (patient == null)
            {
                // Fallback: Check if patient exists in sensor data (e.g. demo data or just imported)
                patient = _sensorService.GetPatient(id);
            }

            if (patient == null)
            {
                return NotFound();
            }

            var sessions = _sensorService.GetSessionsForPatient(id);

            var model = new PatientSessionsViewModel
            {
                PatientId = patient.Id,
                DisplayName = patient.DisplayName,
                Sessions = sessions,
                TotalSessions = sessions.Count,
                AveragePeakPressure = sessions.Any() ? sessions.Average(s => s.PeakPressure) : 0,
                MaxPeakPressure = sessions.Any() ? sessions.Max(s => s.PeakPressure) : 0,
                AverageContactArea = sessions.Any() ? sessions.Average(s => s.ContactAreaPercent) : 0,
                AverageSessionPressure = sessions.Any() ? sessions.Average(s => s.AveragePressure) : 0,
                TotalHighPressureFrames = sessions.Sum(s => s.HighPressureFrames)
            };

            return View(model);
        }

        public async Task<IActionResult> Sessions(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return RedirectToAction(nameof(Index));
            }

            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == id);
            if (patient == null)
            {
                // Fallback: Check if patient exists in sensor data
                patient = _sensorService.GetPatient(id);
            }

            if (patient == null)
            {
                return NotFound();
            }

            var sessions = _sensorService.GetSessionsForPatient(id);

            var model = new PatientSessionsViewModel
            {
                PatientId = patient.Id,
                DisplayName = patient.DisplayName,
                Sessions = sessions,
                TotalSessions = sessions.Count,
                AveragePeakPressure = sessions.Any() ? sessions.Average(s => s.PeakPressure) : 0,
                MaxPeakPressure = sessions.Any() ? sessions.Max(s => s.PeakPressure) : 0,
                AverageContactArea = sessions.Any() ? sessions.Average(s => s.ContactAreaPercent) : 0,
                AverageSessionPressure = sessions.Any() ? sessions.Average(s => s.AveragePressure) : 0,
                TotalHighPressureFrames = sessions.Sum(s => s.HighPressureFrames)
            };

            return View(model);
        }

        public async Task<IActionResult> Session(string id, string file)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(file))
            {
                return RedirectToAction(nameof(Index));
            }

            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == id);
            if (patient == null)
            {
                // Fallback: Check if patient exists in sensor data
                patient = _sensorService.GetPatient(id);
            }

            if (patient == null)
            {
                return NotFound();
            }

            var session = _sensorService.GetSession(id, file);
            if (session == null)
            {
                return NotFound();
            }

            var model = new SessionDetailViewModel
            {
                PatientId = patient.Id,
                DisplayName = patient.DisplayName,
                Session = session
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddNote(string patientId, string note)
        {
            if (string.IsNullOrWhiteSpace(patientId) || string.IsNullOrWhiteSpace(note))
            {
                return RedirectToAction(nameof(Details), new { id = patientId });
            }

            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null)
            {
                // If patient is only in memory (from CSV), persist them to DB now
                var servicePatient = _sensorService.GetPatient(patientId);
                if (servicePatient != null)
                {
                    patient = new Patient
                    {
                        Id = servicePatient.Id,
                        DisplayName = servicePatient.DisplayName,
                        Notes = ""
                    };
                    _context.Patients.Add(patient);
                }
                else
                {
                    return NotFound();
                }
            }

            var entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm}] {note}";
            patient.Notes = string.IsNullOrEmpty(patient.Notes) ? entry : patient.Notes + "\n\n" + entry;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = patientId });
        }

        // Requirement 3: User-Selectable Time Windows (AJAX Endpoint)
        [HttpGet]
        public IActionResult GetTimelineData(string id, string window = "all")
        {
            var sessions = _sensorService.GetSessionsForPatient(id);
            
            DateTime? cutoff = window switch
            {
                "1h" => DateTime.Now.AddHours(-1),
                "6h" => DateTime.Now.AddHours(-6),
                "24h" => DateTime.Now.AddHours(-24),
                _ => null
            };

            var filtered = cutoff.HasValue 
                ? sessions.Where(s => s.Date >= cutoff.Value).ToList() 
                : sessions.ToList();

            var data = filtered.OrderBy(s => s.Date).Select(s => new {
                x = s.Date.ToString("yyyy-MM-dd HH:mm"),
                y = s.PeakPressure
            });

            return Json(data);
        }
    }
}