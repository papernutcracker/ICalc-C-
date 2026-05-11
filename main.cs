using System;

namespace CalculatorArrayInterface
{
    public interface ICalc
    {
        int Less(int valueToCompare);
        int Greater(int valueToCompare);
    }

    public class MyArray : ICalc
    {
        private int[] _array;
        public MyArray(int[] array)
        {
            _array = array;
        }
        public int Less(int valueToCompare)
        {
            int count = 0;
            foreach (int item in _array)
            {
                if (item < valueToCompare)
                {
                    count++;
                }
            }
            return count;
        }
        public int Greater(int valueToCompare)
        {
            int count = 0;
            foreach (int item in _array)
            {
                if (item > valueToCompare)
                {
                    count++;
                }
            }
            return count;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Testing ICalc Interface ---");

            Console.Write("Enter the number of elements in the array: ");
            int size;
            while (!int.TryParse(Console.ReadLine(), out size) || size <= 0)
            {
                Console.Write("Invalid input. Please enter a positive integer: ");
            }

            int[] userArray = new int[size];

            Console.WriteLine("\n--- Array Initialization ---");
            for (int i = 0; i < size; i++)
            {
                Console.Write($"Enter element #{i + 1}: ");
                while (!int.TryParse(Console.ReadLine(), out userArray[i]))
                {
                    Console.Write("Invalid input. Please enter an integer: ");
                }
            }

            MyArray myArray = new MyArray(userArray);

            Console.Write("\nEnter an integer value to compare: ");
            int compareValue;
            while (!int.TryParse(Console.ReadLine(), out compareValue))
            {
                Console.Write("Invalid input. Please enter a valid integer: ");
            }

            Console.WriteLine("\n--- Results ---");
            Console.WriteLine($"Array elements: {string.Join(", ", userArray)}");
            Console.WriteLine($"Value to compare: {compareValue}\n");

            int lessCount = myArray.Less(compareValue);
            Console.WriteLine($"Number of elements less than {compareValue}: {lessCount}");

            int greaterCount = myArray.Greater(compareValue);
            Console.WriteLine($"Number of elements greater than {compareValue}: {greaterCount}");

            Console.WriteLine("\nPress Enter to exit...");
            Console.ReadLine();
        }
    }
}
