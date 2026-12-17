using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_464
{
    //integer array shuffle function
        public static void Shuffle(int[] array)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                int randIndex = new Random().Next(i + 1, array.Length); //pick random item after current position
    
                //swap random picked item value with the current position value
                int temp = array[randIndex];
                array[randIndex] = array[i];
                array[i] = temp;
            }
        }
}