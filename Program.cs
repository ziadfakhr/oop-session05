
using SmartDeliveryManagementSystem.Models;
using SmartDeliveryManagementSystem.Services;

namespace SmartDeliveryManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //theoretical -------------------->


            #region Assignment 05 - Theory
            //  Q1 Object Copying 
            // Q1 a) What happens when you assign one object variable to another object variable?
            // ----> For a class (reference type) only the REFERENCE (the address) is copied.
            //       Both variables end up pointing to the same object on the heap.

            // Q1 b) Does assigning one object to another create a new object? Explain.
            // ----> No. No new object is created, only a second reference to the same object.
            //       Changing the object through one variable is visible through the other one.

            // Q1 c) What is the difference between copying an object and copying its reference?
            // ----> Copying the reference: two variables, ONE object.
            //       Copying the object: a new object in memory with its own copy of the data (two variables, TWO objects).


            //  Q2 Shallow Copy vs Deep Copy 
            // Q2 a) What is a Shallow Copy?
            // ----> A new object whose fields are copied one by one from the original (MemberwiseClone()).
            //       Value-type fields are copied by value, reference-type fields are copied as references.

            // Q2 b) What is a Deep Copy?
            // ----> A new object where every referenced object is ALSO duplicated,
            //       so the copy and the original share nothing.

            // Q2 c) What happens to reference-type members when a Shallow Copy is created?
            // ----> The copy and the original point to the SAME referenced objects (shared state).

            // Q2 d) What happens to reference-type members when a Deep Copy is created?
            // ----> The copy gets its OWN new referenced objects, independent from the original.

            // Q2 e) Give one situation where Deep Copy would be safer than Shallow Copy.
            // ----> Copying a Shipment to edit its delivery address (e.g. re-routing a draft):
            //       with a shallow copy the original shipment's address would change too.


            //  Q3 Static Members 
            // Q3 a) What is a static field, and how is it different from an instance field?
            // ----> A static field belongs to the TYPE and has one single shared copy.
            //       An instance field belongs to each object, every object has its own copy.

            // Q3 b) What is a static method? Can a static method directly access instance members?
            // ----> A method that belongs to the type and is called with the class name (Shipment.GetTotalShipmentsCreated()).
            //       No, it has no "this", so it cannot directly use instance members (only through an object reference).

            // Q3 c) What is a static constructor, and when is it executed?
            // ----> A parameterless constructor with no access modifier that initializes static data.
            //       It runs automatically once, before the first instance is created or the first static member is used.
            //       It can't be called manually.

            // Q3 d) What is a static class? Can you create an object from a static class?
            // ----> A class that contains only static members (it is sealed implicitly).
            //       No, it can't be instantiated or inherited.


            // Q4 Extension Methods 
            // Q4 a) What is an Extension Method?
            // ----> A static method that adds behavior to an existing type without modifying it or inheriting from it,
            //       and is called as if it were an instance method.

            // Q4 b) What keyword must be used in the first parameter of an extension method?
            // ----> "this" (e.g. this Shipment shipment).

            // Q4 c) Where must an extension method be declared?
            // ----> Inside a non-generic, non-nested static class.

            // Q4 d) Can an extension method access private members of the class it extends?
            // ----> No, it can only use the accessible (public / internal) members.


            //  Q5 Partial Classes and Partial Methods 
            // Q5 a) What is a Partial Class?
            // ----> A class whose definition is split across several parts/files using the "partial" keyword.
            //       The compiler merges all parts into one single class.

            // Q5 b) Why would a developer split one class into multiple files?
            // ----> To organize big classes by responsibility, to let several developers work in parallel,
            //       and to separate generated code from hand-written code.

            // Q5 c) What is a Partial Method?
            // ----> A method declared in one part of a partial class and (optionally) implemented in another part.
            //       In its classic form it returns void and has no access modifier.

            // Q5 d) What happens if a declared partial method has no implementation?
            // ----> The compiler removes the declaration and all its calls. No error and no runtime cost.
            #endregion

            //######################################

            //practical -------------------->

            DeliveryUtilities.PrintSystemTitle();

            _ = Shipment.GetTotalShipmentsCreated();
            Console.WriteLine();

            #region Creating Shipments (static field)
            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");

            DeliveryCenter center = new DeliveryCenter("Delivery Center");

            DeliveryAddress standardAddress =
                new DeliveryAddress("Cairo", "Tahrir Street", 15);

            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80, standardAddress)
            { TrackingStatus = "In Transit" };
            Console.WriteLine("Standard Shipment Created");

            DeliveryAddress expressAddress =
                new DeliveryAddress("Giza", "Pyramids Street", 22);

            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, expressAddress, 30)
            { TrackingStatus = "Out For Delivery" };
            Console.WriteLine("Express Shipment Created");

            DeliveryAddress internationalAddress =
                new DeliveryAddress("Alexandria", "Corniche Street", 8);

            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120,
                internationalAddress, "Germany", 100)
            { TrackingStatus = "Delivered" };
            Console.WriteLine("International Shipment Created");

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();
            #endregion


            #region Object Copying
            DeliveryUtilities.PrintSystemTitle("Object Copying");

            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1;   

            Console.WriteLine($"Original Shipment  : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {shipment2.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");
            Console.WriteLine();


            Console.WriteLine("Changing description through the assigned variable...");
            shipment2.Description = "Laptop (edited)";
            Console.WriteLine($"Original Description : {shipment1.Description}");
            shipment2.Description = "Laptop";   
            Console.WriteLine();

            
            Shipment copied = shipment1.CopyShipment();
            Console.WriteLine($"Copied Shipment    : {copied.TrackingCode}");
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, copied)}");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Shallow Copy", '-');

            Shipment shallowCopy = shipment1.ShallowCopy();

            Console.WriteLine($"Same Shipment Object : {ReferenceEquals(shipment1, shallowCopy)}");
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();

            shallowCopy.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shallowCopy.Destination)}");
            Console.WriteLine();

           
            shipment1.Destination.City = "Cairo";

            DeliveryUtilities.PrintSystemTitle("Deep Copy", '-');

            Shipment deepCopy = shipment1.DeepCopy();

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();

            deepCopy.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, deepCopy.Destination)}");
            Console.WriteLine();
            #endregion

            #region Extension Methods
            DeliveryUtilities.PrintSystemTitle("Extension Methods");

            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());
            Console.WriteLine();

            Console.WriteLine($"{standard.TrackingCode} Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"{international.TrackingCode} Is Delivered : {international.IsDelivered()}");
            Console.WriteLine();
            #endregion

            #region Tracking Status
            DeliveryUtilities.PrintSystemTitle("Tracking Status");

            
            standard.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();
            #endregion

            #region Static Utilities
            DeliveryUtilities.PrintSystemTitle("Static Utilities");

            DeliveryUtilities.PrintSystemTitle("Delivery Center", '-');

            
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();
            #endregion

            #region Partial Method
            DeliveryUtilities.PrintSystemTitle("Partial Method");

            express.UpdateTrackingStatus("Delivered");
            Console.WriteLine();

  
            Console.WriteLine($"Declaration (Shipment.Tracking.cs) and implementation (Shipment.cs) belong to the same class : {typeof(Shipment).Name}");
            Console.WriteLine($"{express.TrackingCode} Is Delivered : {express.IsDelivered()}");
            Console.WriteLine();
            #endregion

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
        }
    }
}
