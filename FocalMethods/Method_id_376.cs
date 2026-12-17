using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_376
{
    public static void Recurse<T>(List<T> n, int r, bool withRepetition,
            int k, List<T> prefix, HashSet<int> prefixIndices,
            List<List<T>> result)
        {
            if (prefix.Count == r)
            {
                result.Add(new List<T>(prefix));
                return;
            }
    
            for (var j = k; j < n.Count; j++)
            {
                if (prefixIndices.Contains(j) && !withRepetition) continue;
    
                prefix.Add(n[j]);
                prefixIndices.Add(j);
    
                Recurse(n, r, withRepetition, j, prefix, prefixIndices, result);
    
                prefix.RemoveAt(prefix.Count - 1);
                prefixIndices.Remove(j);
            }
        }
}