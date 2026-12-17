using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_117
{
    /*Getting matrix without i-th row Ð¸ j-th column*/
            public void GetMatr(double[][] mas, double[][] p, int i, int j, int m)
            {
                int ki, kj, di, dj;
                di = 0;
                for (ki = 0; ki < m - 1; ki++)
                {
                    if (ki == i) di = 1;
                    dj = 0;
                    for (kj = 0; kj < m - 1; kj++)
                    {
                        if (kj == j) dj = 1;
                        p[ki][kj] = mas[ki + di][kj + dj];
                    }
                }
            }
}