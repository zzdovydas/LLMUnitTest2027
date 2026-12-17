using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_489
{
    public int NumberOfSpecialNumber(List<List<int>> pagesWithProblems)
            {
                int _noOfSpecialNumbers = 0;
    
                int i = 0;
                while (i < pagesWithProblems.Count)
                {
                    int _page = i + 1;
                    if (pagesWithProblems[i].Contains(_page))
                    {
                        _noOfSpecialNumbers++;
                    }
    
                    i++;
                }
    
                return _noOfSpecialNumbers;
            }
}