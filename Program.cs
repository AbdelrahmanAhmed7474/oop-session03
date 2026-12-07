

//Q1 Overloading, Overriding, and Binding


//a) What is the difference between Method Overloading and Method Overriding?

//    Method overloading means defining multiple methods with the same name but different parameter lists,
//    usually in the same class. Method overriding means a derived class provides 

//    a new implementation of an inherited virtual or abstract method with the same signature.


//b) What is the difference between Static Binding and Dynamic Binding?

//    Static binding resolves which method to call at compile time,
//    based on the declared types and method parameters. Dynamic binding resolves the call at runtime,
//    based on the actual type of the object.
//    Overridden virtual methods use dynamic binding.


//Q2 Sealed Classes and Methods


//a) What is the purpose of the sealed keyword when applied to a class?

//    It prevents other classes from inheriting from that class.

//b) What is the difference between a sealed class and a sealed method?


//    A sealed class cannot be inherited from. A sealed method prevents further derived classes

//    from overriding that method.

//c) Can a sealed method be overridden? Why?

//    A sealed method cannot be overridden by a further derived class. In C#, it is written as a sealed override: 

//    it overrides a virtual method from its parent, then blocks additional overrides


using System;

namespace SmartDeliveryManagement
{

    public struct DeliveryAddress
    {
        public string Street { get; }
        public string City { get; }
        public string PostalCode { get; }

        public DeliveryAddress(string street, string city, string postalCode)
        {
            Street = TextRequired(street, nameof(street));
            City = TextRequired(city, nameof(city));
            PostalCode = TextRequired(postalCode, nameof(postalCode));
        }

        public override string ToString() => $"{Street}, {City} ({PostalCode})";

        private static string TextRequired(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Value cannot be empty or whitespace.", name);
            return value.Trim();
        }
    }

    public class Driver
    {
        public string DriverId { get; }
        public string FullName { get; }
        public string PhoneNumber { get; }

        public Driver(string driverId, string fullName, string phoneNumber)
        {
            DriverId = RequireText(driverId, nameof(driverId));
            FullName = RequireText(fullName, nameof(fullName));
            PhoneNumber = RequireText(phoneNumber, nameof(phoneNumber));
        }

        private static string RequireText(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Value cannot be empty or whitespace.", name);
            return value.Trim();
        }
    }

    public class Shipment
    {
        public string TrackingCode { get; }
        public string Description { get; }
        public decimal Weight { get; private set; }
        public decimal DeliveryFee { get; private set; }
        public DeliveryAddress Destination { get; }

        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5m);

        public Shipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = RequireText(trackingCode, nameof(trackingCode));
            Description = RequireText(description, nameof(description));
            ValidateWeight(weight);
            ValidateFee(deliveryFee, nameof(deliveryFee));
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public Shipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, string street, string city, string postalCode)
            : this(trackingCode, description, weight, deliveryFee,
                new DeliveryAddress(street, city, postalCode))
        { }

        public void UpdateDeliveryFee(decimal newFee)
        {
            ValidateFee(newFee, nameof(newFee));
            DeliveryFee = newFee;
        }

        // Overload 1: replace the current weight with the supplied weight.
        public void UpdateWeight(decimal newWeight)
        {
            ValidateWeight(newWeight);
            Weight = newWeight;
        }

        // Overload 2: set the new shipment weight including packing material.
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            ValidateWeight(newWeight);
            if (extraPackingWeight < 0)
                throw new ArgumentOutOfRangeException(nameof(extraPackingWeight), "Packing weight cannot be negative.");
            ValidateWeight(newWeight + extraPackingWeight);
            Weight = newWeight + extraPackingWeight;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight:0.##} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee:0.##} EGP");
            Console.WriteLine($"Destination   : {Destination}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }

        protected static string RequireText(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Value cannot be empty or whitespace.", name);
            return value.Trim();
        }

        private static void ValidateWeight(decimal weight)
        {
            if (weight <= 0)
                throw new ArgumentOutOfRangeException(nameof(weight), "Weight must be greater than 0.");
        }

        private static void ValidateFee(decimal fee, string name)
        {
            if (fee < 0)
                throw new ArgumentOutOfRangeException(name, "Fee cannot be negative.");
        }
    }

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination) { }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintShipment();
        }
    }

    public class ExpressShipment : Shipment
    {
        public decimal ExtraFee { get; }
        public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extraFee < 0) throw new ArgumentOutOfRangeException(nameof(extraFee));
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            base.PrintShipment();
            Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        public string DestinationCountry { get; }
        public decimal CustomsFee { get; }
        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

        public InternationalShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination, string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = RequireText(destinationCountry, nameof(destinationCountry));
            if (customsFee < 0) throw new ArgumentOutOfRangeException(nameof(customsFee));
            CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee:0.##} EGP");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs report for {TrackingCode}: {DestinationCountry}, fee {CustomsFee:0.##} EGP.");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination, string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination,
                destinationCountry, customsFee)
        { }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"PRIORITY customs report for {TrackingCode}: expedite clearance in {DestinationCountry}.");
        }
    }


    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination) { }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            base.PrintShipment();
        }
    }

    public class DeliveryCenter
    {
        private const int Capacity = 20;
        private readonly Shipment[] _shipments = new Shipment[Capacity];
        private int _count;

        public string CenterName { get; }
        public Driver Driver { get; set; }
        public int Count => _count;

        public Shipment this[int index] => index >= 0 && index < _count
            ? _shipments[index]
            : throw new IndexOutOfRangeException("No shipment at this index.");

        public Shipment this[string trackingCode] => FindShipment(trackingCode);

        public DeliveryCenter(string centerName)
        {
            CenterName = RequireText(centerName, nameof(centerName));
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null) throw new ArgumentNullException(nameof(shipment));
            if (_count >= Capacity || FindShipment(shipment.TrackingCode) != null) return false;
            _shipments[_count++] = shipment;
            return true;
        }

        public Shipment FindShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode)) return null;
            for (int i = 0; i < _count; i++)
                if (string.Equals(_shipments[i].TrackingCode, trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                    return _shipments[i];
            return null;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _count; i++)
            {
                if (!string.Equals(_shipments[i].TrackingCode, trackingCode?.Trim(), StringComparison.OrdinalIgnoreCase))
                    continue;
                for (int j = i; j < _count - 1; j++) _shipments[j] = _shipments[j + 1];
                _shipments[--_count] = null;
                return true;
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==============================================");
            Console.WriteLine($"Delivery Center: {CenterName}");
            Console.WriteLine("==============================================");
            if (Driver != null) Console.WriteLine($"Driver: {Driver.FullName} ({Driver.PhoneNumber})");
            for (int i = 0; i < _count; i++)
            {
                Console.WriteLine("----------------------------------------------");
                _shipments[i].PrintShipment(); 
            }
        }

        private static string RequireText(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Value cannot be empty or whitespace.", name);
            return value.Trim();
        }
    }

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null) throw new ArgumentNullException(nameof(shipment));
            shipment.PrintShipment(); 
        }
    }

    internal static class Program
    {
        private static void Main()
        {
            var address1 = new DeliveryAddress("Tahrir St.", "Cairo", "11511");
            var address2 = new DeliveryAddress("Nasr Rd.", "Cairo", "11765");
            var address3 = new DeliveryAddress("Main St.", "Cairo", "11835");

            var driver = new Driver("D001", "Ahmed Mohamed", "01000000000");
            var center = new DeliveryCenter("Cairo Center") { Driver = driver };

            var standard = new StandardShipment("SH001", "Laptop", 3m, 80m, address1);
            var express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, address2, 30m);
            var international = new InternationalShipment("SH003", "Television", 8m, 120m,
                address3, "Germany", 100m);

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            center.PrintAllShipments();

            Console.WriteLine("\nPrinting Using DeliveryHelper...");
            foreach (Shipment shipment in new Shipment[] { standard, express, international })
                DeliveryHelper.PrintShipmentDetails(shipment);

            Console.WriteLine("\nUpdating Weight...");
            Console.WriteLine($"Original Weight: {standard.Weight:0.##} KG");
            standard.UpdateWeight(5m);                // Overload 1: replace with 5 KG.
            Console.WriteLine($"Updated Weight: {standard.Weight:0.##} KG");
            standard.UpdateWeight(5m, 0.5m);          // Overload 2: 5 KG + 0.5 KG packing.
            Console.WriteLine($"Updated Weight After Packing: {standard.Weight:0.##} KG");

            Console.WriteLine("\nPrinting Using Shipment[]...");
            Shipment[] mixedShipments = { standard, express, international };
            foreach (Shipment shipment in mixedShipments) shipment.PrintShipment();

            
            var completed = new CompletedShipment("SH004", "Documents", 0.5m, 25m, address1);
            Console.WriteLine("\nSealed class example:");
            completed.PrintShipment();

           .
            var priority = new PriorityInternationalShipment("SH005", "Medical Supplies", 1m,
                70m, address2, "France", 20m);
            Console.WriteLine("\nSealed method example:");
            priority.GenerateCustomsReport();

            Console.WriteLine("\nSearch by tracking code SH002:");
            Shipment found = center["SH002"];
            Console.WriteLine(found == null ? "Shipment not found." : $"Found: {found.TrackingCode}");

            Console.WriteLine("\nRemoving SH002:");
            Console.WriteLine(center.RemoveShipment("SH002")
                ? "Shipment Removed Successfully."
                : "Shipment was not found.");
            Console.WriteLine("Remaining shipments:");
            center.PrintAllShipments();
        }
    }
}

