using System;
using System.Collections.Generic;
using System.Text;

using SmartDeliveryManagementSystem.Models;

namespace SmartDeliveryManagementSystem.Services
{
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null)
            {
                Console.WriteLine("Shipment not found.");
                return;
            }

            
            shipment.PrintShipment();
            Console.WriteLine();
            Console.WriteLine($"{GetTypeName(shipment)} Printed Successfully.");
            Console.WriteLine();
        }


        public static string GetTypeName(Shipment shipment)
        {
            string name = shipment.GetType().Name;
            string result = "";

            for (int i = 0; i < name.Length; i++)
            {
                if (i > 0 && char.IsUpper(name[i]))
                    result += " ";

                result += name[i];
            }

            return result;
        }
    }
}























