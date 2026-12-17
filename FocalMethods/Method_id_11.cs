using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_11
{
    public static void Main(string[] args)
            {
                int[] nums = new int[10];
                Random rnd = new Random();
                int temp = 0;
    
                // fill up the array with random numbers
                for(int x = 0; x < nums.Length; x++)
                    nums[x] = rnd.Next(50);
    
                // display before
                Console.WriteLine("Number set before sorting...");
                foreach(int num in nums)
                    Console.Write(num + "    ");
    
                Console.WriteLine();
    
                // Bubble sort
    
                // dictates the number of passes
                for(int x = 0; x < nums.Length; x++)
                {
                    for(int y = 0; y < nums.Length - 1; y++)
                    {
                        if (nums[y] > nums[y + 1])
                        {
                            temp = nums[y];
                            nums[y] = nums[y + 1];
                            nums[y + 1] = temp;
                        }
    
                        Console.Write("Pass " + x + " : ");
                        foreach (int num in nums)
                            Console.Write(num + "    ");
                        Console.WriteLine();
                    }
    
                }
    
                // display after
                Console.WriteLine("Number set after sorting...");
                foreach (int num in nums)
                    Console.Write(num + "    ");
    
                Console.ReadKey();
            }
}