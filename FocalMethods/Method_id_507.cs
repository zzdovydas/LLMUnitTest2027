using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_507
{
    public List<int> ReconstructPath(int start, int goal, Dictionary<int, int> cameFrom)
        {
            List<int> path = new List<int>();
            int current = goal;
    
            while (current != start)
            {
                path.Add(current);
                current = cameFrom[current];
            }
    
            path.Add(start);
            path.Reverse();
            return path;
        }
}