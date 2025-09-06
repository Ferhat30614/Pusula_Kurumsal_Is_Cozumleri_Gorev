using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PusulaGorev
{
    public static class LongestVowelSubsequenceAsJson
    {
        public static string longestVowelSubsequenceAsJson(List<string> words)
        {
            if (words == null || words.Count == 0)
                return JsonSerializer.Serialize(new List<object>());

            var vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u' };
            var result = new List<object>();

            foreach (var word in words)
            {
                string longest = "";
                string current = "";

                foreach (var c in word.ToLower())
                {
                    if (vowels.Contains(c))
                    {
                        current += c;
                        if (current.Length > longest.Length)
                            longest = current;
                    }
                    else
                    {
                        current = "";
                    }
                }

                result.Add(new
                {
                    word = word,
                    sequence = longest,
                    length = longest.Length
                });
            }

            return JsonSerializer.Serialize(result);
        }
    }
}
