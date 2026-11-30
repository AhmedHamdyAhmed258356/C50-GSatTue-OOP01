using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP01
{
    #region Question 1 (Part 2 / 1):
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
}
