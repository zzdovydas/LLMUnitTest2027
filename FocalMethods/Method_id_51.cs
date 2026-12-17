using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_51
{
    // Function to check if a string is a palindrome
        public static bool IsPalindrome(string str)
        {
            // Remove spaces and convert the string to lower case for a case-insensitive check
            str = str.Replace(" ", "").ToLower();
    
            // Compare characters from both ends of the string
            int left = 0;
            int right = str.Length - 1;
    
            while (left < right)
            {
                if (str[left] != str[right])
                {
                    return false; // Return false if characters don't match
                }
                left++;
                right--;
            }
    
            return true; // Return true if all characters match
        }
}