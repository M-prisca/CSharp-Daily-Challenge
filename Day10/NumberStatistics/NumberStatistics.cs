
using System;

public static class NumberStatistics
{
    public static int? FindSecondLargest(int[] numbers)
    {
        if (numbers == null)
        {
            throw new ArgumentNullException(nameof(numbers));
        }

        int? largest = null;
        int? secondLargest = null;

        foreach (int number in numbers)
        {
            if (largest == null || number > largest)
            {
                secondLargest = largest;
                largest = number;
            }
            else if (number != largest &&
                     (secondLargest == null || number > secondLargest))
            {
                secondLargest = number;
            }
        }

        return secondLargest;
    }
}
