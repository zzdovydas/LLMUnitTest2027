using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_401
{
    public static List<int> OrderByAbsoluteOrder(List<int> data)
        {
            var dup = new List<int>();
    
            while (data.Count > 0)
            {
                var i = data.First();
                data.Remove(i);
    
                for (var j = 0; j < data.Count; j++)
                {
                    if (i == -1 * data[j])
                    {
                        int k;
                        for (k = 0; k < dup.Count; k += 2)
                        {
                            if (Math.Abs(i) < Math.Abs(dup[k]))
                            {
                                break;
                            }
                        }
                        if (data[j] > i)
                        {
                            dup.Insert(k, data[j]);
                            dup.Insert(k, i);
                        }
                        else
                        {
                            dup.Insert(k, i);
                            dup.Insert(k, data[j]);
                        }
    
                        data.Remove(data[j]);
                        break;
                    }
                }
            }
            return dup;
        }
}