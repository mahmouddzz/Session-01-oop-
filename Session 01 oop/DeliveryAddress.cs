using System;
using System.Collections.Generic;
using System.Text;

namespace Session_01_oop
{
    internal struct DeliveryAddress
    {
        public string city;
        public string street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"City : {city}, Street : {street}, Building Number : {BuildingNumber}";
        }


    }
}
