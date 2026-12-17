using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_161
{
    public static string GetUserInput(string validPattern = null)
            {
                var input = Console.ReadLine();
                input = input.Trim();
    
                if (validPattern != null && !System.Text.RegularExpressions.Regex.IsMatch(input, validPattern))
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("" + input + " is not valid.");
                    Console.ResetColor();
                    return null;
                }
    
                return input;
            }
}