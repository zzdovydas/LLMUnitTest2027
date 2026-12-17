using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_40
{
    public static void InsertionSort(int[] insertionSort)
            {
                Console.WriteLine("This is the insertion sort:\nFrom: ");
                foreach (int start in insertionSort)
                {
                    Console.Write(start + " ");
                }
                Console.WriteLine();
    
                for (int sort = 0; sort < insertionSort.Length - 1; sort++)
                {
                    for (int sort2 = sort + 1; sort2 > 0; sort2--)
                    {
                        if (insertionSort[sort2 - 1] > insertionSort[sort2])
                        {
                            int temp = insertionSort[sort2 - 1];
                            insertionSort[sort2 - 1] = insertionSort[sort2];
                            insertionSort[sort2] = temp;
                        }
                    }
                }
    
                Console.WriteLine("To: ");
    
                foreach (int start in insertionSort)
                {
                    Console.Write(start + " ");
                }
            }
}