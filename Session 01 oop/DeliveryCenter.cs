using System;
using System.Collections.Generic;
using System.Text;

namespace Session_01_oop
{
    internal struct DeliveryCenter
    {
        // Private Fields
        private Shipment[] shipments;
        private int shipmentCount;

        // Constructor
        public DeliveryCenter()
        {
            shipments = new Shipment[10];
            shipmentCount = 0;
        }

        // Integer Indexer
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipmentCount)
                    return shipments[index];

                return default;
            }
            set
            {
                if (index >= 0 && index < shipmentCount)
                    shipments[index] = value;
            }
        }

        // String Indexer
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipmentCount; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }

                return default;
            }
        }

        // Add Shipment Method
        public bool AddShipment(Shipment shipment)
        {
            if (shipmentCount >= shipments.Length)
                return false;

            shipments[shipmentCount] = shipment;
            shipmentCount++;

            return true;
        }

    }
}
