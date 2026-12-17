using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_435
{
    public string GetBinaryFromDecimal(long n)
            {
                string binaryNumber = "";
                while(n>0)
                {
                    int rem = (int)n%2;
                    if(rem==0)
                    {
                        binaryNumber = "0"+binaryNumber;
                    }
                    else
                    {
                        binaryNumber = "1" + binaryNumber;
                    }
                    n = n / 2;
                }
                return binaryNumber;
            }
}