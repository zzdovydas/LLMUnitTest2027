using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_371
{
    public static bool IsSquareRoot(BigInteger number, BigInteger root)
        {
            var lowerBound = root * root;
            return number >= lowerBound && number <= lowerBound + root + root;
        }
}