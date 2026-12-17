using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_412
{
    public static string[] ReadFasta(string[] text)
            {
                var result = new List<string>();
                int pos = 0;
                while (pos < text.Length && text[pos][0] == '>')
                {
                    string sequence = "";
                    int temp = pos + 1;
                    while (temp < text.Length && text[temp][0] != '>')
                    {
                        sequence += text[temp];
                        temp++;
                    }
                    result.Add(sequence);
                    pos = temp;
                }
                return result.ToArray();
            }
}