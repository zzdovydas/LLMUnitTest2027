using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_174
{
    public static int GetNumberOfVowels(string word)
            {
                char[] vowels = new char[] { 'a','o','e','i','u' };
                int numberOfVowels=0;
                foreach (char item in word.ToLower())
                {
                    if (vowels.Contains(item))
                    {
                        numberOfVowels++;
                    }
                }
                return numberOfVowels;
            }
}