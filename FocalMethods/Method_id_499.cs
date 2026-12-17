using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_499
{
    public static void ShowLocation(string[,] grid, int xrow, int xcolumn)
            {
                for (int row = 0; row < 6; row++)
                {
                    for (int column = 0; column < 6; column++)
                    {
                        if (row == xrow && column == xcolumn)
                        {
                            Console.Write("H");
                        }
                        else
                        {
                            Console.Write(grid[row, column]);
                        }
                    }
                    Console.WriteLine("");
                }
                Console.WriteLine("Finished ------");
            }
}