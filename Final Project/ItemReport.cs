using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project
{
    public abstract class ItemReport
    {
        //attributes
        
        public int ReportId { get; }
        public string Category { get; set; }
        public string Color { get; set; }
        public string Description{ get; set; }
        public string Location{ get; set; }
        private string itemName = "";
        public string ItemName
        {
            get { return itemName; }
            set {
                if (string.IsNullOrWhiteSpace(value)) {
                    throw new Exception("Item can't be blank");
                }
            }
        
        }
        //Constructors
        protected ItemReport(int reportid, string category, string color, string description, string location, string itemName) {
            ReportId = reportid;
            Category = category;
            Color = color;
            Description = description;
            Location = location;
            ItemName = itemName;
        }
        //Methods 
        public abstract string GetDetails();
    }
}
