using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_444
{
    public static int FindSingleNumber(int[] nums)
            {
                int uniqueNumber = 0;
                foreach (int i in nums)
                {
                    uniqueNumber ^= i;
                }
                return uniqueNumber;
            }
}