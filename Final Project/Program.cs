using System;

namespace Final_Project
{
    internal class Program
    {
        static void Main()
        {
            LostAndFoundManager manager = new LostAndFoundManager();
            int nextReportId = 1;

            while (true)
            {
                Console.WriteLine("\nCampus Lost and Found — By Saron");
                Console.WriteLine("1. Report a lost item\n2. Report a found item");
                Console.WriteLine("3. View reports\n4. Submit a claim\n5. Exit");
                Console.Write("Choose an option: ");
                string? choice = Console.ReadLine()?.Trim();

                if (choice == "5" || choice == null)
                    return;

                if (choice == "1" || choice == "2")
                {
                    bool isLost = choice == "1";
                    string name = Ask("Item name: ");

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Item name can't be blank.");
                        continue;
                    }

                    string category = Ask("Category: ");
                    string color = Ask("Color: ");
                    string description = Ask("Description: ");
                    string location = Ask(isLost ? "Last seen at: " : "Pickup location: ");

                    ItemReport report = isLost
                        ? new LostItemReport(nextReportId, itemName: name,
                            category: category, color: color, description: description,
                            location: location)
                        : new FoundItemReport(nextReportId, itemName: name,
                            category: category, color: color, description: description,
                            location: location);

                    manager.AddReport(report);
                    Console.WriteLine($"Report #{nextReportId} added.");
                    nextReportId++;
                }
                else if (choice == "3")
                {
                    manager.DisplayReports();
                }
                else if (choice == "4")
                {
                    if (!int.TryParse(Ask("Found report ID: "), out int reportId))
                    {
                        Console.WriteLine("Enter a valid report ID.");
                        continue;
                    }

                    string name = Ask("Your name: ");
                    string details = Ask("Identifying details: ");
                    bool claimed = manager.SubmitClaim(reportId, name, details);

                    Console.WriteLine(claimed
                        ? "Item marked as claimed. A member of staff will review your request"
                        : "Claim failed. Check the report ID, availability, and your details.");
                }
                else
                {
                    Console.WriteLine("Choose an option from 1 to 5.");
                }
            }
        }

        static string Ask(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine()?.Trim() ?? "";
        }
    }
}
