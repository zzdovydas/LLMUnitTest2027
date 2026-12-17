using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_42
{
    public static void SelectionSort(int[] selectionSort)
            {
                Console.WriteLine("This is the selection sort:\nFrom:");
                foreach (int start in selectionSort)
                {
                    Console.Write(start + " ");
                }
                Console.WriteLine();
    
                int smallest, temp;
                for (int sort = 0; sort < selectionSort.Length - 1; sort++)
                {
                    smallest = sort;
                    for (int sort2 = sort + 1; sort2 < selectionSort.Length - 1; sort2++)//Compare with next value
                    {
                        if (selectionSort[sort2] < selectionSort[smallest])//Second number is smaller
                        {
                            temp = selectionSort[smallest];
                            selectionSort[smallest] = selectionSort[sort2];
                            selectionSort[sort2] = temp;
                        }
                    }
                }
    
                Console.WriteLine("To: ");
    
                foreach (int start in selectionSort)
                {
                    Console.Write(start + " ");
                }
            }
}