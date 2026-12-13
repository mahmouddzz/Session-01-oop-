using System;
using System.Collections.Generic;
using System.Text;

namespace Session_01_oop
{
    internal struct Shipment
    {
      // Private Fields
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        // TrackingCode Property
        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        // Description Property
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        // Weight Property
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        // DeliveryFee Property
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        // Destination Property
        public DeliveryAddress Destination { get; set; }

        // EstimatedCost Property
        public decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }


        // First Constructor
        public Shipment(string trackingCode)
        {
            this.trackingCode = "";
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = default;

            TrackingCode = trackingCode;
        }

        // Second Constructor
        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination) : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Update Delivery Fee Method
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // Print Shipment Method
        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }


    }
}
