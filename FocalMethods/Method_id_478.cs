using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_478
{
    public bool CheckingBlocksPlusSizeNorth(string[,] matrix, int row, int column, int endpoint, int size, int count, int starpoint)
            {
                starpoint = row - 1;
    
                if (endpoint <= -1 || starpoint <= -1)
                    return false;
    
                while (starpoint >= endpoint)
                {
                    if (!matrix[starpoint, column].Equals("G"))
                    {
                        count = 0;
                        break;
                    }
    
                    count++;
                    starpoint--;
                }
    
                if (count == size)
                    return true;
    
                return false; // put here for safety
            }
}