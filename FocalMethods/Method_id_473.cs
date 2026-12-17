using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_473
{
    public bool ContainsALadders(int[] array)
            {
                foreach (int element in array)
                {
                    if (element != 0)
                    {
                        return true;
                    }
                }
    
                return false;
            }
}