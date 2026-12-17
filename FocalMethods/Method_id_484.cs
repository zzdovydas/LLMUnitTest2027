using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_484
{
    public string Result(string[,] str)
            {
                string value = "";
    
                for (int row = 0; row < str.GetLength(0); row++)
                {
                    for (int column = 0; column < str.GetLength(1); column++)
                    {
                        value = value + str[row, column];
                    }
                }
    
                return value;
            }
}