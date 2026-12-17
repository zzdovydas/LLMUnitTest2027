using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_255
{
    static string[] ReadFileLineByLine(string path){
                //change cultureinfo to en US
                CultureInfo.CurrentCulture = new CultureInfo("en-US", false);
                var reader = new System.IO.StreamReader(path); // similar to Console.ReadLine but it reads input from files instead of Console
                var line_counter = 0;
                var needed_space = 0;
                // determine number of lines to create the correct size of array
                for (var line = ""; line != null; line = reader.ReadLine(), ++line_counter){
                    if (line.Length > 0 && line[0] != '#'){
                        ++needed_space;
                    }
                }
    
                // Set Position to beginning of file
                reader.BaseStream.Seek(0, SeekOrigin.Begin);
                reader.DiscardBufferedData();
                
                // Read actual data
                var lines = new string[needed_space];
                
                for (var tag_lines = 0; line_counter > 1; --line_counter){
                    var tmp = reader.ReadLine();
                    if (tmp[0] == '#'){continue;}
                    lines[tag_lines++] = tmp;
                }
                return lines;
            }
}