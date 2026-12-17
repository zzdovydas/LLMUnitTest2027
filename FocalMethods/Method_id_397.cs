using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_397
{
    public static int PrimeNumberSets(int L, int R)
        {
            var primesCount = 0;
            for (var i = L; i <= R; i++)
            {
                var setBitsCount = Convert.ToString(i, 2).Where(x => x == '1').Count();
                if (setBitsCount == 1)
                {
                    continue;
                }
    
                if (setBitsCount == 2 || setBitsCount == 3)
                {
                    primesCount++;
                    continue;
                }
    
                var root = (int)Math.Sqrt(setBitsCount);
                var isPrime = true;
                for (var j = 2; j <= root; j++)
                {
                    if (setBitsCount % j == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
                if (isPrime)
                {
                    primesCount++;
                }
            }
    
            return primesCount;
    
        }
}