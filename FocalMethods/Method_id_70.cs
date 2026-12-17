using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_70
{
    public static bool PalindromeChecker(string userInput)
            {
                char[] cArray = userInput.ToCharArray();
                string arrayReverse = String.Empty;
                
                for(int i = cArray.Length - 1; i > -1; i--)
                {
                    arrayReverse += cArray[i];
                }
                string outputString = arrayReverse.ToString();
    
                if(userInput == outputString)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
}