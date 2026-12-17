using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_483
{
    public string ConstrctionPatterStr(string[,] strMatrix, string[,] find, int pointerRow, int pointerColumn)
            {
                int constraintRow = pointerRow + find.GetLength(0);
                int constraintColumn = pointerColumn + find.GetLength(1);
    
                string val = "";
    
                if ((constraintRow > (strMatrix.GetLength(0))) || (constraintColumn > (strMatrix.GetLength(1))))
                {
                    return val;
                }
    
                for (int row = pointerRow; row < constraintRow; row++)
                {
                    for (int column = pointerColumn; column < constraintColumn; column++)
                    {
                        val = val + strMatrix[row, column];
                    }
                }
    
                return val;
            }
}