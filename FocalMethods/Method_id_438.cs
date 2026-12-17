using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_438
{
    public bool CheckIfTheNumberIsPrime(int n)
            {
                bool prime = true;
                for (int i = 2; i < n; i++)
                {
                    if (n % i == 0)
                    {
                        prime = false;
                        break;
                    }
                }
                return prime;
            }
}