using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnicalQuestions.LongestSubstring
{
    public static class LongestSubstring
    {
        public static int LengthOfLongestSubstring(string s)
        {
            // An empty or null string has no substring.
            if (string.IsNullOrEmpty(s))
            {
                return 0;
            }

            // Stores the maximum valid substring length found.
            int maxLength = 0;

            // Marks the beginning of the current sliding window.
            int left = 0;

            // Stores the most recent index of each character.
            Dictionary<char, int> charIndexMap = new Dictionary<char, int>();

            // 'right' expands the sliding window through the string.
            for (int right = 0; right < s.Length; right++)
            {
                char currentChar = s[right];

                // If the character already exists inside the current window,
                // move 'left' to the position immediately after its previous occurrence.
                if (charIndexMap.ContainsKey(currentChar) && charIndexMap[currentChar] >= left)
                {
                    left = charIndexMap[currentChar] + 1;
                }

                // Record or update the character's most recent index.
                charIndexMap[currentChar] = right;

                // Calculate the current window length and update the maximum.
                maxLength = Math.Max(maxLength, right - left + 1);
            }

            return maxLength;
        }
    }
}
