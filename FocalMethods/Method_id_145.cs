using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_145
{
    public static void InputMatrix(ref int[,] matrix)
            {
                Random rand = new Random();
                int n = matrix.GetLength(0);
                int m = matrix.GetLength(1);
                int i, j;
    
                Console.WriteLine("Enter matrix elements.");
                Console.Write("For random generation type 1,else type 0: ");
                if (Convert.ToInt32(Console.ReadLine()) == 0)
                    for (i = 0; i < n; i++)
                        for (j = 0; j < m; j++)
                        {
                            Console.Write("[{0}][{1}]: ", i, j);
                            matrix[i, j] = Convert.ToInt32(Console.ReadLine());
                        }
                else
                    for (i = 0; i < n; i++)
                        for (j = 0; j < m; j++)
                        {
                            matrix[i, j] = rand.Next(-9, 10);
                            Console.WriteLine("[{0}][{1}]: {2}", i, j, matrix[i, j]);                       
                        }
            }
}