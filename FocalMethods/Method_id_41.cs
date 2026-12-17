using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_41
{
    public static void BubbleSort(int[] bubbleSort)
            {
                Console.WriteLine("This is the bubble sort:\nFrom: ");
                foreach (int start in bubbleSort)
                {
                    Console.Write(start + " ");
                }
                Console.WriteLine();
    
                for (int sort = 0; sort < bubbleSort.Length - 1; sort++)
                {
                    for (int sort2 = 0; sort2 < bubbleSort.Length - 1; sort2++)//Compare first for
                    {
                        if (bubbleSort[sort2] > bubbleSort[sort2 + 1])//First is greater than second
                        {
                            int temp = bubbleSort[sort2];
                            bubbleSort[sort2] = bubbleSort[sort2 + 1];
                            bubbleSort[sort2 + 1] = temp;
                        }
                    }
                }
    
                Console.WriteLine("To: ");
    
                foreach (int start in bubbleSort)
                {
                    Console.Write(start + " ");
                }
            }
}