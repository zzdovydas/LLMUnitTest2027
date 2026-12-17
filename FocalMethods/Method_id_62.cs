using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_62
{
    public static bool IsSentencePalindrome(string sentence)
            {
                // determine the forward version with only characters
                string forward = string.Empty;
    
                foreach (char sentenceCharacter in sentence.ToLower())
                {
                    if (char.IsLetter(sentenceCharacter))
                        forward += sentenceCharacter;
                }
    
                char[] temp = forward.ToCharArray();
                Array.Reverse(temp);
                string reverse = new string(temp);
                return forward == reverse;
            }
}