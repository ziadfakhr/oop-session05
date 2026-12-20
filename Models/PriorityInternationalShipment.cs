using System;
using System.Collections.Generic;
using System.Text;


namespace SmartDeliveryManagementSystem.Models
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        private string priorityLevel;

        public string PriorityLevel
        {
            get { return priorityLevel; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    priorityLevel = value;
            }
        }

        public PriorityInternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee,
            string priorityLevel)
            : base(trackingCode, description, weight, deliveryFee,
                   destination, destinationCountry, customsFee)
        {
            if (string.IsNullOrWhiteSpace(priorityLevel))
                throw new ArgumentException("Priority Level is required.");

            PriorityLevel = priorityLevel;
        }

        // Sealed override
        public sealed override string GenerateCustomsReport()
        {
            return base.GenerateCustomsReport() + $" | Priority: {PriorityLevel}";
        }
    }
}