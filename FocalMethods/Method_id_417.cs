using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_417
{
    public static string GetWord(char[] word)
            {
                string result = "";
                for (int i = 0; i < word.Length && word[i] != ' '; i++)
                {
                    result += word[i];
                }
                return result;
            }
}

