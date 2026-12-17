using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_52
{
    public bool IsAPalindrome(string word)
        {
          string lowerWord = word.ToLower();
          char[] array = lowerWord.ToCharArray();
          for (int i = 0; i < array.Length; i++)
          {
            if (array[i] != array[(array.Length - 1) - i])
            {
              return false;
            }
          }
          return true;
        }
}