using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Softie.Models;

namespace Softie.Services
{
    public class SensorDataService : ISensorDataService
    {
        private readonly List<Patient> _patients = new();
        private readonly List<SensorSessionSummary> _sessions = new();
        private readonly object _lock = new();
        private readonly ILogger<SensorDataService> _logger;

        public SensorDataService(IWebHostEnvironment env, ILogger<SensorDataService> logger)
        {
            _logger = logger;
            var dataRoot = Path.Combine(env.ContentRootPath, "Data", "GTLB-Data");
            if (Directory.Exists(dataRoot))
            {
                var files = Directory.GetFiles(dataRoot, "*.csv", SearchOption.TopDirectoryOnly);
                foreach (var file in files)
                {
                    try
                    {
                        var fileName = Path.GetFileName(file);
                        // Format: {patientId}_{yyyymmdd}.csv
                        var baseName = Path.GetFileNameWithoutExtension(fileName);
                        var parts = baseName.Split('_');
                        if (parts.Length < 2)
                        {
                            continue;
                        }

                        var patientId = parts[0];
                        var datePart = parts[1];
                        DateTime date = DateTime.Today;

                        if (DateTime.TryParseExact(datePart, "yyyyMMdd", CultureInfo.InvariantCulture,
                                DateTimeStyles.None, out var parsed))
                        {
                            date = parsed;
                        }

                        var summary = BuildSummaryFromFile(file, patientId, fileName, date);
                        if (summary != null)
                        {
                            _sessions.Add(summary);

                            if (_patients.All(p => p.Id != patientId))
                            {
                                _patients.Add(new Patient
                                {
                                    Id = patientId,
                                    DisplayName = $"Patient {patientId[..4].ToUpper()}",
                                    Notes = "Auto-imported from sensor data"
                                });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Ignore files that cannot be parsed
                        _logger.LogWarning(ex, "Failed to parse sensor file: {FileName}", file);
                    }
                }
            }

            // If no CSV files are found, seed some demo data so the dashboard has content
            if (_sessions.Count == 0)
            {
                SeedDemoData();
            }
        }


        public IReadOnlyList<Patient> GetPatients()
        {
            lock (_lock)
            {
                return _patients
                    .OrderBy(p => p.DisplayName)
                    .ToList();
            }
        }

        public Patient? GetPatient(string patientId)
        {
            lock (_lock)
            {
                return _patients.FirstOrDefault(p =>
                    p.Id.Equals(patientId, StringComparison.OrdinalIgnoreCase));
            }
        }

        public IReadOnlyList<SensorSessionSummary> GetAllSessions()
        {
            lock (_lock)
            {
                return _sessions
                    .OrderByDescending(s => s.Date)
                    .ThenBy(s => s.PatientId)
                    .ToList();
            }
        }

        public IReadOnlyList<SensorSessionSummary> GetSessionsForPatient(string patientId)
        {
            lock (_lock)
            {
                return _sessions
                    .Where(s => s.PatientId.Equals(patientId, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(s => s.Date)
                    .ToList();
            }
        }

        public SensorSessionSummary? GetSession(string patientId, string fileName)
        {
            lock (_lock)
            {
                return _sessions.FirstOrDefault(s =>
                    s.PatientId.Equals(patientId, StringComparison.OrdinalIgnoreCase) &&
                    s.FileName.Equals(fileName, StringComparison.OrdinalIgnoreCase));
            }
        }

        public void AddPatient(Patient patient)
        {
            if (patient == null || string.IsNullOrWhiteSpace(patient.Id))
            {
                return;
            }

            lock (_lock)
            {
                if (_patients.Any(p => p.Id.Equals(patient.Id, StringComparison.OrdinalIgnoreCase)))
                {
                    return;
                }

                _patients.Add(patient);
            }
        }

        public void ProcessFile(string filePath)
        {
            try
            {
                var fileName = Path.GetFileName(filePath);
                // Format: {patientId}_{yyyymmdd}.csv
                var baseName = Path.GetFileNameWithoutExtension(fileName);
                var parts = baseName.Split('_');
                if (parts.Length < 2)
                {
                    return;
                }

                var patientId = parts[0];
                var datePart = parts[1];
                DateTime date = DateTime.Today;

                if (DateTime.TryParseExact(datePart, "yyyyMMdd", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out var parsed))
                {
                    date = parsed;
                }

                var summary = BuildSummaryFromFile(filePath, patientId, fileName, date);
                if (summary != null)
                {
                    lock (_lock)
                    {
                        // Remove existing session if it exists (to allow re-upload/update)
                        var existing = _sessions.FirstOrDefault(s => s.FileName.Equals(fileName, StringComparison.OrdinalIgnoreCase));
                        if (existing != null)
                        {
                            _sessions.Remove(existing);
                        }
                        _sessions.Add(summary);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to process uploaded sensor file: {FileName}", filePath);
            }
        }

        private void SeedDemoData()
        {
            var rand = new Random(42);

            for (int i = 1; i <= 5; i++)
            {
                var patientId = $"P{i:0000}";
                if (_patients.All(p => p.Id != patientId))
                {
                    _patients.Add(new Patient
                    {
                        Id = patientId,
                        DisplayName = $"Demo patient {i}",
                        Notes = "Demo patient generated when no CSV data is available."
                    });
                }

                for (int j = 1; j <= 3; j++)
                {
                    var peak = rand.Next(60, 120);
                    var avg = rand.Next(30, 70);
                    var contact = rand.Next(25, 75);
                    var highFrames = rand.Next(20, 80);

                    _sessions.Add(new SensorSessionSummary
                    {
                        PatientId = patientId,
                        FileName = $"demo_{patientId}_{DateTime.Today.AddDays(-(i + j)).ToString("yyyyMMdd")}_{j}.csv",
                        Date = DateTime.Today.AddDays(-(i + j)),
                        TotalFrames = rand.Next(300, 900),
                        PeakPressure = peak,
                        AveragePressure = avg,
                        ContactAreaPercent = contact,
                        HighPressureFrames = highFrames
                    });
                }
            }
        }

        private SensorSessionSummary? BuildSummaryFromFile(
            string path, string patientId, string fileName, DateTime date)
        {
            const int frameSize = 32;
            const int contactThreshold = 10;
            const int highPressureThreshold = 180;

            int totalFrames = 0;
            int globalPeak = 0;
            long sumNonZero = 0;
            int countNonZero = 0;
            long contactPixels = 0;
            long totalPixels = 0;
            int highPressureFrames = 0;

            int currentRowInFrame = 0;
            int currentFrameMax = 0;

            try
            {
                using var reader = new StreamReader(path);
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    var parts = line.Split(',');
                    foreach (var p in parts)
                    {
                        // Requirement 6: Input validation for uploaded CSVs
                        if (string.IsNullOrWhiteSpace(p)) continue;
                        
                        if (!int.TryParse(p, out var value))
                        {
                            _logger.LogWarning("Invalid integer found in CSV {FileName}: {Value}", fileName, p);
                            continue;
                        }

                        totalPixels++;

                        if (value > 0)
                        {
                            sumNonZero += value;
                            countNonZero++;
                        }

                        if (value >= contactThreshold)
                        {
                            contactPixels++;
                        }

                        if (value > currentFrameMax)
                        {
                            currentFrameMax = value;
                        }
                    }

                    currentRowInFrame++;

                    if (currentRowInFrame == frameSize)
                    {
                        totalFrames++;
                        if (currentFrameMax > globalPeak)
                        {
                            globalPeak = currentFrameMax;
                        }

                        if (currentFrameMax >= highPressureThreshold)
                        {
                            highPressureFrames++;
                        }

                        // reset for next frame
                        currentRowInFrame = 0;
                        currentFrameMax = 0;
                    }
                }

                if (totalFrames == 0 || totalPixels == 0)
                {
                    return null;
                }

                var avgPressure = countNonZero > 0
                    ? (double)sumNonZero / countNonZero
                    : 0;

                var contactAreaPercent = (double)contactPixels / totalPixels * 100.0;

                return new SensorSessionSummary
                {
                    PatientId = patientId,
                    FileName = fileName,
                    Date = date == DateTime.MinValue ? DateTime.Now.Date : date.Date,
                    TotalFrames = totalFrames,
                    PeakPressure = globalPeak,
                    AveragePressure = Math.Round(avgPressure, 1),
                    ContactAreaPercent = Math.Round(contactAreaPercent, 1),
                    HighPressureFrames = highPressureFrames
                };
            }
            catch
            {
                return null;
            }
        }
    }
}