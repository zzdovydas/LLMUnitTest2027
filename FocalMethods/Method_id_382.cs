using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_382
{
    /// <summary>
        ///     Returns the max index in given int[] array.
        /// </summary>
        public int FindMax(int[] palindromeLengths)
        {
            return palindromeLengths.Concat(new[] { int.MinValue }).Max();
        }
}