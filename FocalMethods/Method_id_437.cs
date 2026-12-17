using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_437
{
    //A binary gap within a positive integer N is any maximal sequence of consecutive zeros that is surrounded by ones at both ends in the binary representation of N.
    
            public static int FindBiggestBinaryGap(int N)
            {
                string binary = Convert.ToString(N, 2);
                char[] charArr = binary.ToCharArray();
                bool startingOneExists = false;
                int counter = 0;
                int maxCount = 0;
                for (int i = 0; i < charArr.Length; i++)
                {
                    if (charArr[i] == '1' && startingOneExists == false)
                    {
                        startingOneExists = true;
                    }
                    else if (charArr[i] == '1' && startingOneExists == true)
                    {
                        if (maxCount < counter) maxCount = counter;
                        counter = 0;
                    }
                    else
                    {
                        counter++;
                    }
                }
                return maxCount;
            }
}