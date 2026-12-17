using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_134
{
    /* Function to populate the matrix*/
            static double[,] populateMatrix(double[,] matrix, int row, int col, int n)
            {
                Console.WriteLine("Enter the elements in Matrix {0}\n", n);
    
                for (int i = 0; i < row; i++)
                {
                    for (int j = 0; j < col; j++)
                    {
                        matrix[i, j] = Convert.ToDouble(Console.ReadLine());
                    }
                }
    
                Console.WriteLine("Matrix{0} is:\n", n);
                for (int i = 0; i < row; i++)
                {
                    for (int j = 0; j < col; j++)
                    {
                        Console.Write(matrix[i, j] + "    ");
                    }
                    Console.WriteLine();
                }
                return matrix;
            }
}