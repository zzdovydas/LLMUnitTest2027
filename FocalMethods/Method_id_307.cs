using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_307
{
    public void Merge(int[] arr, int l, int mid, int r)
            {
                int n1 = mid - l+1 ;
                int n2 = r - mid;
    
                int[] temp1 = new int[n1];
                int[] temp2 = new int[n2];
    
                for (int i = 0; i < n1; i++)
                {
                    temp1[i] = arr[i+l];
                }
    
                for (int j = 0; j <n2; j++)
                {
                    temp2[j] = arr[j + mid+1];
                }
                {
                    int i = 0;
                    int j = 0;
                    int k = l;
    
                    while (i < n1 && j < n2)
                    {
                        if (temp1[i] <= temp2[j])
                        {
                            arr[k] = temp1[i];
                            i++;
                        }
                        else
                        {
                            arr[k] = temp2[j];
                            j++;
                        }
                        k++;
                    }
                    while (i < n1)
                    {
                        arr[k] = temp1[i];
                        i++;
                        k++;
                    }
                    while (j < n2)
                    {
                        arr[k] = temp2[j];
                        j++;
                        k++;
                    }
                }
            }
}