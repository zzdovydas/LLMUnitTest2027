using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_451
{
    public static void FindAllCombinations(string str, int n)
            {
                for (int length = 1; length <= n; length++)
                {
                    // End index is tricky.
                    for (int start = 0; start <= n - length; start++)
                    {
                        string substring = str.Substring(start, length);
                        Console.WriteLine(substring);
                    }
                }
            }
}