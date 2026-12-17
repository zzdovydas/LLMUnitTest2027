using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_90
{
    /**
            * Sub-method for sorting an array using heap sort
            * @param arr input array
            * @param mirror mirror array
            * @param n number of elements
            * @param i start
            */
            public static void heapifyWithMirror(int [] arr, int [] mirror, int n, int i)
            {
                int largest = i; // Initialize largest as root 
                int l = 2 * i + 1; // left = 2*i + 1 
                int r = 2 * i + 2; // right = 2*i + 2 
    
                // If left child is larger than root 
                if (l < n && arr[l] > arr[largest])
                    largest = l;
    
                // If right child is larger than largest so far 
                if (r < n && arr[r] > arr[largest])
                    largest = r;
    
                // If largest is not root 
                if (largest != i)
                {
                    int swap = arr[i];
                    arr[i] = arr[largest];
                    arr[largest] = swap;
                    // Swap mirror
                    int swapM = mirror[i];
                    mirror[i] = mirror[largest];
                    mirror[largest] = swapM;
    
                    // Recursively heapify the affected sub-tree 
                    heapifyWithMirror(arr, mirror, n, largest);
                }
            }
}