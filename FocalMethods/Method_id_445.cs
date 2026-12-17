using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_445
{
    public static bool SearchJaggedMatrix(int[][] mat, int target)
            {
                int low = 0;
                int m = mat.Length;
                int n = mat[0].Length;
                int high = m * n - 1;
    
                while (low <= high)
                {
    
                    int mid = (low + high) / 2;
                    int midVal = mat[mid / n][mid % n];
                    if (midVal == target)
                    {
                        return true;
                    }
                    else if (midVal >= target)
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