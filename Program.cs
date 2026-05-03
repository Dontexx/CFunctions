using System;

public class Program
{
    public enum SortOrder
    {
        Ascending,
        Descending
    }

    // Завдання 1
    public static bool IsSorted(int[] array, SortOrder order)
    {
        if (array == null || array.Length <= 1)
            return true;

        for (int i = 0; i < array.Length - 1; i++)
        {
            if (order == SortOrder.Ascending)
            {
                if (array[i] > array[i + 1])
                    return false;
            }
            else
            {
                if (array[i] < array[i + 1])
                    return false;
            }
        }

        return true;
    }

    // Завдання 2
    public static void Transform(int[] array, SortOrder order)
    {
        if (array == null)
            return;

        if (!IsSorted(array, order))
            return;

        for (int i = 0; i < array.Length; i++)
        {
            array[i] += i;
        }
    }

    // Завдання 3
    public static double MultArithmeticElements(double a1, double t, int n)
    {
        double result = 1;
        double current = a1;

        for (int i = 0; i < n; i++)
        {
            result *= current;
            current += t;
        }

        return result;
    }

    // Завдання 4
    public static double SumGeometricElements(double a1, double t, double alim)
    {
        double sum = 0;
        double current = a1;

        while (current > alim)
        {
            sum += current;
            current *= t;
        }

        return sum;
    }

    // MAIN (для проверки)
    public static void Main()
    {
        int[] arr1 = { 5, 17, 24, 88, 33, 2 };
        int[] arr2 = { 15, 10, 3 };

        Console.WriteLine("IsSorted arr1 Asc: " + IsSorted(arr1, SortOrder.Ascending));
        Console.WriteLine("IsSorted arr2 Desc: " + IsSorted(arr2, SortOrder.Descending));

        Transform(arr1, SortOrder.Ascending);
        Transform(arr2, SortOrder.Descending);

        Console.WriteLine("arr1 after Transform:");
        PrintArray(arr1);

        Console.WriteLine("arr2 after Transform:");
        PrintArray(arr2);

        double mult = MultArithmeticElements(5, 3, 4);
        Console.WriteLine("MultArithmeticElements: " + mult);

        double sum = SumGeometricElements(100, 0.5, 20);
        Console.WriteLine("SumGeometricElements: " + sum);
    }

    // допоміжна функція
    public static void PrintArray(int[] array)
    {
        foreach (int x in array)
        {
            Console.Write(x + " ");
        }
        Console.WriteLine();
    }
}