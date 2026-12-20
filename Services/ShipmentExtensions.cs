using System;
using SmartDeliveryManagementSystem.Models;

namespace SmartDeliveryManagementSystem.Services
{
    // Extension methods must live in a non-generic, non-nested static class.
    // They only see the PUBLIC members of Shipment (no private access).
    public static class ShipmentExtensions
    {
        // Example: SH001 | Standard | 3 KG | In Transit
        public static string GetSummary(this Shipment shipment)
        {
            ArgumentNullException.ThrowIfNull(shipment);

            string type = DeliveryHelper.GetTypeName(shipment);   // "Standard Shipment"
            const string suffix = " Shipment";

            if (type.EndsWith(suffix))
                type = type.Substring(0, type.Length - suffix.Length);

            return $"{shipment.TrackingCode} | {type} | {shipment.Weight} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            ArgumentNullException.ThrowIfNull(shipment);

            return string.Equals(
                shipment.TrackingStatus, "Delivered",
                StringComparison.OrdinalIgnoreCase);
        }
    }
}
