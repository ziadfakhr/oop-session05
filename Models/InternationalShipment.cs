
using System;

namespace SmartDeliveryManagementSystem.Models
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (string.IsNullOrWhiteSpace(destinationCountry))
                throw new ArgumentException("Destination Country is required.");

            if (customsFee < 0)
                throw new ArgumentException("Customs Fee cannot be negative.");

            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();

            PrintBaseFields(21);
            PrintField("Destination Country", DestinationCountry, 21);
            PrintField("Customs Fee", $"{CustomsFee:F2} EGP", 21);
            PrintField("Estimated Cost", $"{EstimatedCost:F2} EGP", 21);
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public virtual string GenerateCustomsReport()
        {
            return $"Customs Report | {TrackingCode} -> {DestinationCountry} | Customs Fee: {CustomsFee} EGP";
        }
    }
}
