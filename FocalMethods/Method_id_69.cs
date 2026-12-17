using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_69
{
    public static bool IsPalindromeWithTrashSymbols(string inputString, string trashSymbolsString)
            {
                // Convert trashSymbolsString to lowercase for case insensitivity
                trashSymbolsString = trashSymbolsString.ToLower();
    
                int left = 0;
                int right = inputString.Length - 1;
    
                while (left < right)
                {
                    // Skip trash symbols from the left end
                    while (left < right && trashSymbolsString.Contains(inputString[left].ToString().ToLower()))
                    {
                        left++;
                    }
    
                    // Skip trash symbols from the right end
                    while (left < right && trashSymbolsString.Contains(inputString[right].ToString().ToLower()))
                    {
                        right--;
                    }
    
                    // Compare characters, ignoring case
                    if (char.ToLower(inputString[left]) != char.ToLower(inputString[right]))
                    {
                        return false;
                    }
    
                    // Move the pointers inward
                    left++;
                    right--;
                }
    
                // If the loop completes without returning false, it's a palindrome
                return true;
            }
}