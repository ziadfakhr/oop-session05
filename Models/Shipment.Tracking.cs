
using System;

namespace SmartDeliveryManagementSystem.Models
{
    // Tracking part of the partial class Shipment.
    public abstract partial class Shipment
    {
        private string trackingStatus = "Pending";

        // init: the status can be set once in an object initializer
        // (new StandardShipment(...) { TrackingStatus = "In Transit" })
        // and afterwards only changed through UpdateTrackingStatus().
        public string TrackingStatus
        {
            get { return trackingStatus; }
            init
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingStatus = value;
            }
        }

        // Partial method declaration: no body here, implemented in Shipment.cs.
        // If no implementation existed, the compiler would remove this declaration
        // and every call to it.
        partial void OnTrackingStatusChanged(string newStatus);

        // virtual so the A04 shipment types keep their own messages (they override it).
        public virtual string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is {TrackingStatus}.";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                return;

            trackingStatus = newStatus;

            OnTrackingStatusChanged(newStatus);
        }
    }
}
