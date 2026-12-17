using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_19
{
    public string Sort(string stringToSort) {
                char[] charactersToSort = stringToSort.ToCharArray();
                for (int i = 0; i < charactersToSort.Length - 1; i++) {
                    for (int j = 0; j < charactersToSort.Length - i - 1; j++) {
                        if (charactersToSort[j] > charactersToSort[j + 1]) 
                        { 
                            char temp = charactersToSort[j]; 
                            charactersToSort[j] = charactersToSort[j + 1]; 
                            charactersToSort[j + 1] = temp; 
                        } 
                    }
                }
                return new string(charactersToSort);
            }
}