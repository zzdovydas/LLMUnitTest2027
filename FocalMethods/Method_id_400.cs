using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_400
{
    public static bool ArrayContiguousIntegers(List<int> data)
        {
            data.Sort();
            var list = data.Distinct().ToList();
            return list[^1] == list[0] + list.Count - 1;
    
        }
}