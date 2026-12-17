using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_378
{
    public static List<int> GetAllPrimes(int max)
        {
            var primeTable = new bool[max + 1];
    
            var sqrt = Math.Sqrt(max);
    
            for (var i = 2; i < sqrt; i++)
            {
                //mark multiples of current number as true
                if (primeTable[i]) continue;
    
                for (var j = 2 * i; j <= max; j = j + i) primeTable[j] = true;
            }
    
            //now write back results
            var result = new List<int>();
    
            for (var i = 2; i < primeTable.Length; i++)
                if (!primeTable[i])
                    result.Add(i);
    
            return result;
        }
}