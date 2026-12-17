using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_492
{
    public int GetNumberOfPairs(int[] array, int differenceOf)
            {
                int _numberOfPairs = 0;
    
                Array.Sort(array);
    
                for (int index = 0; index < array.Length - 1; index++)
                {
                    for (int index2 = index + 1; index2 < array.Length; index2++)
                    {
                        int _result = array[index2] - array[index];
    
                        if (_result == differenceOf)
                        {
                            _numberOfPairs++;
                        }
                        else if (_result > differenceOf)
                        {
                            break;
                        }
                    }
                }
    
                return _numberOfPairs;
            }
}