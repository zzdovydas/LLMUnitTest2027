using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_194
{
    public bool greaterOREqual(string d1, string d2)
            {
                string[] date1 = d1.Split('/');
                int dd = Convert.ToInt32(date1[0]);
                int mm = Convert.ToInt32(date1[1]);
                int yy = Convert.ToInt32(date1[2]);
    
                string[] date2 = d2.Split('/');
                int dd2 = Convert.ToInt32(date2[0]);
                int mm2 = Convert.ToInt32(date2[1]);
                int yy2 = Convert.ToInt32(date2[2]);
    
                
                if (yy>yy2)
                {
                    return true;
                }
                else if(yy==yy2) // warna 
                {
                    
                    if(mm>mm2)
                    {
                        return true;
                    }
                    else if(mm==mm2)
                    {
                        if(dd>=dd2)
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
}