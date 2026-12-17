using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_472
{
    public int[,] GenerateCoordinates(int row)
            {
                int[,] coordinates = new int[row, 2];
    
                for (int rwI = 0; rwI < row; rwI++)
                {
                    string coordin = System.Console.ReadLine();
                    string[] coordinArray = coordin.Split(' ');
    
                    for (int col = 0; col < 2; col++)
                    {
                        //Console.WriteLine("enetr coordinates");
                        coordinates[rwI, col] = Int32.Parse(coordinArray[col]);
                    }
                }
    
                return coordinates;
            }
}