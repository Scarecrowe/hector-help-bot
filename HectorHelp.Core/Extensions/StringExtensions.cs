namespace HectorHelp.Core.Extensions
{
    using System;
    using System.Linq;
    using System.Text.RegularExpressions;

    public static class StringExtensions
    {
        public static string RemovePunctuation(this string str)
        {
            return Regex.Replace(str, @"[^\w\s]", "").ToLower();
        }

        public static string[] Words(this string str)
        {
            return str.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        }

        public static bool Matches(this string[] arr1, string[] arr2)
        {
            foreach (var words in arr2.Select(item => item.Split(',')))
            {
                if (words.Length == 1)
                {
                    if (arr1.Contains(words[0]))
                    {
                        return true;
                    }
                }
                else
                {
                    var contains = true;
                    foreach (var word in words)
                    {
                        contains = arr2.Contains(word);
                    }
                    return contains;
                }
            }
            return false;
        }
    }
}
