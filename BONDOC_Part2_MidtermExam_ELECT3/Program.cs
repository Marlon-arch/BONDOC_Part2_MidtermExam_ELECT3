namespace BONDOC_Part2_MidtermExam_ELECT3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Household> households = new List<Household>();
            int choice;

            do
            {
                Console.WriteLine("\nHomeowners Association Management System");
                Console.WriteLine("1. Add New Household");
                Console.WriteLine("2. View All Households");
                Console.WriteLine("3. Search Household by House Number");
                Console.WriteLine("4. Display Total Number of Households");
                Console.WriteLine("5. Display Total Number of Residents");
                Console.WriteLine("6. Exit");
                Console.Write("Enter your choice: ");

                while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 6)
                {
                    Console.WriteLine("Invalid input! Enter a number between 1 and 6.");
                    Console.Write("Enter your choice: ");
                }

                switch ((MenuOption)choice)
                {
                    case MenuOption.AddHousehold:
                        AddHousehold(households);
                        break;
                    case MenuOption.ViewAllHouseholds:
                        ViewAllHouseholds(households);
                        break;
                    case MenuOption.SearchHouseholdByNumber:
                        SearchHouseholdByNumber(households);
                        break;
                    case MenuOption.DisplayTotalHouseholds:
                        Console.WriteLine($"Total households: {households.Count}");
                        break;
                    case MenuOption.DisplayTotalResidents:
                        int totalResidents = 0;
                        foreach (var h in households)
                        {
                            totalResidents += h.NumberOfResidents;
                        }
                        Console.WriteLine($"Total residents: {totalResidents}");
                        break;
                    case MenuOption.Exit:
                        Console.WriteLine("Exiting program...");
                        break;
                }

            } while (choice != 6);
        }

        static void AddHousehold(List<Household> households)
        {
            Console.Write("Enter House Number: ");
            string houseNumber = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(houseNumber))
            {
                Console.WriteLine("House Number cannot be empty.");
                Console.Write("Enter House Number: ");
                houseNumber = Console.ReadLine();
            }

            Console.Write("Enter Owner Name: ");
            string ownerName = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(ownerName))
            {
                Console.WriteLine("Owner Name cannot be empty.");
                Console.Write("Enter Owner Name: ");
                ownerName = Console.ReadLine();
            }

            int numberOfResidents;
            Console.Write("Enter Number of Residents: ");
            while (!int.TryParse(Console.ReadLine(), out numberOfResidents) || numberOfResidents <= 0)
            {
                Console.WriteLine("Invalid input! Enter a positive number.");
                Console.Write("Enter Number of Residents: ");
            }

            string contactNumber;
            bool isValidContact;

            do
            {
                Console.Write("Enter Contact Number: ");
                contactNumber = Console.ReadLine();
                isValidContact = true;

                if (string.IsNullOrWhiteSpace(contactNumber) || contactNumber.Length != 11)
                {
                    isValidContact = false;
                }
                else
                {
                    foreach (char c in contactNumber)
                    {
                        if (!char.IsDigit(c))
                        {
                            isValidContact = false;
                            break;
                        }
                    }
                }

                if (!isValidContact)
                {
                    Console.WriteLine("Invalid input! Contact number must be exactly 11 digits and contain numbers only.");
                }

            } while (!isValidContact);

            households.Add(new Household
            {
                HouseNumber = houseNumber,
                OwnerName = ownerName,
                NumberOfResidents = numberOfResidents,
                ContactNumber = contactNumber
            });

            Console.WriteLine("Household added successfully!");
        }

        static void ViewAllHouseholds(List<Household> households)
        {
            if (households.Count == 0)
            {
                Console.WriteLine("No households registered yet.");
                return;
            }

            foreach (var h in households)
            {
                Console.WriteLine($"\nHouse Number: {h.HouseNumber}");
                Console.WriteLine($"Owner Name: {h.OwnerName}");
                Console.WriteLine($"Number of Residents: {h.NumberOfResidents}");
                Console.WriteLine($"Contact Number: {h.ContactNumber}");
            }
        }

        static void SearchHouseholdByNumber(List<Household> households)
        {
            Console.Write("Enter House Number to search: ");
            string searchNumber = Console.ReadLine();

            var household = households.Find(h => h.HouseNumber.Equals(searchNumber, StringComparison.OrdinalIgnoreCase));

            if (household != null)
            {
                Console.WriteLine($"\nHouse Number: {household.HouseNumber}");
                Console.WriteLine($"Owner Name: {household.OwnerName}");
                Console.WriteLine($"Number of Residents: {household.NumberOfResidents}");
                Console.WriteLine($"Contact Number: {household.ContactNumber}");
            }
            else
            {
                Console.WriteLine("Household not found.");
            }
        }
    }
}
