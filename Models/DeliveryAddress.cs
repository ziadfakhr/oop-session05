using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryManagementSystem.Models
{
    // Changed from struct to class (Assignment 05):
    // a struct is a value type, so every copy would be independent automatically
    // and we could never show that a Shallow Copy shares the SAME DeliveryAddress object.
    public class DeliveryAddress
    {
        public string City { get; set; }

        public string Street { get; set; }

        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }
}
