using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_490
{
    public void BusinessLogic(int n)
            {
                BigInteger bn = 1;
    
                for (int i = 1; i <= n; i++)
                {
                    bn = bn * i;
                }
    
                System.Console.WriteLine(bn);
                Console.ReadKey();
            }
}