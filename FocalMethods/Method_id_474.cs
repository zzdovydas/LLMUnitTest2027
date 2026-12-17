using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_474
{
    public void DisplayGrid(int[,] grid)
            {
                System.Console.WriteLine();
    
                for (int row = 0; row < grid.GetLength(0); row++)
                {
                    for (int column = 0; column < grid.GetLength(1); column++)
                    {
                        System.Console.Write(grid[row, column] + " ");
                    }
                    System.Console.WriteLine();
                }
    
                System.Console.WriteLine();
            }
}