using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_27
{
    static int[] GetInputArray()
            {
                List<int> inputList = new List<int>();
                Console.WriteLine("Enter ints to be sorted, enter string to quit: ");
    
                while (true)
                {
                    int i;
                    string num = Console.ReadLine();
                    if (Int32.TryParse(num, out i))
                    {
                        inputList.Add(i);
                    }
                    else
                    {
                        Console.WriteLine();
                        break;
                    }
                }
    
                return inputList.ToArray();
            }
}