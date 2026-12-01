using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment5
{
    #region Question 3
    // 3 - Create a DeliveryAddress struct with City, Street, BuildingNumber, constructor, and GetFullAddress().
    internal struct DeliveryAddress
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

    #region Question 4

    // 4 - Create a Shipment struct.

    internal struct Shipment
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

            public DeliveryAddress Destination { get; set; }

  public decimal EstimatedCost
        {
             get { return deliveryFee + ((decimal)weight * 5); }
        }

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress())
        {
        }
   public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
                 this.trackingCode = "UNKNOWN";
             this.description = "Unknown";
             this.weight = 1;
            this.deliveryFee = 50;
            Destination = destination;

              TrackingCode = trackingCode;
             Description = description;
             Weight = weight;
              DeliveryFee = deliveryFee;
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
              Console.WriteLine($"Tracking Code: {TrackingCode}");
         Console.WriteLine($"Description: {Description}");
             Console.WriteLine($"Weight: {Weight} KG");
             Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
             Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
    #endregion


    #region Question 5
    // 5 - Create a DeliveryCenter struct with a private Shipment[10] array and AddShipment() method
    internal struct DeliveryCenter
      {
          private Shipment[] shipments;
            private int count;

        public DeliveryCenter()
        {
              shipments = new Shipment[10];
            count = 0;
        }

          public bool AddShipment(Shipment shipment)
        {
           if (count >= shipments.Length)
            {
                return false;
            }

              shipments[count] = shipment;
            count++;
             return true;
        }
    }
    #endregion
}
