using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_416
{
    public static bool HasNumber(int[] numbers, int pos, int i)
            {
                bool hasNumber = false;
                for (int j = 0; j < pos; j++)
                {
                    if (numbers[j] == i || numbers[j] == -i)
                    {
                        hasNumber = true;
                        break;
                    }
                }
                return hasNumber;
            }
}