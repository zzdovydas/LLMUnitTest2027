using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_308
{
    public int[] Sort(int[] nums)
            {
                for (int x = 0; x < nums.Length; x++)
                {
                    int index_min = x;
    
                    for (int i = index_min + 1; i < nums.Length; i++)
                    {
                        if (nums[index_min] > nums[i])
                        {
                            index_min = i;
                        }
                    }
                    int temp = nums[index_min];
                    nums[index_min] = nums[x];
                    nums[x] = temp;
                }
                return nums;
    
            }
}