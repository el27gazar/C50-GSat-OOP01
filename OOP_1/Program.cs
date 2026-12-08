using System.Diagnostics.Metrics;
using System.Reflection.PortableExecutable;
using static System.Runtime.InteropServices.JavaScript.JSType;

Console.WriteLine("El Gazar..");

#region 6. In Main

    //a) a. Create a DeliveryCenter.
DeliveryCenter deliveryCenter = new DeliveryCenter();

//b) b. Read data for three shipments from the user.
//c) c. Create each Shipment and add it to the DeliveryCenter.

for(int i = 0; i < 3; i++)
{
    Console.WriteLine("Enter data for shipment {0}", i + 1);
    Console.Write("Tracking Code: ");
    string trackingCode = Console.ReadLine();
    Console.Write("Description: ");
    string description = Console.ReadLine();
    Console.Write("Weight: ");
    double weight = double.Parse(Console.ReadLine());
    Console.Write("Delivery Fee: ");
    decimal deliveryFee = decimal.Parse(Console.ReadLine());
    Console.Write("City: ");
    string city = Console.ReadLine();
    Console.Write("Street: ");
    string street = Console.ReadLine();
    Console.Write("Building Number: ");
    int buildingNumber = int.Parse(Console.ReadLine());

    DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);
    Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, destination);
    deliveryCenter.AddShipment(shipment);
    Console.WriteLine("shipment added successfully");
}
//d) d. Print the three shipments using the integer indexer.
for (int i = 0; i < 3; i++)
{
    Console.WriteLine("Shipment {0}:", i + 1);
    deliveryCenter[i].PrintShipment();
    Console.WriteLine();
}
//--------------------------------
//e) e.Ask the user to enter a tracking code.
//f) f. Search for the shipment using the string indexer.
//g) g. Print the shipment if found; otherwise print:Shipment not found.

Console.WriteLine("Enter tracking code to search:");
string searchTrackingCode = Console.ReadLine();
if (deliveryCenter[searchTrackingCode].TrackingCode != null)
{
   shipments[0] = deliveryCenter[searchTrackingCode];
    shipments[0].PrintShipment();
}
else
{
    Console.WriteLine("Shipment not found.");
}
//--------------------------------
//h) Demonstrate the DeliveryAddress struct copy behavior.

DeliveryAddress address = new DeliveryAddress("minya", "samlute", 123);
DeliveryAddress address2 = address;
address2.City = "cairo";

Console.WriteLine(address.City);
Console.WriteLine(address2.City);

#endregion

#region Question 1

//Q1.
//a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
//=>  not affect on the original copy.(value type)

//b) What happens when a Customer variable is copied into another variable and one variable modifies the object
//=> affect on the original copy.(reference type)

#endregion

#region Question 2
//Q2.
//public struct Shipment
//{
//    public string Description;
//    public double Weight;
//    public decimal deliveryfees;
//}

//a) Identify at least three problems with this design from an encapsulation perspective.
// 1.All fields are public. anyone can access and modify them directly.
//2. No validation => weight and deliveryfees can be negative.
//3. Hard to change later. 
//--------------------------------------------------------
//b) How can private fields and public properties improve this design?
//=> By using private fields and public properties, we can control access to the data
//=> implement validation .
//=> improve encapsulation
#endregion

#region Question 3
//Q3.User Story: You are building a simple Smart Delivery Management System for a delivery company. The system
//man - ages shipment data, delivery addresses, prices, and shipment searching. Build it as a Console Application that
//reads data from the user and prints shipment information.

//1. Create a DeliveryAddress struct with:
//• City of type string.
//• Street of type string.
//• BuildingNumber of type int.
//• A constructor that initializes all fields.
//• A GetFullAddress() method that returns the complete address as one string.
//Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that
//the original did not change.

//DeliveryAddress address = new DeliveryAddress("minya", "samlute", 123);

//DeliveryAddress address2 = address; 
//address2.City = "cairo";

//Console.WriteLine(address.City);
//Console.WriteLine(address2.City);


//------------------------------------------=-----------------------
//2.Add constructor overloading to Shipment:
//• The first constructor receives only trackingCode.
//• The first constructor uses default values: Description = "Unknown", Weight = 1, DeliveryFee = 50, and a
//default destination.
//• The second constructor receives trackingCode, description, weight, deliveryFee, and destination.
//• Each constructor must initialize the object with valid data.
//---------------------------------------------------------
//3.Add the following methods to Shipment:
//• UpdateDeliveryFee(decimal newFee): updates the fee only when newFee is greater than 0.
//• PrintShipment(): prints all shipment information, including the estimated cost.

public struct Shipment
{
    public Shipment(string trackingCode)
    {
        this.trackingCode = trackingCode;
        this.description = "Unknown";
        this.weight = 1;
        this.deliveryFee = 50;
        this.Destination = new DeliveryAddress();
    }
    public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
    {
        this.trackingCode = trackingCode;
        this.description = description;
        this.weight = weight;
        this.deliveryFee = deliveryFee;
        this.Destination = destination;
    }
    private string trackingCode;
    private string description;
    private double weight;
    private decimal deliveryFee;
    public DeliveryAddress Destination { get; set; }

    public string TrackingCode
    {
        get { return trackingCode; }
       private set
        {
            if(!string.IsNullOrWhiteSpace(trackingCode))
            {
                trackingCode = value;
            }
            
        }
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
    public double Weight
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

    public double EstimatedCost
    {
        get { return (double)DeliveryFee + (Weight * 5); }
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
        Console.WriteLine($"Tracking Code: {trackingCode}");
        Console.WriteLine($"Description: {description}");
        Console.WriteLine($"Weight: {weight} kg");
        Console.WriteLine($"Delivery Fee: {deliveryFee}");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost}");
    }
}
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
}

#endregion

#region DeliveryCenter struct


public struct DeliveryCenter
{
    // عشان يروح الايرور
    public DeliveryCenter()
    {
        
    }

    private Shipment[] shipments = new Shipment[10];
    
    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < shipments.Length)
            {
                return shipments[index];
            }
            else
            {
                return default;
            }
        }
        set
        {
            if (index >= 0 && index < shipments.Length)
            {
                shipments[index] = value;
            }
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    return shipments[i];
                }
            }
            return default;
        }
    }

    public bool AddShipment(Shipment shipment) { 
        for (int i=0; i < shipments.Length; i++)
        {
            if (shipments[i].TrackingCode==null)
            {
                shipments[i] = shipment;
                return true;
            }
        }
        return false;
    }

    //● Allows replacing a shipment.
  public bool ReplaceShipment(string trackingCode, Shipment newShipment)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i].TrackingCode == trackingCode)
            {
                shipments[i] = newShipment;
                return true;
            }
        }
        return false;
    }
}
#endregion

