namespace C50_GSatTue_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 - Theoretical Questions
            /*
            Question 1:
            a) DeliveryAddress is a struct (Value Type). Copying it creates an independent copy of the data, so modifying the copy does not affect the original variable.
            b) Customer is a class (Reference Type). Copying it copies only the reference (memory address) to the same object on the Heap, so modifying the object through one variable affects the other.

            Question 2:
            a) Problems:
            1. No data protection: all fields are public and can be changed directly.
            2. No validation: invalid values (e.g., negative Weight/DeliveryFee or empty Description) can be assigned.
            3. No access control: cannot make fields read-only or restrict setters.
            4. Tight coupling: external code depends directly on internal fields.

            b) Improvement:
            Private fields hide internal state, while public properties enforce validation in setters (keeping the previous valid value if input is invalid), control read/write access (e.g., read-only or private set), allow calculated properties like EstimatedCost, and decouple internal storage from external code.
            */
            #endregion
            #region Question 6 not f and d
            DeliveryCenter center = new DeliveryCenter();
            Shipment[] shipments = new Shipment[3];
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i + 1} Data");
                Console.Write("Tracking Code: ");
                string code = Console.ReadLine() ?? "";
                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";
                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine() ?? "1");
                Console.Write("Delivery Fee: ");
                decimal fee = decimal.Parse(Console.ReadLine() ?? "50");
                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";
                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";
                Console.Write("Building Number: ");
                int building = int.Parse(Console.ReadLine() ?? "0");
                DeliveryAddress address = new DeliveryAddress(city, street, building);
                Shipment shipment = new Shipment(code, description, weight, fee, address);
                shipments[i] = shipment;
                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment added successfully.");
                else
                    Console.WriteLine("Delivery center is full.");
            }
            Console.Write("Enter a tracking code to search: ");
            string search = Console.ReadLine() ?? "";
            bool found = false;
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].TrackingCode == search)
                {
                    Console.WriteLine($"Shipment found: {shipments[i].TrackingCode} - {shipments[i].Description}");
                    found = true;
                    break;
                }
            }
            if (!found)
                Console.WriteLine("Shipment not found.");
            Console.WriteLine("--- Struct Copy Test ---");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;
            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;
            Console.WriteLine($"Original Address: {original.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
            #endregion
        }
    }
}
