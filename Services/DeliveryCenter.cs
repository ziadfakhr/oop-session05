using System;
using System.Collections.Generic;
using System.Text;


using SmartDeliveryManagementSystem.Models;

namespace SmartDeliveryManagementSystem.Services
{
    public class DeliveryCenter
    {
        private Shipment[] shipments;

        public string CenterName { get; set; }

        // Aggregation: the driver lives on his own, the center just points at him.
        public Driver? Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
        }


        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return null;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }


        public Shipment? this[string trackingCode]
        {
            get
            {
                foreach (Shipment shipment in shipments)
                {
                    if (shipment != null &&
                        shipment.TrackingCode == trackingCode)
                    {
                        return shipment;
                    }
                }

                return null;
            }
        }

        // Add Shipment
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }


        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < shipments.Length - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[shipments.Length - 1] = null;

                    return true;
                }
            }

            return false;
        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("Tracking Status");
            Console.WriteLine();

            foreach (Shipment shipment in shipments)
            {
                if (shipment is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }


        // Print
        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(CenterName);
            Console.WriteLine("==========================================");
            Console.WriteLine();

            if (Driver != null)
            {
                Console.WriteLine($"Driver : {Driver.FullName}");
                Console.WriteLine();
            }

            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    Console.WriteLine("------------------------------------------");
                    Console.WriteLine();

                    // One call, a different method per object at runtime.
                    shipment.PrintShipment();

                    Console.WriteLine();
                }
            }
        }
    }
}