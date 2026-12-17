using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_446
{
    public static bool Search2DMatrix(int[,] mat, int target)
            {
                int low = 0;
                int high = mat.Length - 1;
    
                while (low <= high)
                {
    
                    int mid = (low + high) / 2;
                    int row = mid / mat.GetLength(1); // index/m(no. of cols) 
                    int col = mid % mat.GetLength(1); // index/m(no. of rows)
    
                    if (mat[row, col] == target)
                    {
                        return true;
                    }
                    else if (mat[row, col] >= target)
                    {
                        high = mid - 1;
                    }
                    else
                    {
                        low = mid + 1;
                    }
                }
                return false;
            }
}