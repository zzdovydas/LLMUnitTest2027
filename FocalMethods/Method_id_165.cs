using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_165
{
    public static string WhoWins(string[] board)
            {
                var numRows = (int)Math.Sqrt(board.Length);
                
                // Check rows
                for (int row = 0; row < numRows; row++)
                {
                    if (board[row * numRows] != null)
                    {
                        bool hasTicTacToe = true;
                        for (int col = 1; col < numRows && hasTicTacToe; col++)
                        {
                            if (board[row * numRows + col] != board[row * numRows])
                                hasTicTacToe = false;
                        }
                        if (hasTicTacToe)
                        {
                            // Put an indicator in the board to know which ones are part of the tic tac toe
                            for (int col = 0; col < numRows; col++)
                                board[row * numRows + col] += "!";
                            return board[row * numRows];
                        }
                    }
                }
    
                // Check columns
                for (int col = 0; col < numRows; col++)
                {
                    if (board[col] != null)
                    {
                        bool hasTicTacToe = true;
                        for (int row = 1; row < numRows && hasTicTacToe; row++)
                        {
                            if (board[row * numRows + col] != board[col])
                                hasTicTacToe = false;
                        }
                        if (hasTicTacToe)
                        {
                            // Put an indicator in the board to know which ones are part of the tic tac toe
                            for (int row = 0; row < numRows; row++)
                                board[row * numRows + col] += "!";
                            return board[col];
                        }
                    }
                }
    
                // Check top left -> bottom right diagonal
                if (board[0] != null)
                {
                    bool hasTicTacToe = true;
                    for (int row = 1; row < numRows && hasTicTacToe; row++)
                    {
                        if (board[row * numRows + row] != board[0])
                            hasTicTacToe = false;
                    }
                    if (hasTicTacToe)
                    {
                        // Put an indicator in the board to know which ones are part of the tic tac toe
                        for (int row = 0; row < numRows; row++)
                            board[row * numRows + row] += "!";
                        return board[0];
                    }
                }
    
                // Check top right -> bottom left diagonal
                if (board[numRows - 1] != null)
                {
                    bool hasTicTacToe = true;
                    for (int row = 1; row < numRows && hasTicTacToe; row++)
                    {
                        if (board[row * numRows + (numRows - 1 - row)] != board[numRows - 1])
                            hasTicTacToe = false;
                    }
                    if (hasTicTacToe)
                    {
                        // Put an indicator in the board to know which ones are part of the tic tac toe
                        for (int row = 0; row < numRows; row++)
                            board[row * numRows + (numRows - 1 - row)] += "!";
                        return board[numRows - 1];
                    }
                }
    
                return null;
            }
}