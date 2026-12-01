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

}