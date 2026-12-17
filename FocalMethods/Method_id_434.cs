using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_434
{
    public static int FindMajorityElement(int[] nums)
            {
                //We will be using Moore's Voting Algorithm
                int majElem = nums[0];
                int counter = 1;
                for (int i = 1; i < nums.Length; i++)
                {
                    if (counter == 0)
                    {
                        majElem = nums[i];
                        counter = 1;
                    }
                    else if (nums[i] == majElem)
                    {
                        counter++;
                    }
                    else
                    {
                        counter--;
                    }
                }
                //In case the array doesn't have a majority element.
                //int cnt1 = nums.Where(i => i == majElem).Count();
                //if (cnt1 > nums.Length / 2) return majElem;
                //else return -1;
    
                if (counter > 0) return majElem;
                else return -1;
            }
}