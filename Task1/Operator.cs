using System;

namespace Task1
{
    // A compact Operator implementation using expression-bodied members.
    // Methods intentionally use simple, readable logic and throw on invalid inputs where appropriate.
    internal class Operator
    {
        public int Add(int x, int y) => x + y;

        public int Subtract(int x, int y) => x - y;

        public int Multiply(int x, int y) => x * y;

        public double Divide(int x, int y)
        {
            if (y == 0) throw new DivideByZeroException("Cannot divide by zero.");
            return (double)x / y;
        }

        // Returns true if even, false if odd
        public bool IsEven(int num) => (num & 1) == 0;
    }
}