using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace HOAManagement_Quizon
{
    public class Household
    {
        public string HouseNumber { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public int NumberOfResidents { get; set; }
        public string ContactNumber { get; set; } = string.Empty;   

        public void DisplayInfo()
        {
            Console.WriteLine($"House Number   : {HouseNumber}");

            Console.WriteLine($"Owner Name     : {OwnerName}");

            Console.WriteLine($"Residents      : {NumberOfResidents}");

            Console.WriteLine($"Contact Number : {ContactNumber}");

            Console.WriteLine("---------------------------");
        }
    }

    internal class Program
    {
        static List<Household> households = new List<Household>();
        const int MAX_RESIDENTS = 50;
        const int MAX_NAME_LENGTH = 100;
        const int MAX_HOUSE_NUMBER_LENGTH = 20;

        static void Main(string[] args)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("\nHomeowners Association Management System");
                    Console.WriteLine("1. Add New Household");
                    Console.WriteLine("2. View All Households");
                    Console.WriteLine("3. Search Household by House Number");
                    Console.WriteLine("4. Display Total Number of Households");
                    Console.WriteLine("5. Display Total Number of Residents");
                    Console.WriteLine("6. Exit");
                    Console.Write("Enter your choice: ");

                    string choice = Console.ReadLine()?.Trim() ?? "";

                    switch (choice)
                    {
                        case "1": AddHousehold(); break;
                        case "2": ViewAllHouseholds(); break;
                        case "3": SearchHousehold(); break;
                        case "4": Console.WriteLine($"Total households: {households.Count}"); break;
                        case "5": Console.WriteLine($"Total residents: {households.Sum(h => h.NumberOfResidents)}"); break;
                        case "6": Console.WriteLine("Goodbye!"); return;
                        default: Console.WriteLine("Invalid choice. Please enter 1-6."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
                    Console.WriteLine("Please try again.");
                }
            }
        }

        static void AddHousehold()
        {
            var h = new Household();

            // Validate House Number
            Console.Write("Enter House Number: ");
            string houseNumber = ReadNonEmptyString("House Number", MAX_HOUSE_NUMBER_LENGTH);
            if (households.Any(x => x.HouseNumber.Equals(houseNumber, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Error: House number already exists!");
                return;
            }
            h.HouseNumber = houseNumber;

            // Validate Owner Name
            Console.Write("Enter Owner Name: ");
            h.OwnerName = ReadValidName("Owner Name", MAX_NAME_LENGTH);

            // Validate Number of Residents
            Console.Write($"Enter Number of Residents (0-{MAX_RESIDENTS}): ");
            h.NumberOfResidents = ReadValidInteger(0, MAX_RESIDENTS);

            // Validate Contact Number
            Console.Write("Enter Contact Number: ");
            h.ContactNumber = ReadValidPhoneNumber();

            households.Add(h);
            Console.WriteLine("Household added successfully!");
        }

        static string ReadNonEmptyString(string fieldName, int maxLength)
        {
            while (true)
            {
                string input = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.Write($"{fieldName} cannot be empty. Try again: ");
                    continue;
                }

                if (input.Length > maxLength)
                {
                    Console.Write($"{fieldName} is too long (max {maxLength} characters). Try again: ");
                    continue;
                }

                return input;
            }
        }

        static string ReadValidName(string fieldName, int maxLength)
        {
            while (true)
            {
                string input = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.Write($"{fieldName} cannot be empty. Try again: ");
                    continue;
                }

                if (input.Length > maxLength)
                {
                    Console.Write($"{fieldName} is too long (max {maxLength} characters). Try again: ");
                    continue;
                }

                if (!Regex.IsMatch(input, @"^[a-zA-Z\s.\-']+$"))
                {
                    Console.Write($"{fieldName} can only contain letters, spaces, and basic punctuation. Try again: ");
                    continue;
                }

                return input;
            }
        }

        static int ReadValidInteger(int min, int max)
        {
            while (true)
            {
                string input = Console.ReadLine()?.Trim() ?? "";

                if (!int.TryParse(input, out int value))
                {
                    Console.Write($"Invalid input. Enter a number between {min} and {max}: ");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.Write($"Number must be between {min} and {max}. Try again: ");
                    continue;
                }

                return value;
            }
        }

        static string ReadValidPhoneNumber()
        {
            while (true)
            {
                string input = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.Write("Contact number cannot be empty. Try again: ");
                    continue;
                }

                string cleanedNumber = Regex.Replace(input, @"[\s\-\(\)]+", "");

                   if (!Regex.IsMatch(cleanedNumber, @"^\+?\d{11}$"))
                {
                    Console.Write("Invalid phone number. Enter 11 digits (+ allowed at start): ");
                    continue;
                }

                return input;
            }
        }

        static void ViewAllHouseholds()
        {
            if (households.Count == 0)
            {
                Console.WriteLine("No households registered yet.");
                return;
            }
            Console.WriteLine("\nList of Households:");
            households.ForEach(h => h.DisplayInfo());
        }

        static void SearchHousehold()
        {
            Console.Write("Enter House Number to search: ");
            string searchNum = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(searchNum))
            {
                Console.WriteLine("Search term cannot be empty.");
                return;
            }

            var found = households.Find(h => h.HouseNumber.Equals(searchNum, StringComparison.OrdinalIgnoreCase));

            if (found != null)
            {
                Console.WriteLine("\nHousehold Found:");
                found.DisplayInfo();
            }
            else
            {
                Console.WriteLine("Household not found.");
            }
        }
    }
}