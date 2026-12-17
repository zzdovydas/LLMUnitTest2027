using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_227
{
    public static string GetExcelConStr(string filePath)
            {
                string fileEtn = Path.GetExtension(filePath);
                if (fileEtn.Equals(".xls"))
                {
                    return $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={filePath};Extended Properties='Excel 8.0;HDR=Yes;'";
                }
                else if (fileEtn.Equals(".xlsx"))
                {
                    return $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={filePath};Extended Properties = 'Excel 12.0 Xml;HDR=YES;'";
                }
                return "";
            }
}