
using System;

namespace SmartDeliveryManagementSystem.Models
{
    // Main part of the partial class: members, constructors, cost, printing,
    // copying and static members. Tracking lives in Shipment.Tracking.cs.
    public abstract partial class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        // Static field: ONE value shared by every Shipment object.
        private static int TotalShipmentsCreated;

        // Static constructor: no access modifier, no parameters, never called manually.
        // The CLR runs it once, automatically, before the first Shipment is created
        // or the first static member is accessed.
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; private set; }

        public abstract decimal EstimatedCost { get; }

        public Shipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid Tracking Code");

            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);

            TotalShipmentsCreated++;
        }

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid Tracking Code");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Invalid Description");

            if (weight <= 0)
                throw new ArgumentException("Weight must be greater than 0");

            if (deliveryFee <= 0)
                throw new ArgumentException("Delivery Fee must be greater than 0");

            if (destination == null)
                throw new ArgumentNullException(nameof(destination), "Destination is required");

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;

            TotalShipmentsCreated++;
        }

        // Static method: called on the type, no Shipment object needed.
        // It cannot touch instance members directly (there is no "this").
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
                Weight = newWeight + packingWeight;
        }

        protected void PrintField(
            string label, string value, int labelWidth = 14)
        {
            Console.WriteLine(label.PadRight(labelWidth) + ": " + value);
        }

        protected void PrintBaseFields(int labelWidth = 14)
        {
            PrintField("Tracking Code", TrackingCode, labelWidth);
            PrintField("Description", Description, labelWidth);
            PrintField("Weight", $"{Weight} KG", labelWidth);
            PrintField("Delivery Fee", $"{DeliveryFee} EGP", labelWidth);
            PrintField("Destination", Destination.GetFullAddress(), labelWidth);
        }

        public abstract void PrintShipment();

        // ---------------- Object copying ----------------
        // Note: MemberwiseClone() does NOT run a constructor, so copies are not
        // counted in TotalShipmentsCreated (only "created" shipments are).

        // A real, independent copy of the current shipment (a Deep Copy),
        // as opposed to "Shipment shipment2 = shipment1;" which only copies the reference.
        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        // New Shipment object, but Destination still points to the SAME DeliveryAddress.
        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        // New Shipment object AND a new DeliveryAddress object.
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();

            copy.Destination = new DeliveryAddress(
                Destination.City,
                Destination.Street,
                Destination.BuildingNumber);

            return copy;
        }

        // ---------------- Partial method implementation ----------------
        // Declared in Shipment.Tracking.cs, implemented here (same Shipment class).
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}
