using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_135
{
    /* Function to get the dimensions of the matrices*/
            public static void matrixDimension(ref int row, ref int col, int n)
            {
                Console.WriteLine("Enter the number of Rows for Matrix{0}", n);
                row = Convert.ToInt16(Console.ReadLine());
    
                Console.WriteLine("Enter the number of Columns for Matrix{0}", n);
                col = Convert.ToInt16(Console.ReadLine());
            }
}