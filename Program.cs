using System;

namespace Lab4_Recursion
{
    class Lab4_Recursion
    {
        /// <summary>
        /// Computes the factorial of a non-negative integer n recursively.
        /// </summary>
        /// <param name="n">A non-negative integer</param>
        /// <returns>The factorial of n (n!)</returns>
        /// <remarks>Time Complexity: O(n), Space Complexity: O(n) due to recursive call stack.</remarks>
        public static int Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentException("Input must be non-negative.");
            if (n == 0)
                return 1;
            return n * Factorial(n - 1);
        }

        /// <summary>
        /// Computes the nth Fibonacci number recursively.
        /// </summary>
        /// <param name="n">A non-negative integer</param>
        /// <returns>The nth Fibonacci number</returns>
        /// <remarks>Time Complexity: O(φ^n), Space Complexity: O(n) due to recursive depth.</remarks>
        public static int Fibonacci(int n)
        {
            if (n < 0)
                throw new ArgumentException("Input must be non-negative.");
            if (n == 0)
                return 0;
            if (n == 1)
                return 1;
            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }

        /// <summary>
        /// Recursively computes the sum of elements in an array starting from a given index.
        /// </summary>
        /// <param name="arr">The input array</param>
        /// <param name="index">The starting index</param>
        /// <returns>The sum of elements from index to end</returns>
        /// <remarks>Time Complexity: O(n), Space Complexity: O(n) due to recursive depth.</remarks>
        public static int SumArray(int[] arr, int index)
        {
            if (index == arr.Length)
                return 0;
            return arr[index] + SumArray(arr, index + 1);
        }

        /// <summary>
        /// Recursively checks if a target value exists in the array starting from a given index.
        /// </summary>
        /// <param name="arr">The input array</param>
        /// <param name="index">The starting index</param>
        /// <param name="target">The value to search for</param>
        /// <returns>True if target is found, otherwise false</returns>
        /// <remarks>Time Complexity: O(n), Space Complexity: O(n) due to recursive depth.</remarks>
        public static bool Contains(int[] arr, int index, int target)
        {
            if (index == arr.Length)
                return false;
            if (arr[index] == target)
                return true;
            return Contains(arr, index + 1, target);
        }

        static void Main(string[] args)
        {
            // Test Factorial
            Console.WriteLine("Factorial Tests:");
            Console.WriteLine($"Factorial(0) = {Factorial(0)}"); // Expected: 1
            Console.WriteLine($"Factorial(5) = {Factorial(5)}"); // Expected: 120

            // Test Fibonacci
            Console.WriteLine("\nFibonacci Tests:");
            Console.WriteLine($"Fibonacci(0) = {Fibonacci(0)}"); // Expected: 0
            Console.WriteLine($"Fibonacci(1) = {Fibonacci(1)}"); // Expected: 1
            Console.WriteLine($"Fibonacci(7) = {Fibonacci(7)}"); // Expected: 13

            // Test SumArray
            Console.WriteLine("\nSumArray Tests:");
            Console.WriteLine($"SumArray(new int[]{{}}, 0) = {SumArray(new int[] { }, 0)}"); // Expected: 0
            Console.WriteLine($"SumArray(new int[]{{1, 2, 3}}, 0) = {SumArray(new int[] { 1, 2, 3 }, 0)}"); // Expected: 6

            // Test Contains
            Console.WriteLine("\nContains Tests:");
            Console.WriteLine($"Contains(new int[]{{1, 2, 3}}, 0, 2) = {Contains(new int[] { 1, 2, 3 }, 0, 2)}"); // Expected: True
            Console.WriteLine($"Contains(new int[]{{1, 2, 3}}, 0, 4) = {Contains(new int[] { 1, 2, 3 }, 0, 4)}"); // Expected: False
        }
    }
}
