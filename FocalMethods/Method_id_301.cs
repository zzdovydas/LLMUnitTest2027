using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_301
{
    public int Search(int x, int[] nums, int low, int heigh)
            {
                if (low > heigh)
                {
                    return -1;
                }
                int mid = (low + heigh) / 2;
                int item = nums[mid];
                if (item == x)
                {
                    return mid;
                }
                else if (x < item)
                {
                    return Search(x, nums, low, mid - 1);
                }
                else if (x > item)
                {
                    return Search(x, nums, mid - 1, heigh);
                }
                return -1;
            }
}