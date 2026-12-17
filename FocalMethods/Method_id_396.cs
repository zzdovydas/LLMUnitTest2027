using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_396
{
    /// <summary>
        /// Given a Matrix of size M x N. Your task is to print the matrix K times left rotated.
        /// https://practice.geeksforgeeks.org/problems/left-rotate-matrix-k-times/0
        /// </summary>
        
        public static List<int> LeftRotateMatrix(int M, int N, int K, List<int> data, int k = 1)
        {
    
            var rotated = new List<int>();
            while (data.Count > 0)
            {
                var tmp = new List<int>();
                for (var i = N - 1; i >= 0; i--)
                {
                    tmp.Add(data[i]);
                    data.Remove(data[i]);
                }
                rotated.AddRange(tmp);
    
            }
    
            if(k == K)
            {
                return rotated;
            }
            
            return LeftRotateMatrix(M, N, K, rotated, ++k);
    
    
        }
}