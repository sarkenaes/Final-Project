using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Final_Project
{
    public  class FoundItemReport:ItemReport

    {
        //Attributes
        public bool IsClaimed { get; private set; } = false;
        //Constructor
        public FoundItemReport(int reportid, string category, string color, string description, string location, string itemName) : base(reportid, category, color, description, location, itemName) {
          
        }
        //Methods
        public override string GetDetails()
        {
            return $"Found report #{ReportId}: {ItemName}\n" +
             $"Category:{Category}\n" +
             $"Color:{Color}\n" +
             $"Description:{Description}\n" +
             $"Pick up at:{Location}\n"+
             $"Status:{(IsClaimed ? "Claimed" : "Availaible ")}";

        }
        public void MarkAsClaimed() {
            IsClaimed = true;
        
        }
    }
}
