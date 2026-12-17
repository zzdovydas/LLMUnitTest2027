using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_482
{
    public void PrintGrid(string[,] str)
            {
                Console.WriteLine();
    
                for (int i = 0; i < str.GetLength(0); i++)
                {
                    for (int j = 0; j < str.GetLength(1); j++)
                    {
                        System.Console.Write(str[i, j] + " ");
                    }
                    System.Console.WriteLine();
                }
    
                Console.WriteLine();
            }
}