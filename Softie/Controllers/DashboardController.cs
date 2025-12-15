using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Softie.Models;
using Softie.Services;

namespace Softie.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ISensorDataService _sensorService;

        public DashboardController(ISensorDataService sensorService)
        {
            _sensorService = sensorService;
        }

        public IActionResult Index()
        {
            var allSessions = _sensorService.GetAllSessions();
            var totalPatients = _sensorService.GetPatients().Count;
            var totalSessions = allSessions.Count;

            double avgPeak = 0;
            double avgContact = 0;

            if (totalSessions > 0)
            {
                avgPeak = allSessions.Average(s => s.PeakPressure);
                avgContact = allSessions.Average(s => s.ContactAreaPercent);
            }

            var model = new DashboardViewModel
            {
                TotalPatients = totalPatients,
                TotalSessions = totalSessions,
                AveragePeakPressure = System.Math.Round(avgPeak, 1),
                AverageContactArea = System.Math.Round(avgContact, 1),
                RecentSessions = allSessions.Take(10).ToList()
            };

            return View(model);
        }
    }
}
