using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_498
{
    public long CountPairsMath(int[] array)
            {
                long _counter = 0;
                var _groups = array.GroupBy(x => x);
    
                foreach (var item in _groups)
                {
                    if (item.Count() <= 1)
                    {
                        continue;
                    }
    
                    long _size = item.Count();
                    long _multiplyBy = _size - 1;
                    _counter = _counter + _size * _multiplyBy;
                }
    
                return _counter;
            }
}