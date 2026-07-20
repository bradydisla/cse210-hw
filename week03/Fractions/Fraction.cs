using System;

namespace Fractions
{
    public class Fraction
    {
        // Attributes (Private to ensure encapsulation)
        private int _top;
        private int _bottom;

        // 1. Constructor with no parameters (Initializes to 1/1)
        public Fraction()
        {
            _top = 1;
            _bottom = 1;
        }

        // 2. Constructor with one parameter for the top (Initializes denominator to 1)
        public Fraction(int top)
        {
            _top = top;
            _bottom = 1;
        }

        // 3. Constructor with two parameters for both top and bottom
        public Fraction(int top, int bottom)
        {
            _top = top;
            _bottom = bottom;
        }

        // Getters and Setters for the Top (Numerator)
        public int GetTop()
        {
            return _top;
        }

        public void SetTop(int top)
        {
            _top = top;
        }

        // Getters and Setters for the Bottom (Denominator)
        public int GetBottom()
        {
            return _bottom;
        }

        public void SetBottom(int bottom)
        {
            // Optional basic protection against division by zero
            if (bottom == 0)
            {
                throw new ArgumentException("Denominator cannot be zero.");
            }
            _bottom = bottom;
        }

        // Method to return the fraction representation (e.g., "3/4")
        public string GetFractionString()
        {
            return $"{_top}/{_bottom}";
        }

        // Method to return the decimal value (e.g., 0.75)
        public double GetDecimalValue()
        {
            // Casting one of the integers to double to prevent integer division truncation
            return (double)_top / _bottom;
        }
    }
}