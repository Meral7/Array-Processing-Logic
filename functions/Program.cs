using System;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
internal class Program
{
    private static void Main(string[] args)
    {
        #region. Write a program in C# Sharp to find the sum of all elements of the  array.
        //int size;
        //bool flag;
        //do
        //{
        //    Console.WriteLine("enter size of array");
        //    flag = int.TryParse(Console.ReadLine(), out size);
        //}
        //while (!flag);
        //Console.Clear();
        //int[] arr = new int[size];
        //int sum = 0;
        //for (int i = 0; i < size; i++)
        //{
        //    Console.WriteLine($"enter elemeny {i + 1}");
        //    do
        //    {
        //        flag = int.TryParse(Console.ReadLine(), out arr[i]);
        //    } while (!flag);
        //    sum += arr[i];
        //}
        //while (!flag) ;
        //Console.Clear();
        //Console.WriteLine($"sum = {sum}");
        #endregion

        #region Write a program in C# Sharp to count a total number of duplicate elements in an array. 
        int size;
        bool flag;
        do
        {
            Console.WriteLine("enter size of array");
            flag = int.TryParse(Console.ReadLine(), out size);
        }
        while (!flag);
        Console.Clear();
        int[] arr = new int[size];
        int sum = 0;
        for (int i = 0; i < size; i++)
        {
            Console.WriteLine($"enter elemeny {i + 1}");
            do
                flag = int.TryParse(Console.ReadLine(), out arr[i]);
             while (!flag);
        }
        int length = arr.Length;
        Console.Clear();
        int[]freq = new int[length];

       for(int start =0 ; start < length; start++)
        {
            int count = 0;
            for (int end =length-1; end>0 ; end--)
            {
                if (arr[start] == arr[end] && end > start)
                    count++;

            }
            freq[start] =count;
        }

        #endregion
    }
}