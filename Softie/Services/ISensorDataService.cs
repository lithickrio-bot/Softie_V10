using System.Collections.Generic;
using Softie.Models;

namespace Softie.Services
{
    public interface ISensorDataService
    {
        IReadOnlyList<Patient> GetPatients();
        Patient? GetPatient(string patientId);

        IReadOnlyList<SensorSessionSummary> GetAllSessions();
        IReadOnlyList<SensorSessionSummary> GetSessionsForPatient(string patientId);
        SensorSessionSummary? GetSession(string patientId, string fileName);

        void AddPatient(Patient patient);
        void ProcessFile(string filePath);
    }
}