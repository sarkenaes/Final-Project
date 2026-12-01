using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project
{
    public class LostItemReport:ItemReport
    {
        //Consstructor 
        public LostItemReport(int reportid, string category, string color, string description, string location, string itemName):base(reportid,category,color,description,location,itemName) { 
        }
        public override string GetDetails()
        {
            return $"Lost report #{ReportId}: {ItemName}\n" +
                $"Category:{Category}\n" +
                $"Color:{Color}\n" +
                $"Description:{Description}\n" +
                $"Last Seen:{Location}\n";
        }
    }
}
