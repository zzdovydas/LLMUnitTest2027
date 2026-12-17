using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_494
{
    /// <summary>
            /// Using this method we reverse the anamoly
            /// </summary>
            /// <param name="array"></param>
            /// <param name="beginning"></param>
            /// <param name="ending"></param>
            public void Reverse(int[] array, int beginning, int ending)
            {
                IList<int> _list = new List<int>(); // This will hold the element of the anomoly temprarly
    
                for (int index = beginning; index <= ending; index++)
                {
                    _list.Add(array[index]); // Adding to the list
                }
    
                int _listIndex = 0; // will be the index of the list
    
                for (int index = ending; index >= beginning; index--) // Here is where do the reversing, by getting temporary list and working backwards
                {
                    array[index] = _list[_listIndex];
                    _listIndex++;
                }
            }
}