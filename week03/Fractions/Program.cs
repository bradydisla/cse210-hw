using System;

namespace Fractions
{
    class Program
    {
        static void Main(string[] args)
        {
            // Verify Constructor 1: No parameters (1/1)
            Fraction f1 = new Fraction();
            Console.WriteLine(f1.GetFractionString());
            Console.WriteLine(f1.GetDecimalValue());

            // Verify Constructor 2: One parameter (5/1)
            Fraction f2 = new Fraction(5);
            Console.WriteLine(f2.GetFractionString());
            Console.WriteLine(f2.GetDecimalValue());

            // Verify Constructor 3: Two parameters (3/4)
            Fraction f3 = new Fraction(3, 4);
            Console.WriteLine(f3.GetFractionString());
            Console.WriteLine(f3.GetDecimalValue());

            // Verify Constructor 3: Another two-parameter test (1/3)
            Fraction f4 = new Fraction(1, 3);
            Console.WriteLine(f4.GetFractionString());
            Console.WriteLine(f4.GetDecimalValue());

            // -----------------------------------------------------------------
            // Verification of Getters and Setters
            // -----------------------------------------------------------------
            Console.WriteLine("\n--- Testing Getters and Setters ---");
            Fraction testFraction = new Fraction();
            
            // Modify using setters
            testFraction.SetTop(6);
            testFraction.SetBottom(7);
            
            // Retrieve using getters and display
            Console.WriteLine($"Retrieved Top via Getter: {testFraction.GetTop()}");
            Console.WriteLine($"Retrieved Bottom via Getter: {testFraction.GetBottom()}");
            Console.WriteLine($"Updated Fraction String: {testFraction.GetFractionString()}");
        }
    }
}