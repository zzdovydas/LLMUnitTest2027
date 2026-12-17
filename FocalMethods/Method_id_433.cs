using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_433
{
    public static int FindTheDuplicate(int[] nums)
            {
                int tortoise = nums[0];
                int hare = nums[0];
                do
                {
                    tortoise = nums[tortoise];
                    hare = nums[nums[hare]];
                } while (tortoise != hare);
    
                hare = nums[0];
                while (tortoise != hare)
                {
                    tortoise = nums[tortoise];
                    hare = nums[hare];
                }
                return tortoise;
            }
}