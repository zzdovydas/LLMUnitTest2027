using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_432
{
    public static int GetHighestValueFromArray(int N, int M, int[,] A)
            {
                int[] result = new int[N];
                for (int i = 0; i < M; i++)
                {
                    int startIndex = A[i,0] - 1;
                    int endIndex = A[i, 1] - 1;
                    int numberToBeAdded = A[i, 2];
                    for (int j = startIndex; j < endIndex; j++)
                    {
                        result[j] += numberToBeAdded;
                    }
                }
                int maxValue = result[0];
                for (int i = 1; i < result.Length; i++)
                {
                    if (result[i] > maxValue)
                    {
                        maxValue = result[i];
                    }
                }
                return maxValue;
                }
}