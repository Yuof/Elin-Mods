using System;
using System.Collections.Generic;
using System.Linq;

namespace Elin_AutoExplore
{
    // Ignore-list keys: case, whitespace and a leading article don't matter ("a vine", "soil block (soil)").
    public static class IgnoreNames
    {
        private static readonly string[] Articles = { "a ", "an ", "the " };

        public static string Key(string name)
        {
            var s = name.Trim();
            foreach (var article in Articles)
            {
                if (s.StartsWith(article, StringComparison.OrdinalIgnoreCase))
                {
                    s = s.Substring(article.Length);
                    break;
                }
            }
            return new string(s.Where(c => !char.IsWhiteSpace(c)).ToArray());
        }

        // Key -> name as written.
        public static Dictionary<string, string> Parse(string commaSeparated)
        {
            var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var part in commaSeparated.Split(','))
            {
                var key = Key(part);
                if (key.Length > 0)
                    names[key] = part.Trim();
            }
            return names;
        }
    }
}
