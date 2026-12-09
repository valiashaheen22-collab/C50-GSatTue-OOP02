#region question 1
//a)What is the difference between a class and a struct?
//A class is a reference type while a struct is a value type
//A class stores a reference to an object while a struct holds its own data
//Classes support inheritance but structs cannot inherit from other classes or structs
//Classes are suitable for complex objects while structs are suitable for small and simple data
// //b) Why are classes more suitable than structs for large applications?
// Classes are more suitable for large applications because they support inheritance allow objects to share data through references and are easier to extend and maintain they are also better for managing complex objects
#endregion
#region question 2
////a) Which class is the parent class? 
//Shipment is the parent class
////b) Which class is the child class?
//ExpressShipment is the child class
////c) What members are inherited by ExpressShipment?
//ExpressShipment inherits the public TrackingCode property from the Shipment class
////d) Why is inheritance better than duplicating the same code in multiple classes?
//Inheritance allows us to reuse code reduce duplication and make the program easier to maintain and update
#endregion
#region question 3
//Reuse your Shipment class from Assignment 01. The class should still contain the following properties: PropertyTrackingCode string  Description Weight string  Type  decimal  DeliveryFee Destination decimal  DeliveryAddress  Keep all validation rules from Assignment 01. The class should also keep: ● Constructor Overloading ● EstimatedCost property ● UpdateDeliveryFee() ● PrintShipment() 

//using System;

//public struct DeliveryAddress
//{
//    public string City;
//    public string Street;
//    public int BuildingNumber;

//    public DeliveryAddress(string city, string street, int number)
//    {
//        City = city;
//        Street = street;
//        BuildingNumber = number;
//    }

//    public string GetFullAddress()
//    {
//        return BuildingNumber + " " + Street + ", " + City;
//    }
//}

//public class Shipment
//{
//    private string trackingCode;
//    private string description;
//    private decimal weight;
//    private decimal deliveryFee;

//    public string TrackingCode
//    {
//        get { return trackingCode; }
//    }

//    public string Description
//    {
//        get { return description; }
//        set
//        {
//            if (!string.IsNullOrWhiteSpace(value))
//            {
//                description = value;
//            }
//        }
//    }

//    public decimal Weight
//    {
//        get { return weight; }
//        set
//        {
//            if (value > 0)
//            {
//                weight = value;
//            }
//        }
//    }

//    public decimal DeliveryFee
//    {
//        get { return deliveryFee; }
//        private set
//        {
//            if (value > 0)
//            {
//                deliveryFee = value;
//            }
//        }
//    }

//    public DeliveryAddress Destination { get; set; }

//    public decimal EstimatedCost
//    {
//        get
//        {
//            return DeliveryFee + (Weight * 5);
//        }
//    }

//    public Shipment(string code)
//    {
//        if (string.IsNullOrWhiteSpace(code))
//        {
//            throw new ArgumentException("Invalid tracking code");
//        }

//        trackingCode = code;
//        description = "Unknown";
//        weight = 1;
//        deliveryFee = 50;
//        Destination = new DeliveryAddress("Unknown", "Unknown", 0);
//    }

//    public Shipment(string code, string desc, decimal w,
//                    decimal fee, DeliveryAddress address)
//    {
//        if (string.IsNullOrWhiteSpace(code) ||
//            string.IsNullOrWhiteSpace(desc) ||
//            w <= 0 || fee <= 0)
//        {
//            throw new ArgumentException("Invalid shipment data");
//        }

//        trackingCode = code;
//        description = desc;
//        weight = w;
//        deliveryFee = fee;
//        Destination = address;
//    }

//    public void UpdateDeliveryFee(decimal newFee)
//    {
//        if (newFee > 0)
//        {
//            DeliveryFee = newFee;
//        }
//    }

//    public void PrintShipment()
//    {
//        Console.WriteLine("Tracking Code: " + TrackingCode);
//        Console.WriteLine("Description: " + Description);
//        Console.WriteLine("Weight: " + Weight);
//        Console.WriteLine("Delivery Fee: " + DeliveryFee);
//        Console.WriteLine("Destination: " + Destination.GetFullAddress());
//        Console.WriteLine("Estimated Cost: " + EstimatedCost);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        DeliveryAddress address =
//            new DeliveryAddress("Cairo", "Tahrir Street", 15);

//        Shipment shipment =
//            new Shipment("SH101", "Laptop", 3, 100, address);

//        shipment.PrintShipment();
//    }
//}

#endregion
#region question 4
//Create Three Shipment Types StandardShipment ExpressShipment InternationalShipment 

//using System;

//struct DeliveryAddress
//{
//    public string City;
//}

//class Shipment
//{
//    public string TrackingCode;
//    public string Description;
//    public decimal Weight;
//    public decimal DeliveryFee;
//    public DeliveryAddress Destination;

//    public Shipment(string code, string desc, decimal weight,
//                    decimal fee, DeliveryAddress address)
//    {
//        TrackingCode = code;
//        Description = desc;
//        Weight = weight;
//        DeliveryFee = fee;
//        Destination = address;
//    }

//    public virtual decimal EstimatedCost
//    {
//        get { return DeliveryFee + (Weight * 5); }
//    }
//}

//class StandardShipment : Shipment
//{
//    public StandardShipment(string code, string desc,
//        decimal weight, decimal fee, DeliveryAddress address)
//        : base(code, desc, weight, fee, address)
//    {
//    }
//}

//class ExpressShipment : Shipment
//{
//    private decimal extraFee;

//    public decimal ExtraFee
//    {
//        get { return extraFee; }
//        set
//        {
//            if (value >= 0)
//                extraFee = value;
//        }
//    }

//    public ExpressShipment(string code, string desc,
//        decimal weight, decimal fee, DeliveryAddress address,
//        decimal extraFee)
//        : base(code, desc, weight, fee, address)
//    {
//        if (extraFee < 0)
//            throw new ArgumentException("Invalid extra fee");

//        ExtraFee = extraFee;
//    }

//    public override decimal EstimatedCost
//    {
//        get { return base.EstimatedCost + ExtraFee; }
//    }
//}

//class InternationalShipment : Shipment
//{
//    private string destinationCountry = "";
//    private decimal customsFee;

//    public string DestinationCountry
//    {
//        get { return destinationCountry; }
//        set
//        {
//            if (!string.IsNullOrWhiteSpace(value))
//                destinationCountry = value;
//        }
//    }

//    public decimal CustomsFee
//    {
//        get { return customsFee; }
//        set
//        {
//            if (value >= 0)
//                customsFee = value;
//        }
//    }

//    public InternationalShipment(string code, string desc,
//        decimal weight, decimal fee, DeliveryAddress address,
//        string country, decimal customsFee)
//        : base(code, desc, weight, fee, address)
//    {
//        if (string.IsNullOrWhiteSpace(country) || customsFee < 0)
//            throw new ArgumentException("Invalid data");

//        DestinationCountry = country;
//        CustomsFee = customsFee;
//    }

//    public override decimal EstimatedCost
//    {
//        get { return base.EstimatedCost + CustomsFee; }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        DeliveryAddress address = new DeliveryAddress();
//        address.City = "Cairo";

//        StandardShipment s1 =
//            new StandardShipment("S1", "Books", 3, 100, address);

//        ExpressShipment s2 =
//            new ExpressShipment("S2", "Laptop", 3, 100, address, 20);

//        InternationalShipment s3 =
//            new InternationalShipment("S3", "Phone", 3, 100,
//                                      address, "USA", 40);

//        Console.WriteLine(s1.EstimatedCost);
//        Console.WriteLine(s2.EstimatedCost);
//        Console.WriteLine(s3.EstimatedCost);
//    }
//}






#endregion
#region question 5
//Extend your DeliveryCenter class The class should contain Member CenterName Type string Shipments

//using System;

//class Shipment
//{
//    public string TrackingCode;
//    public string Description;

//    public Shipment(string code, string description)
//    {
//        TrackingCode = code;
//        Description = description;
//    }

//    public void PrintShipment()
//    {
//        Console.WriteLine("Tracking Code: " + TrackingCode);
//        Console.WriteLine("Description: " + Description);
//    }
//}

//class DeliveryCenter
//{
//    public string CenterName;

//    private Shipment[] shipments = new Shipment[20];

//    private int count = 0;

//    // Indexer by number
//    public Shipment this[int index]
//    {
//        get
//        {
//            return shipments[index];
//        }
//    }

//    // Indexer by tracking code
//    public Shipment this[string code]
//    {
//        get
//        {
//            for (int i = 0; i < count; i++)
//            {
//                if (shipments[i].TrackingCode == code)
//                {
//                    return shipments[i];
//                }
//            }

//            return null;
//        }
//    }

//    // Add Shipment
//    public bool AddShipment(Shipment shipment)
//    {
//        if (count < 20)
//        {
//            shipments[count] = shipment;
//            count++;
//            return true;
//        }

//        return false;
//    }

//    // Remove Shipment
//    public bool RemoveShipment(string code)
//    {
//        for (int i = 0; i < count; i++)
//        {
//            if (shipments[i].TrackingCode == code)
//            {
//                for (int j = i; j < count - 1; j++)
//                {
//                    shipments[j] = shipments[j + 1];
//                }

//                shipments[count - 1] = null;
//                count--;

//                return true;
//            }
//        }

//        return false;
//    }

//    // Print All Shipments
//    public void PrintAllShipments()
//    {
//        for (int i = 0; i < count; i++)
//        {
//            shipments[i].PrintShipment();
//        }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        DeliveryCenter center = new DeliveryCenter();

//        center.CenterName = "Cairo Center";

//        Shipment s1 = new Shipment("SH101", "Laptop");
//        Shipment s2 = new Shipment("SH102", "Books");

//        center.AddShipment(s1);
//        center.AddShipment(s2);

//        Console.WriteLine("All Shipments:");
//        center.PrintAllShipments();

//        Console.WriteLine("Remove Shipment:");
//        Console.WriteLine(center.RemoveShipment("SH101"));

//        Console.WriteLine("After Removing:");
//        center.PrintAllShipments();
//    }
//}

#endregion
#region question 6
//your project must demonstrate the following relationships Inheritance
//Shipment StandardShipment ExpressShipment InternationalShipment  In Main Build a Console Application that performs the following: 


using System;

struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int number)
    {
        City = city;
        Street = street;
        BuildingNumber = number;
    }

    public string GetFullAddress()
    {
        return BuildingNumber + " " + Street + ", " + City;
    }
}

class Shipment
{
    public string TrackingCode { get; private set; }
    public string Description { get; set; }
    public decimal Weight { get; set; }
    public decimal DeliveryFee { get; private set; }
    public DeliveryAddress Destination { get; set; }

    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5; }
    }

    public Shipment(string code, string desc, decimal weight,
        decimal fee, DeliveryAddress address)
    {
        if (string.IsNullOrWhiteSpace(code) ||
            string.IsNullOrWhiteSpace(desc) ||
            weight <= 0 || fee <= 0)
        {
            throw new ArgumentException("Invalid shipment data");
        }

        TrackingCode = code;
        Description = desc;
        Weight = weight;
        DeliveryFee = fee;
        Destination = address;
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine("Tracking Code: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight);
        Console.WriteLine("Delivery Fee: " + DeliveryFee);
        Console.WriteLine("Destination: " + Destination.GetFullAddress());
        Console.WriteLine("Estimated Cost: " + EstimatedCost);
    }
}

class DeliveryCenter
{
    public string CenterName { get; set; } = "";

    private Shipment?[] shipments = new Shipment?[20];
    private int count = 0;

    public Shipment? this[int index]
    {
        get
        {
            if (index >= 0 && index < count)
                return shipments[index];

            return null;
        }
    }

    public Shipment? this[string code]
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i]?.TrackingCode == code)
                    return shipments[i];
            }

            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (count < 20)
        {
            shipments[count] = shipment;
            count++;
            return true;
        }

        return false;
    }

    public bool RemoveShipment(string code)
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i]?.TrackingCode == code)
            {
                for (int j = i; j < count - 1; j++)
                {
                    shipments[j] = shipments[j + 1];
                }

                shipments[count - 1] = null;
                count--;
                return true;
            }
        }

        return false;
    }

    public void PrintAllShipments()
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i] != null)
            {
                shipments[i]!.PrintShipment();
                Console.WriteLine();
            }
        }
    }
}


//  Question 4  Demonstrate Class Relationships Inheritance
class StandardShipment : Shipment
{
    public StandardShipment(string code, string desc,
        decimal weight, decimal fee, DeliveryAddress address)
        : base(code, desc, weight, fee, address)
    {
    }
}

class ExpressShipment : Shipment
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

    public ExpressShipment(string code, string desc,
        decimal weight, decimal fee, DeliveryAddress address,
        decimal extraFee)
        : base(code, desc, weight, fee, address)
    {
        if (extraFee < 0)
            throw new ArgumentException("Invalid extra fee");

        ExtraFee = extraFee;
    }

    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + ExtraFee; }
    }

    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine("Extra Fee: " + ExtraFee);
    }
}

class InternationalShipment : Shipment
{
    private string destinationCountry = "";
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

    public InternationalShipment(string code, string desc,
        decimal weight, decimal fee, DeliveryAddress address,
        string country, decimal customsFee)
        : base(code, desc, weight, fee, address)
    {
        if (string.IsNullOrWhiteSpace(country) || customsFee < 0)
            throw new ArgumentException("Invalid data");

        DestinationCountry = country;
        CustomsFee = customsFee;
    }

    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + CustomsFee; }
    }

    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine("Country: " + DestinationCountry);
        Console.WriteLine("Customs Fee: " + CustomsFee);
    }
}

// In Main

class Program
{
    static void Main()
    {
        // 1. Create DeliveryCenter
        DeliveryCenter center = new DeliveryCenter();

        // 2. Read Center Name
        Console.Write("Enter Center Name: ");
        center.CenterName = Console.ReadLine() ?? "";

        // 3, 4, 5, 6. Create three shipment types and read data
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine();
            Console.WriteLine("Enter Shipment " + i);

            Console.Write("Tracking Code: ");
            string code = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string desc = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal weight = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal fee = Convert.ToDecimal(Console.ReadLine());

            Console.Write("City: ");
            string city = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string street = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            DeliveryAddress address =
                new DeliveryAddress(city, street, number);

            Shipment shipment;

            if (i == 1)
            {
                // Standard Shipment
                shipment = new StandardShipment(
                    code, desc, weight, fee, address);
            }
            else if (i == 2)
            {
                // Express Shipment
                Console.Write("Extra Fee: ");
                decimal extraFee = Convert.ToDecimal(Console.ReadLine());

                shipment = new ExpressShipment(
                    code, desc, weight, fee, address, extraFee);
            }
            else
            {
                // International Shipment
                Console.Write("Destination Country: ");
                string country = Console.ReadLine() ?? "";

                Console.Write("Customs Fee: ");
                decimal customsFee = Convert.ToDecimal(Console.ReadLine());

                shipment = new InternationalShipment(
                    code, desc, weight, fee, address, country, customsFee);
            }

            // 7. Add Shipment
            bool added = center.AddShipment(shipment);

            if (added)
                Console.WriteLine("Shipment added successfully");
            else
                Console.WriteLine("Delivery center is full");
        }

        // 8. Print All Shipments
        Console.WriteLine();
        Console.WriteLine("--- All Shipments ---");
        center.PrintAllShipments();

        // 9. Search using Tracking Code Indexer
        Console.Write("Enter Tracking Code to Search: ");
        string searchCode = Console.ReadLine() ?? "";

        Shipment? found = center[searchCode];

        if (found != null)
        {
            Console.WriteLine("Shipment Found:");
            found.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment not found");
        }

        // 10. Remove Shipment
        Console.Write("Enter Tracking Code to Remove: ");
        string removeCode = Console.ReadLine() ?? "";

        bool removed = center.RemoveShipment(removeCode);

        if (removed)
            Console.WriteLine("Shipment removed successfully");
        else
            Console.WriteLine("Shipment not found");

        // 11. Print Remaining Shipments
        Console.WriteLine();
        Console.WriteLine("--- Remaining Shipments ---");
        center.PrintAllShipments();
    }
}


#endregion