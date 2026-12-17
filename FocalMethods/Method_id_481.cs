using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_481
{
    public string Encrypt(string[,] grid)
            {
                string value = ""; // varaiable to hold ecrypted value
    
                for (int column = 0; column < grid.GetLength(1); column++)
                {
                    for (int row = 0; row < grid.GetLength(0); row++)
                    {
                        // here we go through each columns first, and them we collect all the data from the rows within that column, and then add the result to value
                        value = value + grid[row, column];
                    }
                    value += " ";
                }
    
                return value;
            }
}