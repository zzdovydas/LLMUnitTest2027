using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_151
{
    public static int MultipleChoice(bool canCancel, params string[] options)
            {
                const int startX = 15;
                const int startY = 8;
                const int optionsPerLine = 3;
                const int spacingPerLine = 14;
    
                int currentSelection = 0;
    
                ConsoleKey key;
    
                Console.CursorVisible = false;
    
                do
                {
    
                    for (int i = 0; i < options.Length; i++)
                    {
                        Console.SetCursorPosition(startX + (i % optionsPerLine) * spacingPerLine, startY + i / optionsPerLine);
    
                        if (i == currentSelection)
                            Console.ForegroundColor = ConsoleColor.Black;
    
                        Console.Write(options[i]);
    
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.BackgroundColor = ConsoleColor.Blue;
                    }
    
                    key = Console.ReadKey(true).Key;
    
                    switch (key)
                    {
                        case ConsoleKey.LeftArrow:
                            {
                                if (currentSelection % optionsPerLine > 0)
                                    currentSelection--;
                                break;
                            }
                        case ConsoleKey.RightArrow:
                            {
                                if (currentSelection % optionsPerLine < optionsPerLine - 1)
                                    currentSelection++;
                                break;
                            }
                        case ConsoleKey.UpArrow:
                            {
                                if (currentSelection >= optionsPerLine)
                                    currentSelection -= optionsPerLine;
                                break;
                            }
                        case ConsoleKey.DownArrow:
                            {
                                if (currentSelection + optionsPerLine < options.Length)
                                    currentSelection += optionsPerLine;
                                break;
                            }
                        case ConsoleKey.Escape:
                            {
                                if (canCancel)
                                    return -1;
                                break;
                            }
                    }
                } while (key != ConsoleKey.Enter);
    
                Console.CursorVisible = true;
    
                return currentSelection;
            }
}