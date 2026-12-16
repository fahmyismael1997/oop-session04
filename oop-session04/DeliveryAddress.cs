using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(int buildingNumber, string street, string city)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street} , {City}";

        }
    }
}
