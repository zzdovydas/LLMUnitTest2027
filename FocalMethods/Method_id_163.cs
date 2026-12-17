using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_163
{
    public static int GetXOLocation(string[] board)
            {
                int numRows = (int)Math.Sqrt(board.Length);
    
                int curRow = 0, curCol = 0;
                
                for (int i = 0; i < board.Length; i++)
                {
                    if (board[i] == null)
                    {
                        curRow = i / numRows;
                        curCol = i % numRows;
                        break;
                    }
                }
    
                while (true)
                {
                    Console.SetCursorPosition(curCol * 4 + 2, curRow * 4 + 3);
                    var keyInfo = Console.ReadKey();
                    Console.SetCursorPosition(curCol * 4 + 2, curRow * 4 + 3);
                    Console.Write(board[curRow * numRows + curCol] ?? " ");
    
                    switch (keyInfo.Key)
                    {
                        case ConsoleKey.LeftArrow:
                            if (curCol > 0)
                                curCol--;
                            break;
                        case ConsoleKey.RightArrow:
                            if (curCol + 1 < numRows)
                                curCol++;
                            break;
                        case ConsoleKey.UpArrow:
                            if (curRow > 0)
                                curRow--;
                            break;
                        case ConsoleKey.DownArrow:
                            if (curRow + 1 < numRows)
                                curRow++;
                            break;
                        case ConsoleKey.Spacebar:
                        case ConsoleKey.Enter:
                            if (board[curRow * numRows + curCol] == null)
                                return curRow * numRows + curCol;
                            break;
                    }
                }
            }
}