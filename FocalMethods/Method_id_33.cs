using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_33
{
    public static void BubbleSortFirst(int[] Array,int n){
                int m,i,j;
                for(i=n-2;i>=0;i--){
                    for(j=0;j<=i;j++){
                        if(Array[j]>=Array[j+1]){
                            m=Array[j];
                            Array[j]=Array[j+1];
                            Array[j+1]=m;
                        }
                    }
                }
                Console.Write("your answer is:");
                for(i=0;i<n;i++){
                    Console.Write(Array[i]+"/");
                }
            }
}