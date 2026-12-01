namespace Final_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LostAndFoundManager manager = new LostAndFoundManager();

            manager.AddReport(new LostItemReport(1, itemName: "Water bottle",
                category: "Accessories", color: "Blue",
                description: "Metal bottle with a sticker", location: "Campus library"));

            manager.AddReport(new FoundItemReport(2, itemName: "Umbrella",
                category: "Accessories", color: "Black",
                description: "Small folding umbrella", location: "Student Center front desk"));

            Console.WriteLine("Campus Lost and Found");
            Console.WriteLine("By Saron");
            Console.WriteLine("Sample reports\n");
            manager.DisplayReports();

        }
    }
}
