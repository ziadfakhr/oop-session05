using System;

namespace SmartDeliveryManagementSystem.Services
{
    // Static class: only static members, cannot be instantiated or inherited.
    public static class DeliveryUtilities
    {
        private const int LineWidth = 42;

        public static void PrintSeparator(char symbol = '=')
        {
            Console.WriteLine(new string(symbol, LineWidth));
        }

        // Prints: separator / title / separator / empty line
        public static void PrintSystemTitle(
            string title = "Smart Delivery Management System",
            char symbol = '=')
        {
            PrintSeparator(symbol);
            Console.WriteLine(title);
            PrintSeparator(symbol);
            Console.WriteLine();
        }
    }
}
