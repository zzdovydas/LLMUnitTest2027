using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_28
{
    public static void PrintArray(int[] inputArray)
            {
                foreach (int i in inputArray)
                {
                    if (inputArray[inputArray.Length - 1] == i)
                    {
                        Console.Write(i);
                    }
                    else
                    {
                        Console.Write(i + ", ");
                    }
                }
                Console.WriteLine();
            }
}