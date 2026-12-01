using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project
{
    public class LostAndFoundManager
    {
        private readonly List<ItemReport> reports = new List<ItemReport>();
        private readonly List<Claim> claims = new List<Claim>();
        //mmethod
        public void AddReport(ItemReport report)
        {
            reports.Add(report);

        }
        public void DisplayReports()
        {
            if (reports.Count == 0)
            {
                Console.WriteLine("No reports");
            }
            foreach (ItemReport report in reports)
            {
                Console.WriteLine(report.GetDetails());
                Console.WriteLine();

            }
        }
        public bool SubmitClaim(int reportId, string name, string details)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(details)) { return false; }
            foreach (ItemReport report in reports)
            {
                if (report.ReportId == reportId && report is FoundItemReport foundReport && !foundReport.IsClaimed)
                {
                    Claim claim = new Claim(claims.Count + 1, reportId, name, details);
                    claims.Add(claim);
                    foundReport.MarkAsClaimed();
                    return true;
                }

            }
            return false;
        }
    }
}
