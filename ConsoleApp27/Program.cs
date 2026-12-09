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

using System;

public struct DeliveryAddress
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

public class Shipment
{
    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;

    public string TrackingCode
    {
        get { return trackingCode; }
    }

    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                description = value;
            }
        }
    }

    public decimal Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
            {
                weight = value;
            }
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        private set
        {
            if (value > 0)
            {
                deliveryFee = value;
            }
        }
    }

    public DeliveryAddress Destination { get; set; }

    public decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5);
        }
    }

    public Shipment(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Invalid tracking code");
        }

        trackingCode = code;
        description = "Unknown";
        weight = 1;
        deliveryFee = 50;
        Destination = new DeliveryAddress("Unknown", "Unknown", 0);
    }

    public Shipment(string code, string desc, decimal w,
                    decimal fee, DeliveryAddress address)
    {
        if (string.IsNullOrWhiteSpace(code) ||
            string.IsNullOrWhiteSpace(desc) ||
            w <= 0 || fee <= 0)
        {
            throw new ArgumentException("Invalid shipment data");
        }

        trackingCode = code;
        description = desc;
        weight = w;
        deliveryFee = fee;
        Destination = address;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }
    }

    public void PrintShipment()
    {
        Console.WriteLine("Tracking Code: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight);
        Console.WriteLine("Delivery Fee: " + DeliveryFee);
        Console.WriteLine("Destination: " + Destination.GetFullAddress());
        Console.WriteLine("Estimated Cost: " + EstimatedCost);
    }
}

class Program
{
    static void Main()
    {
        DeliveryAddress address =
            new DeliveryAddress("Cairo", "Tahrir Street", 15);

        Shipment shipment =
            new Shipment("SH101", "Laptop", 3, 100, address);

        shipment.PrintShipment();
    }
}

#endregion