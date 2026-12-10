using System;

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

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

    public override string ToString()
    {
        return GetFullAddress();
    }
}

public class Shipment
{
    private string trackingCode;
    private string description;
    private double weight;
    private decimal deliveryFee;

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

    public double Weight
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

    public DeliveryAddress Destination { get; set; }

    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + ((decimal)Weight * 5); }
    }

    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException("Tracking code is required.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.");

        if (weight <= 0)
            throw new ArgumentException("Weight must be greater than 0.");

        if (deliveryFee <= 0)
            throw new ArgumentException("Delivery fee must be greater than 0.");

        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine($"Tracking Code  : {TrackingCode}");
        Console.WriteLine($"Description    : {Description}");
        Console.WriteLine($"Weight         : {Weight} KG");
        Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
        Console.WriteLine($"Destination    : {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
    }
}

public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public StandardShipment(string trackingCode)
        : base(trackingCode)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        base.PrintShipment();
    }
}

public class ExpressShipment : Shipment
{
    private decimal extraFee;

    public decimal ExtraFee
    {
        get { return extraFee; }
        set
        {
            if (value >= 0)
                extraFee = value;
        }
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + ((decimal)Weight * 5) + ExtraFee; }
    }

    public ExpressShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (extraFee < 0)
            throw new ArgumentException("Extra fee cannot be negative.");

        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        base.PrintShipment();
        Console.WriteLine($"Extra Fee      : {ExtraFee} EGP");
    }
}

public class InternationalShipment : Shipment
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
        get { return DeliveryFee + ((decimal)Weight * 5) + CustomsFee; }
    }

    public InternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (string.IsNullOrWhiteSpace(destinationCountry))
            throw new ArgumentException("Destination country is required.");

        if (customsFee < 0)
            throw new ArgumentException("Customs fee cannot be negative.");

        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        base.PrintShipment();
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee          : {CustomsFee} EGP");
    }
}

public class DeliveryCenter
{
    private readonly Shipment[] shipments = new Shipment[20];

    public string CenterName { get; set; }

    public DeliveryCenter(string centerName)
    {
        CenterName = string.IsNullOrWhiteSpace(centerName) ? "Unknown Center" : centerName;
    }

    public Shipment this[int index]
    {
        get
        {
            if (index < 0 || index >= shipments.Length)
                return null;

            return shipments[index];
        }
        set
        {
            if (index >= 0 && index < shipments.Length)
                shipments[index] = value;
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return null;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                    return shipments[i];
            }

            return null;
        }
    }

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
        if (string.IsNullOrWhiteSpace(trackingCode))
            return false;

        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] != null &&
                shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
            {
                for (int j = i; j < shipments.Length - 1; j++)
                    shipments[j] = shipments[j + 1];

                shipments[shipments.Length - 1] = null;
                return true;
            }
        }

        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine();
        Console.WriteLine($"Delivery Center: {CenterName}");
        Console.WriteLine(new string('=', 45));

        bool found = false;

        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] != null)
            {
                found = true;
                shipments[i].PrintShipment();
                Console.WriteLine(new string('-', 45));
            }
        }

        if (!found)
            Console.WriteLine("No shipments available.");
    }
}

public class Program
{
    private static string ReadRequired(string message)
    {
        string value;

        do
        {
            Console.Write(message);
            value = Console.ReadLine();
        }
        while (string.IsNullOrWhiteSpace(value));

        return value;
    }

    private static double ReadPositiveDouble(string message)
    {
        double value;

        while (true)
        {
            Console.Write(message);

            if (double.TryParse(Console.ReadLine(), out value) && value > 0)
                return value;

            Console.WriteLine("Enter a value greater than 0.");
        }
    }

    private static decimal ReadPositiveDecimal(string message)
    {
        decimal value;

        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(Console.ReadLine(), out value) && value > 0)
                return value;

            Console.WriteLine("Enter a value greater than 0.");
        }
    }

    private static decimal ReadNonNegativeDecimal(string message)
    {
        decimal value;

        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(Console.ReadLine(), out value) && value >= 0)
                return value;

            Console.WriteLine("Enter a value greater than or equal to 0.");
        }
    }

    private static DeliveryAddress ReadAddress()
    {
        string city = ReadRequired("City: ");
        string street = ReadRequired("Street: ");
        int buildingNumber;

        while (true)
        {
            Console.Write("Building Number: ");

            if (int.TryParse(Console.ReadLine(), out buildingNumber) && buildingNumber >= 0)
                break;

            Console.WriteLine("Enter a valid building number.");
        }

        return new DeliveryAddress(city, street, buildingNumber);
    }

    private static StandardShipment ReadStandardShipment()
    {
        Console.WriteLine();
        Console.WriteLine("Enter Standard Shipment Data");

        string code = ReadRequired("Tracking Code: ");
        string description = ReadRequired("Description: ");
        double weight = ReadPositiveDouble("Weight: ");
        decimal fee = ReadPositiveDecimal("Delivery Fee: ");
        DeliveryAddress address = ReadAddress();

        return new StandardShipment(code, description, weight, fee, address);
    }

    private static ExpressShipment ReadExpressShipment()
    {
        Console.WriteLine();
        Console.WriteLine("Enter Express Shipment Data");

        string code = ReadRequired("Tracking Code: ");
        string description = ReadRequired("Description: ");
        double weight = ReadPositiveDouble("Weight: ");
        decimal fee = ReadPositiveDecimal("Delivery Fee: ");
        DeliveryAddress address = ReadAddress();
        decimal extraFee = ReadNonNegativeDecimal("Extra Fee: ");

        return new ExpressShipment(code, description, weight, fee, address, extraFee);
    }

    private static InternationalShipment ReadInternationalShipment()
    {
        Console.WriteLine();
        Console.WriteLine("Enter International Shipment Data");

        string code = ReadRequired("Tracking Code: ");
        string description = ReadRequired("Description: ");
        double weight = ReadPositiveDouble("Weight: ");
        decimal fee = ReadPositiveDecimal("Delivery Fee: ");
        DeliveryAddress address = ReadAddress();
        string country = ReadRequired("Destination Country: ");
        decimal customsFee = ReadNonNegativeDecimal("Customs Fee: ");

        return new InternationalShipment(code, description, weight, fee, address, country, customsFee);
    }

    public static void Main()
    {
        Console.WriteLine("Smart Delivery Management System");

        string centerName = ReadRequired("Enter Delivery Center Name: ");
        DeliveryCenter center = new DeliveryCenter(centerName);

        try
        {
            StandardShipment standard = ReadStandardShipment();
            ExpressShipment express = ReadExpressShipment();
            InternationalShipment international = ReadInternationalShipment();

            Console.WriteLine();
            Console.WriteLine(center.AddShipment(standard) ? "Shipment Added Successfully." : "Could not add shipment.");
            Console.WriteLine(center.AddShipment(express) ? "Shipment Added Successfully." : "Could not add shipment.");
            Console.WriteLine(center.AddShipment(international) ? "Shipment Added Successfully." : "Could not add shipment.");

            center.PrintAllShipments();

            string searchCode = ReadRequired("Enter Tracking Code to Search: ");
            Shipment found = center[searchCode];

            if (found == null)
                Console.WriteLine("Shipment not found.");
            else
            {
                Console.WriteLine("Shipment found:");
                found.PrintShipment();
            }

            string removeCode = ReadRequired("Enter Tracking Code to Remove: ");

            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment not found.");

            Console.WriteLine();
            Console.WriteLine("Remaining Shipments");
            center.PrintAllShipments();

            Console.WriteLine();
            Console.WriteLine("Struct Copy Test");

            DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copiedAddress = originalAddress;
            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copiedAddress.GetFullAddress()}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Invalid data: {ex.Message}");
        }
    }
}
