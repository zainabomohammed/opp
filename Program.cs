/*
Q1) Copying a struct and a class

a) DeliveryAddress (Struct):
When we copy a struct variable into another variable,
a new independent copy is created.
If we modify the copy, the original stays unchanged.

b) Customer (Class):
When we copy a class variable, both variables refer
to the same object.
If we change the customer's name through one variable,
the other variable shows the same change.


Q2) Encapsulation

a) Problems:
1. All fields are public, so anyone can access and modify them.
2. Weight can be negative or zero.
3. DeliveryFee can be negative or zero.
4. Description can be empty or null.
5. There is no validation to protect the data.

b) Solution:
We can use private fields and public properties
with get and set accessors.

This helps us:
1. Protect the data.
2. Validate values before changing them.
3. Control access to the fields.
4. Prevent invalid data.
*/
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
        return BuildingNumber + " " + Street + ", " + City;
    }
}

public struct Shipment
{
    private string _trackingCode;
    private string _description;
    private double _weight;
    private decimal _deliveryFee;

    public string TrackingCode
    {
        get { return _trackingCode; }
    }

    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    public double Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    public decimal EstimatedCost
    {
        get { return DeliveryFee + (decimal)Weight * 5; }
    }

    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50,
              new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    public Shipment(string trackingCode, string description,
        double weight, decimal deliveryFee, DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException("Invalid tracking code");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Invalid description");

        if (weight <= 0)
            throw new ArgumentException("Weight must be greater than zero");

        if (deliveryFee <= 0)
            throw new ArgumentException("Delivery fee must be greater than zero");

        _trackingCode = trackingCode;
        _description = description;
        _weight = weight;
        _deliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public void PrintShipment()
    {
        Console.WriteLine("Tracking code: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight + " kg");
        Console.WriteLine("Delivery fee: " + DeliveryFee + " EGP");
        Console.WriteLine("Destination: " + Destination.GetFullAddress());
        Console.WriteLine("Estimated cost: " + EstimatedCost + " EGP");
    }
}

public struct DeliveryCenter
{
    private Shipment[] _shipments;
    private int _count;

    public DeliveryCenter(int capacity)
    {
        _shipments = new Shipment[capacity];
        _count = 0;
    }

    public bool AddShipment(Shipment shipment)
    {
        if (_count < _shipments.Length)
        {
            _shipments[_count] = shipment;
            _count++;
            return true;
        }

        return false;
    }
}

class Program
{
    static void Main()
    {
        DeliveryCenter center = new DeliveryCenter(10);

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Enter shipment " + (i + 1) + " data");

            Console.Write("Tracking code: ");
            string code = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Console.Write("Weight: ");
            double weight = double.Parse(Console.ReadLine());

            Console.Write("Delivery fee: ");
            decimal fee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            Console.Write("Building number: ");
            int building = int.Parse(Console.ReadLine());

            DeliveryAddress address =
                new DeliveryAddress(city, street, building);

            Shipment shipment = new Shipment(
                code, description, weight, fee, address
            );

            if (center.AddShipment(shipment))
            {
                Console.WriteLine("\nShipment added successfully.");
                shipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Delivery center is full.");
            }

            Console.WriteLine();
        }

        Console.WriteLine("--- Struct copy test ---");

        DeliveryAddress originalAddress =
            new DeliveryAddress("Cairo", "Tahrir Street", 15);

        DeliveryAddress copiedAddress = originalAddress;

        copiedAddress.Street = "Makram Ebeid Street";
        copiedAddress.BuildingNumber = 20;

        Console.WriteLine("Original address: " +
            originalAddress.GetFullAddress());

        Console.WriteLine("Copied address: " +
            copiedAddress.GetFullAddress());
    }
}