using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_419
{
    public static Decimal MakeOut(int months, int producing)
            {
                Decimal news = 1, olds = 0;
                for (Decimal i = 1; i < months; i++)
                {
                    Decimal tmp = news;
                    news = olds * producing;
                    olds += tmp;
                }
                return news + olds;
            }
}