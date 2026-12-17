using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_475
{
    public int AppleCount(int houseStart, int houseEnd, int appleTree, int[] apples)
            {
                int count = 0;
    
                foreach (int apple in apples)
                {
                    int position = appleTree + apple;
                    if (position >= houseStart && position <= houseEnd)
                        count++;
                }
    
                return count;
            }
}