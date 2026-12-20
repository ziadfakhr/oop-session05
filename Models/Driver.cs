using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryManagementSystem.Models
{
    public class Driver
    {
        private string driverId;
        private string fullName;
        private string phoneNumber;

        public string DriverId
        {
            get { return driverId; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    driverId = value;
            }
        }

        public string FullName
        {
            get { return fullName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    fullName = value;
            }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    phoneNumber = value;
            }
        }

        public Driver(string driverId, string fullName, string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(driverId))
                throw new ArgumentException("Invalid Driver Id");

            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Invalid Driver Name");

            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Invalid Phone Number");

            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }
}