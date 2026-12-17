using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_476
{
    public char GetEncryptedLetter(char ch, int ky)
            {
                char character = ch;
                int ascii = (int)ch;
                int key = ky;
    
                // This branching statement decides if the letter we are dealing with is lowercase or uppercase.
                if (ascii > 64 && ascii < 91)
                {
                    for (int iteration = 0; iteration < ky; iteration++)
                    {
                        if (ascii >= 90)
                        {
                            ascii = 64; // if we come to a point where the ascii limit for uppercase letters is reached, then we reset it to the beginning by, 
                                            //so we could continue back to the beginning of the alphabet. 
                        }
    
                        ascii = ascii + 1; // we iterate throw the alphabet
                        character = (char)ascii; // we hold the results. this will change change value until the intercation stop, which then will hold the final value
                    }
                }
                else if (ascii > 96 && ascii < 123)
                {
                    for (int iteration = 0; iteration < ky; iteration++)
                    {
                        if (ascii >= 122)
                        {
                            ascii = 96; // if we come to a point where the ascii limit for lowercase letters is reached, then we reset it to the beginning by, 
                                            //so we could continue back to the beginning of the alphabet. 
                        }
    
                        ascii = ascii + 1;
                        character = (char)ascii;
                    }
                }
    
                return character; // we return enctrpted character
            }
}