using System;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Softie.Models;
using Softie.Services;

namespace Softie.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly ISensorDataService _sensorService;

        public HomeController(ISensorDataService sensorService)
        {
            _sensorService = sensorService;
        }

        public IActionResult Index()
        {
            var sessions = _sensorService.GetAllSessions();
            var patients = _sensorService.GetPatients();

            var totalSessions = sessions.Count;
            var totalPatients = patients.Count;

            int highRisk = 0, mediumRisk = 0, lowRisk = 0;

            if (totalSessions > 0)
            {
                highRisk = sessions.Count(s => s.PeakPressure >= 100);
                mediumRisk = sessions.Count(s => s.PeakPressure >= 70 && s.PeakPressure < 100);
                lowRisk = totalSessions - highRisk - mediumRisk;
            }

            var grouped = sessions
                .GroupBy(s => s.Date.Date)
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    Label = g.Key.ToString("dd MMM"),
                    AvgPeak = g.Average(x => x.PeakPressure),
                    AvgContact = g.Average(x => x.ContactAreaPercent)
                })
                .ToList();

            var model = new HomeOverviewViewModel
            {
                TotalPatients = totalPatients,
                TotalSessions = totalSessions,
                HighRiskCount = highRisk,
                MediumRiskCount = mediumRisk,
                LowRiskCount = lowRisk,
                TimelineLabels = grouped.Select(g => g.Label).ToList(),
                TimelineAveragePeak = grouped.Select(g => g.AvgPeak).ToList(),
                TimelineAverageContact = grouped.Select(g => g.AvgContact).ToList()
            };

            return View(model);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}