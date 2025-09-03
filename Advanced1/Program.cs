// Advanced Topics Assignment 1
using System;

namespace Advanced1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Optimized Bubble Sort
            int[] arr = { 5, 1, 4, 2, 8 };
            Console.WriteLine("Original array: " + string.Join(", ", arr));
            BubbleSort(arr);
            Console.WriteLine("Sorted array: " + string.Join(", ", arr));
            #endregion

            #region Generic Range<T> Example
            Range<int> intRange = new Range<int>(10, 20);
            Console.WriteLine("Is 15 in range? " + intRange.IsInRange(15));
            Console.WriteLine("Range length: " + intRange.Length());

            Range<double> doubleRange = new Range<double>(1.5, 4.5);
            Console.WriteLine("Is 2.2 in range? " + doubleRange.IsInRange(2.2));
            Console.WriteLine("Range length: " + doubleRange.Length());
            #endregion
        }

        static void BubbleSort(int[] arr)
        {
            int n = arr.Length;
            bool swapped;
            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        swapped = true;
                    }
                }
                if (!swapped)
                    break;
            }
        }
    }

    public class Range<T> where T : IComparable<T>
    {
        public T Min { get; }
        public T Max { get; }

        public Range(T min, T max)
        {
            Min = min;
            Max = max;
        }

        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }

        public double Length()
        {
            dynamic minVal = Min;
            dynamic maxVal = Max;
            return (double)(maxVal - minVal);
        }
    }
}
