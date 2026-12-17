using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_356
{
    /// <summary>
        /// <para>
        /// This function implements the Bitap algorithm for finding exact matches of a pattern within a text.
        /// It aims to find the first occurrence of the pattern in the text, allowing for no mismatches.
        /// </para>
        /// <para>
        /// The algorithm iterates through each character in the text. For each character, the state <c>R</c> is updated using
        /// bitwise operations (shifts and logical ORs). This update reflects whether the current character in the text matches
        /// the corresponding character in the pattern.
        /// </para>
        /// <para>
        /// After each iteration, the algorithm checks if the least significant bit of <c>R</c> is set to 1.
        /// If it is, it means there's a potential match at that position, with a mismatch distance of 0.
        /// The function returns the index of the first occurrence of the pattern in the text, or -1 if not found.
        /// </para>
        /// <para>
        /// The function throws an <see cref="ArgumentException"/> if the pattern is longer than 31 characters.
        /// This is because the maximum length of the pattern is 31, because if it's longer than that,
        /// we won't be able to represent the pattern mask in an int.
        /// </para>
        /// </summary>
        /// <param name="text">The text to search in.</param>
        /// <param name="pattern">The pattern to search for.</param>
        /// <returns>The index of the first occurrence of the pattern in the text, or -1 if not found.</returns>
        /// <exception cref="ArgumentException">The pattern is longer than 31 characters.</exception>
        public static int FindExactPattern(string text, string pattern)
        {
            // The length of the pattern.
            var len = pattern.Length;
    
            // An array of integers that will be used to mask the pattern.
            // The pattern mask is a bitmask that we will use to search for the pattern characters
            // in the text. We'll set the bit corresponding to the character in the pattern
            // to 0, and then use bitwise operations to check for the pattern.
            var patternMask = new int[128];
            int index;
    
            // Check if the pattern is empty.
            if (string.IsNullOrEmpty(pattern))
            {
                return 0;
            }
    
            // Check if the pattern is longer than 31 characters.
            if (len > 31)
            {
                throw new ArgumentException("The pattern is longer than 31 characters.");
            }
    
            // Initialize the register <c>R</c> to all 1s.
            var r = ~1;
    
            // Initialize the pattern mask to all 1s.
            for (index = 0; index <= 127; ++index)
            {
                patternMask[index] = ~0;
            }
    
            // Set the bits corresponding to the characters in the pattern to 0 in the pattern mask.
            for (index = 0; index < len; ++index)
            {
                patternMask[pattern[index]] &= ~(1 << index);
            }
    
            // Iterate through each character in the text.
            for (index = 0; index < text.Length; ++index)
            {
                // Update the state <c>R</c> by ORing the pattern mask with the character in the text,
                // and then shift it to the left by 1.
                r |= patternMask[text[index]];
                r <<= 1;
    
                // Check if the least significant bit of <c>R</c> is set to 1.
                // If there's a potential match at that position, with a mismatch distance of 0,
                // return the index of the first occurrence of the pattern in the text.
                if ((r & 1 << len) == 0)
                {
                    return index - len + 1;
                }
            }
    
            // If no match is found, return -1.
            return -1;
        }
}