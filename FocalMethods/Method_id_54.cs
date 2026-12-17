using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_54
{
    // We will create a new method that has one parameter and a returning value
            public static bool CheckPalindrome(string str){
                // We convert our str/string to two arrays
                char[] ori = str.ToCharArray();
                char[] rev = str.ToCharArray();
                // One of the arrays, rev, we will reverse all the elements inside that array
                Array.Reverse(rev);
                // using for-loops we can iterate all the elements inside the two arrays (both arrays have the same length)
                for (int i = 0; i < ori.Length; i++){
                    // if one of the element in original array in an index position doesnt satisfy with
                    // the reversed array element with the same index position, we simply return false.
                    if(ori[i] != rev[i]){return false;}
                }
                // If the for-loops did'nt encounter any mishaps, we return true.
                return true;
            }
}