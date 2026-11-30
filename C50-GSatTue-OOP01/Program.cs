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
        }
    }
}
