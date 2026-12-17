using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_346
{
    /// <summary>
        /// Gets a next coin value, such that changes array contains the minimal change overall possible changes.
        /// For example, having coin N = 6 and A = [1,3,4] coins array.
        /// The minimum next coin for 6 will be 3, because changes of 3 by A = [1,3,4] contains 0, the minimal change.
        /// </summary>
        /// <param name="coin">Coin to be exchanged.</param>
        /// <param name="exchanges">Dictionary of exchanges for [1, coin].</param>
        /// <returns>Index of the next coin with minimal exchange.</returns>
        public static int GetMinimalNextCoin(int coin, Dictionary<int, int[]> exchanges)
        {
            var nextCoin = int.MaxValue;
            var minChange = int.MaxValue;
    
            var coinChanges = exchanges[coin];
    
            foreach (var change in coinChanges)
            {
                if (change == 0)
                {
                    return 0;
                }
    
                var currentChange = exchanges[change];
                var min = currentChange.Min();
    
                var minIsLesser = min < minChange;
    
                if (minIsLesser)
                {
                    nextCoin = change;
                    minChange = min;
                }
            }
    
            return nextCoin;
        }
}