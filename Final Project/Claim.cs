using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project
{
    public class Claim
    {
        //Propertied
        public int ClaimId { get; }
        public int FounddReportId { get; }
        public string ClaimantName { get; }
        public string IdentifyingDetails { get; }

        //Constructor
        public Claim(int claimId, int foundReportId, string claimantName, string identifyingdetails){
            ClaimId=claimId;
            FounddReportId=foundReportId;
            ClaimantName=claimantName;
            IdentifyingDetails=identifyingdetails;

    }
    }
}
