using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LibraryLateFeeSimulator
{
    class LibraryItem
    {
        public string Type { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime ReturnDate { get; set; }

        private const int AmnestyDays = 2; // No fee for first 2 late days

        // Per-day fee by type
        private static readonly Dictionary<string, double> PerDayFee = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            { "BOOK", 5.0 },
            { "DVD", 10.0 },
            { "MAG", 3.0 }
        };

        public LibraryItem(string type, DateTime dueDate, DateTime returnDate)
        {
            Type = type;
            DueDate = dueDate;
            ReturnDate = returnDate;
        }

        // Calculate number of late days (excluding amnesty days)
        public int LateDays()
        {
            int daysLate = (ReturnDate - DueDate).Days;
            if (daysLate <= AmnestyDays)
                return 0;
            return daysLate - AmnestyDays;
        }

        // Calculate fee for this item
        public double Fee()
        {
            if (!PerDayFee.ContainsKey(Type))
                return 0; // Unknown type has no fee
            return LateDays() * PerDayFee[Type];
        }
    }

    class Program
    {
        static void Main()
        {
            const double MaxTotalCap = 500.0; // Maximum total fee allowed

            List<LibraryItem> items = new List<LibraryItem>();

            Console.Write("Enter number of borrowed items: ");
            int itemCount = ReadPositiveInt();

            for (int i = 0; i < itemCount; i++)
            {
                Console.WriteLine($"\n--- Item {i + 1} ---");

                string type;
                while (true)
                {
                    Console.Write("Enter type (book/DVD/mag): ");
                    type = Console.ReadLine().Trim();
                    if (!string.IsNullOrEmpty(type))
                        break;
                    Console.WriteLine("Invalid type.");
                }

                Console.Write("Enter due date (yyyy-MM-dd): ");
                DateTime dueDate = ReadDate();

                Console.Write("Enter return date (yyyy-MM-dd): ");
                DateTime returnDate = ReadDate();

                items.Add(new LibraryItem(type, dueDate, returnDate));
            }

            // Calculate fees and apply cap
            double totalFees = items.Sum(i => i.Fee());
            if (totalFees > MaxTotalCap)
                totalFees = MaxTotalCap;

            // Find highest offender
            var highestOffender = items.OrderByDescending(i => i.Fee()).First();

            // Display results
            Console.WriteLine("\n=== Late Fee Summary ===");
            Console.WriteLine($"{"Type",-10} {"Due Date",-12} {"Return Date",-12} {"Late Days",-10} {"Fee",-10}");
            foreach (var item in items)
            {
                Console.WriteLine($"{item.Type,-10} {item.DueDate:yyyy-MM-dd,-12} {item.ReturnDate:yyyy-MM-dd,-12} {item.LateDays(),-10} {item.Fee(),-10:C2}");
            }

            Console.WriteLine($"\nTotal Fees (capped at {MaxTotalCap:C2}): {totalFees:C2}");
            Console.WriteLine($"Highest Offender: {highestOffender.Type} with {highestOffender.Fee():C2} fee");
        }

        // Reads a positive integer
        static int ReadPositiveInt()
        {
            int value;
            while (!int.TryParse(Console.ReadLine(), out value) || value <= 0)
            {
                Console.Write("Invalid input. Enter a positive integer: ");
            }
            return value;
        }

        // Reads a valid date
        static DateTime ReadDate()
        {
            DateTime date;
            while (!DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                Console.Write("Invalid date format. Use yyyy-MM-dd: ");
            }
            return date;
        }
    }
}

