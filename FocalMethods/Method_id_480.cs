using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_480
{
    public string[,] GenerateGrid(string str, int row, int column) // this method will generate and return a grid
            {
                string[,] grid = new string[row, column]; // here we create our grid or our 2d array
                string temp = str; // a temporary string to hold our string value
    
                for (int rows = 0; rows < grid.GetLength(0); rows++) // we start by going through each row and and column
                {
                    for (int columns = 0; columns < grid.GetLength(1); columns++)
                    {
                        if (!(temp.Equals("")) && temp.Length > 0)
                        {
                            grid[rows, columns] = temp[0] + ""; // here we add the character to a specific location in the grid
                            temp = temp.Remove(0, 1); // for every iteration we remove the character that's been added to the grid from the temp string
                            continue; // safety mechanism to stop us going to the goto statement
                        }
                        goto outter;
                    }
                }
            outter:
    
                return grid; // returns the grid we created
            }
}