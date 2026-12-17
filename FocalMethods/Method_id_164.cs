using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_164
{
    public static void DrawBoard(string[] board)
            {
                var numRows = (int)Math.Sqrt(board.Length);
    
                Console.WriteLine();
    
                for (int row = 0; row < numRows; row++)
                {
                    if (row != 0)
                        Console.WriteLine(" " + string.Join("|", Enumerable.Repeat("---", numRows)));
    
                    Console.Write(" " + string.Join("|", Enumerable.Repeat("   ", numRows)) + "\n");
    
                    for (int col = 0; col < numRows; col++)
                    {
                        if (col != 0)
                            Console.Write("|");
                        var space = board[row * numRows + col] ?? " ";
                        if (space.Length > 1)
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.Write(" " + space[0] + " ");
                        Console.ResetColor();
                    }
    
                    Console.WriteLine("\n" + string.Join("|", Enumerable.Repeat("   ", numRows)));
                }
    
                Console.WriteLine();
            }
}