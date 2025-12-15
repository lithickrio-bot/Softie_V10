using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Softie.Data;
using Softie.Models;

namespace Softie.Controllers
{
    [Authorize]
    public class FeedbackController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public FeedbackController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Requirement 6: Patients can submit comments linked to a session
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(string sessionId, string content)
        {
            if (string.IsNullOrWhiteSpace(content)) return BadRequest("Content cannot be empty");

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "User";

            // Ensure session metadata exists in SQLite
            var session = await _context.SensorSessions.FindAsync(sessionId);
            if (session == null)
            {
                // If session is not in DB (only in CSV), create a metadata record
                // In a real app, we'd fetch details from SensorDataService to populate this
                session = new SensorSession 
                { 
                    Id = sessionId, 
                    PatientId = "Unknown", // Should be passed or looked up
                    FileName = sessionId,
                    StartTime = DateTime.Now 
                };
                _context.SensorSessions.Add(session);
                await _context.SaveChangesAsync();
            }
            
            // Find or create thread
            var thread = await _context.FeedbackThreads
                .FirstOrDefaultAsync(t => t.SessionId == sessionId);

            if (thread == null)
            {
                thread = new FeedbackThread 
                { 
                    SessionId = sessionId,
                    Status = "Open",
                    CreatedAt = DateTime.Now
                };
                _context.FeedbackThreads.Add(thread);
                await _context.SaveChangesAsync();
            }

            var message = new FeedbackMessage
            {
                ThreadId = thread.Id,
                UserId = user.Id,
                UserName = user.UserName ?? "Unknown",
                UserRole = role,
                Content = content,
                Timestamp = DateTime.UtcNow
            };

            _context.FeedbackMessages.Add(message);
            await _context.SaveChangesAsync();

            // Redirect back to the session view. 
            // Note: We need the PatientId to redirect correctly. 
            // For now, we rely on the Referer header or passed data.
            var referer = Request.Headers["Referer"].ToString();
            if (string.IsNullOrEmpty(referer))
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return Redirect(referer);
        }
    }
}