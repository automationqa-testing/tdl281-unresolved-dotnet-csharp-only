using System;

namespace OrderKit.ComplianceFixtures
{
    /// <summary>FIXTURE: log statements that print PII (FERPA/COPPA scanners). Fake data only.</summary>
    public static class PiiLogging
    {
        public static void LogEnrollment(string studentId, string name, string email,
                                         string phone, string dateOfBirth, string ssn)
        {
            Console.WriteLine($"Student {email} born {dateOfBirth}");
            Console.WriteLine("Enrolled " + name + " phone " + phone);
            Console.Error.WriteLine("SSN on file: " + ssn);
            Console.WriteLine($"Record {studentId}: {name}, {email}, {ssn}");
        }
    }
}
