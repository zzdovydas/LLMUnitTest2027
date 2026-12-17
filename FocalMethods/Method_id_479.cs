using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_479
{
    public int MultiplyAll(IList<int> list)
            {
                if (list.Count == 0)
                    return 0;
    
                int count = 1;
    
                for (int index = 0; index < 2; index++)
                {
                    count = count * list[index];
                }
    
                return count;
            }
}